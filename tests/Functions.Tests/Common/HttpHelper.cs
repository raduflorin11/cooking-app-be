using System.IO;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace Functions.Tests.Common;

public sealed class HttpHelper
{
    public static HttpRequest CreateRequest()
    {
        var httpContext = new DefaultHttpContext();
        return httpContext.Request;
    }

    public static HttpRequest CreateRequest<T>(T body)
    {
        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return CreateRequestFromJson(json);
    }

    public static HttpRequest CreateRequestFromJson(string json)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        httpContext.Request.ContentType = "application/json";

        return httpContext.Request;
    }
}
