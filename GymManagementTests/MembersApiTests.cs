using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Http.Json;
using GymManagementClient.Models;

namespace GymManagementTests;

[TestClass]
public class MembersApiTests
{
    private HttpClient http = null!;

    [TestInitialize]
    public void Setup()
    {
        http = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7201/")
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        http.Dispose();
    }

    // 1. VALID INPUT
    [TestMethod]
    public async Task CreateMember_ValidInput_ReturnsCreated()
    {
        // ARRANGE
        var member = new Member
        {
            FirstName = "Test",
            LastName = "Member",
            Age = 25,
            Email = $"test{Guid.NewGuid():N}@example.com",
            MembershipId = 1
        };

        // ACT
        var response = await http.PostAsJsonAsync("api/Members", member);

        // ASSERT
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<Member>();
        Assert.IsNotNull(created);

        // Clean up the test record.
        await http.DeleteAsync($"api/Members/{created.MemberId}");
    }

    // 2. INVALID INPUT
    [TestMethod]
    public async Task CreateMember_InvalidEmail_ReturnsBadRequest()
    {
        // ARRANGE
        var member = new Member
        {
            FirstName = "Test",
            LastName = "Member",
            Age = 25,
            Email = "invalid-email",
            MembershipId = 1
        };

        // ACT
        var response = await http.PostAsJsonAsync("api/Members", member);

        // ASSERT
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // 3. DATA-DRIVEN TEST
    [TestMethod]
    [DataRow(17)]
    [DataRow(101)]
    [DataRow(0)]
    public async Task CreateMember_InvalidAge_ReturnsBadRequest(int age)
    {
        // ARRANGE
        var member = new Member
        {
            FirstName = "Test",
            LastName = "Member",
            Age = age,
            Email = $"test{Guid.NewGuid():N}@example.com",
            MembershipId = 1
        };

        // ACT
        var response = await http.PostAsJsonAsync("api/Members", member);

        // ASSERT
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // 4. MISSING RECORD
    [TestMethod]
    public async Task GetMember_MissingId_ReturnsNotFound()
    {
        // ACT
        var response = await http.GetAsync("api/Members/2147483647");

        // ASSERT
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
    }

    // 5. COMPLETE WORKFLOW
    [TestMethod]
    public async Task MemberWorkflow_CreateUpdateDelete_WorksCorrectly()
    {
        // ARRANGE
        var member = new Member
        {
            FirstName = "Workflow",
            LastName = "Test",
            Age = 25,
            Email = $"workflow{Guid.NewGuid():N}@example.com",
            MembershipId = 1
        };

        // CREATE
        var createResponse = await http.PostAsJsonAsync("api/Members", member);
        Assert.AreEqual(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<Member>();
        Assert.IsNotNull(created);

        int id = created.MemberId;

        // GET
        var getResponse = await http.GetAsync($"api/Members/{id}");
        Assert.AreEqual(HttpStatusCode.OK, getResponse.StatusCode);

        // UPDATE
        created.FirstName = "Updated";

        var updateResponse = await http.PutAsJsonAsync($"api/Members/{id}", created);
        Assert.AreEqual(HttpStatusCode.NoContent, updateResponse.StatusCode);

        // DELETE
        var deleteResponse = await http.DeleteAsync($"api/Members/{id}");
        Assert.AreEqual(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // VERIFY DELETION
        var finalResponse = await http.GetAsync($"api/Members/{id}");
        Assert.AreEqual(HttpStatusCode.NotFound, finalResponse.StatusCode);
    }
}
