using Apps.Blackbird.DataSourceHandlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Newtonsoft.Json;

namespace Apps.Blackbird.Models.Request.Birds;

public class ListBirdsRequest
{
    [Display("Trigger type")]
    [JsonProperty("triggerType")]
    [StaticDataSource(typeof(BirdTriggerTypeDataHandler))]
    public string? TriggerType { get; set; }
    
    [StaticDataSource(typeof(BirdStatusDataHandler))]
    [JsonProperty("status")]
    public string? Status { get; set; }
}