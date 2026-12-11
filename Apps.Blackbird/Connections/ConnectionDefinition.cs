using Apps.Blackbird.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;

namespace Apps.Blackbird.Connections;

public class ConnectionDefinition : IConnectionDefinition
{
    public IEnumerable<ConnectionPropertyGroup> ConnectionPropertyGroups => new List<ConnectionPropertyGroup>
    {
        new()
        {
            Name = "API Key",
            AuthenticationType = ConnectionAuthenticationType.Undefined,
            ConnectionProperties = new List<ConnectionProperty>
            {
                new(CredsNames.ApiToken) { DisplayName = "API Key", Sensitive = true }
            }
        },
        new()
        {
            Name = "Legacy API Key",
            AuthenticationType = ConnectionAuthenticationType.Undefined,
            ConnectionProperties = new List<ConnectionProperty>
            {
                new(CredsNames.Url) { DisplayName = "Instance", DataItems = [
                    new ConnectionPropertyValue("https://eu-1.blackbird.io/api-rest", "Europe (eu-1)"),
                    new ConnectionPropertyValue("https://us-1.blackbird.io/api-rest", "America (us-1)"),
                    new ConnectionPropertyValue("https://us-2.blackbird.io/api-rest", "America (us-2)")
                    ] },
                new(CredsNames.ApiToken) { DisplayName = "API token", Sensitive = true }
            }
        }
    };

    public IEnumerable<AuthenticationCredentialsProvider> CreateAuthorizationCredentialsProviders(Dictionary<string, string> values)
    {
        if (!values.ContainsKey(CredsNames.Url))
        {
            values[CredsNames.Url] = "https://api.blackbird.io/v1";
            values[CredsNames.ApiToken] = "Bearer " + values[CredsNames.ApiToken];
        }

        return values.Select(x => new AuthenticationCredentialsProvider(x.Key, x.Value)).ToList();
    }
}
