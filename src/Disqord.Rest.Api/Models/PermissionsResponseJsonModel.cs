using Disqord.Serialization.Json;

namespace Disqord.Rest.Api.Models;

public class PermissionsResponseJsonModel : JsonModel
{
    [JsonProperty("permissions")]
    public Permissions Permissions;
}
