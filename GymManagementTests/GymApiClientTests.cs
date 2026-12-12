using Microsoft.VisualStudio.TestTools.UnitTesting;
using GymManagementClient;

namespace GymManagementTests;

[TestClass]
public class GymApiClientTests
{
    [TestMethod]
    public async Task GetAllMembers_ClientCall_ReturnsMembers()
    {
        // ARRANGE
        using var http = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7201/")
        };

        var api = new GymApiClient(http);

        // ACT
        var members = await api.GetAllAsync();

        // ASSERT
        Assert.IsNotNull(members);
        Assert.IsTrue(members.Count > 0);
    }
}