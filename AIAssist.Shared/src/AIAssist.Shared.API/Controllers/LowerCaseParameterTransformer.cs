using Microsoft.AspNetCore.Routing;

namespace AIAssist.Shared.API.Controllers;

public class LowerCaseParameterTransformer : IOutboundParameterTransformer
{
    public string? TransformOutbound(object? value)
    {
        if (value == null) return null;
        return value.ToString()?.ToLowerInvariant();
    }
}
