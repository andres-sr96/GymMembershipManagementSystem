
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using GymManagementClient.Models;

namespace GymManagementClient
{
    public sealed class GymApiClient
    {
        private readonly HttpClient http;
        private readonly TextWriter? trace;

        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

        // The caller configures and owns the HttpClient.
        public GymApiClient(HttpClient http, TextWriter? trace = null)
        {
            this.http = http ?? throw new ArgumentNullException(nameof(http));

            if (http.BaseAddress is null || !http.BaseAddress.IsAbsoluteUri)
                throw new ArgumentException(
                    "An absolute BaseAddress is required.", nameof(http));

            this.trace = trace;
        }

        // GET all members.
        public async Task<List<Member>> GetAllAsync(
            CancellationToken ct = default)
        {
            using var request = JsonRequest(HttpMethod.Get, "api/Members");

            using var response = await http.SendAsync(request, ct);

            string body = await ReadAndLogAsync(request, response, ct);

            Expect(response, HttpStatusCode.OK, body);

            return ReadJson<List<Member>>(body);
        }

        // GET one member by ID.
        public async Task<Member?> GetByIdAsync(
            int id, CancellationToken ct = default)
        {
            using var request = JsonRequest(
                HttpMethod.Get,
                "api/Members/" + id.ToString(CultureInfo.InvariantCulture));

            using var response = await http.SendAsync(request, ct);

            string body = await ReadAndLogAsync(request, response, ct);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            Expect(response, HttpStatusCode.OK, body);

            return ReadJson<Member>(body);
        }

        // POST: Create a member.
        public async Task<Member> CreateAsync(
            Member member, CancellationToken ct = default)
        {
            using var request = JsonRequest(HttpMethod.Post, "api/Members");

            request.Content = JsonContent.Create(member);

            using var response = await http.SendAsync(request, ct);

            string body = await ReadAndLogAsync(request, response, ct);

            Expect(response, HttpStatusCode.Created, body);

            return ReadJson<Member>(body);
        }

        // PUT: Update a member.
        public async Task<bool> UpdateAsync(
            int id, Member member, CancellationToken ct = default)
        {
            using var request = JsonRequest(
                HttpMethod.Put,
                "api/Members/" + id.ToString(CultureInfo.InvariantCulture));

            request.Content = JsonContent.Create(member);

            using var response = await http.SendAsync(request, ct);

            string body = await ReadAndLogAsync(request, response, ct);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return false;

            Expect(response, HttpStatusCode.NoContent, body);

            return true;
        }

        // DELETE: Delete a member.
        public async Task<bool> DeleteAsync(
            int id, CancellationToken ct = default)
        {
            using var request = JsonRequest(
                HttpMethod.Delete,
                "api/Members/" + id.ToString(CultureInfo.InvariantCulture));

            using var response = await http.SendAsync(request, ct);

            string body = await ReadAndLogAsync(request, response, ct);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return false;

            Expect(response, HttpStatusCode.NoContent, body);

            return true;
        }

        // Create an HTTP request that accepts JSON.
        private static HttpRequestMessage JsonRequest(
            HttpMethod method, string path)
        {
            var request = new HttpRequestMessage(method, path);

            request.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            return request;
        }

        // Read and optionally log the HTTP response.
        private async Task<string> ReadAndLogAsync(
            HttpRequestMessage request,
            HttpResponseMessage response,
            CancellationToken ct)
        {
            string body = response.StatusCode == HttpStatusCode.NoContent
                ? string.Empty
                : await response.Content.ReadAsStringAsync(ct);

            if (trace is not null)
            {
                trace.WriteLine($"\n{request.Method} {request.RequestUri}");

                trace.WriteLine(
                    $"HTTP {(int)response.StatusCode} {response.StatusCode}");

                foreach (var header in response.Headers)
                    trace.WriteLine(
                        $"{header.Key}: {string.Join(", ", header.Value)}");

                trace.WriteLine(
                    string.IsNullOrEmpty(body) ? "(empty body)" : body);
            }

            return body;
        }

        // Check the expected HTTP response.
        private static void Expect(
            HttpResponseMessage response,
            HttpStatusCode expected,
            string body)
        {
            if (!response.IsSuccessStatusCode)
                throw new ApiException(response.StatusCode, body);

            if (response.StatusCode != expected)
                throw new InvalidOperationException(
                    $"Expected HTTP {(int)expected}, received " +
                    $"{(int)response.StatusCode}.");
        }

        // Convert JSON into a C# object.
        private static T ReadJson<T>(string body) where T : class
        {
            return JsonSerializer.Deserialize<T>(body, JsonOptions)
                ?? throw new JsonException(
                    "The response contained JSON null instead of the expected data.");
        }
    }

    // Custom exception for unsuccessful API responses.
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public string ResponseBody { get; }

        public ApiException(HttpStatusCode statusCode, string responseBody)
            : base($"HTTP {(int)statusCode} {statusCode}")
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }
    }
}
