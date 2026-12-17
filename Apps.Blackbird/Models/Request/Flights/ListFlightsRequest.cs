using Apps.Blackbird.DataSourceHandlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Newtonsoft.Json;

namespace Apps.Blackbird.Models.Request.Flights;

public class ListFlightsRequest
{
    [Display("Minimum start date")]
    [JsonProperty("minStartDate")]
    public DateTime? MinStartDate { get; set; }
    
    [Display("Maximum start date")]
    [JsonProperty("maxStartDate")]
    public DateTime? MaxStartDate { get; set; }
    
    [StaticDataSource(typeof(FlightStatusDataSourceHandler))]
    [JsonProperty("status")]
    public string? Status { get; set; }
}