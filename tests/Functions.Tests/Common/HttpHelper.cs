using Microsoft.AspNetCore.Http;

namespace Functions.Tests.Common;

public sealed class HttpHelper
{
    public static HttpRequest CreateRequest()
    {
        var httpContext = new DefaultHttpContext();
        return httpContext.Request;
    }
}
