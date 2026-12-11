using Apps.Blackbird.Api;
using Apps.Blackbird.Invocables;
using Apps.Blackbird.Models.Entities;
using Apps.Blackbird.Models.Request.Nests;
using Apps.Blackbird.Models.Response.Nests;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Blackbird.Actions;

[ActionList("Nests")]
public class NestActions : BlackbirdAppInvocable
{
    public NestActions(InvocationContext invocationContext) : base(invocationContext)
    {
    }

    [Action("Search nests", Description = "Searches all nests")]
    public async Task<ListNestsResponse> ListNests()
    {
        var request = new BlackbirdAppRequest("nests", Method.Get, Creds);
        var response = await Client.ExecuteWithErrorHandling<IEnumerable<NestEntity>>(request);

        return new()
        {
            Nests = response
        };
    }

    [Action("Get nest", Description = "Gets details about a specific nest")]
    public Task<NestEntity> GetNest([ActionParameter] NestRequest nest)
    {
        var request = new BlackbirdAppRequest($"nests/{nest.NestId}", Method.Get, Creds);
        return Client.ExecuteWithErrorHandling<NestEntity>(request);
    }
}
