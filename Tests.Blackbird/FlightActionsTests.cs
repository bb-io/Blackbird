using Newtonsoft.Json;
using Apps.Blackbird.Actions;
using Apps.Blackbird.Models.Request.Nests;
using Apps.Blackbird.Models.Request.Birds;
using Apps.Blackbird.Models.Request.Flights;

namespace Tests.Blackbird;

[TestClass]
public class FlightActionsTests : TestBase
{
    [TestMethod]
    public async Task ListActive_Flights()
    {
		// Arrange
		var actions = new FlightActions(InvocationContext);

        // Act
        var result = await actions.ListFlights(new BirdRequest { NestId = "1", BirdId ="6798" }, new ListFlightsRequest { Status = "active"  });

        // Assert
        Console.WriteLine(JsonConvert.SerializeObject(result, Formatting.Indented));
        Assert.IsNotNull(result);
    }
}
