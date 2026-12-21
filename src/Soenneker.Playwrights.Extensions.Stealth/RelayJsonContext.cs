using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Soenneker.Playwrights.Extensions.Stealth;

[JsonSerializable(typeof(JsonObject))]
internal partial class RelayJsonContext : JsonSerializerContext;
