using System.Net;

namespace TaskFlow.Tests.Integration;

// Independent exercise B (Chapter 28): the sign-in rate limit, as an automatic test.
// Its own factory (not IClassFixture), so no other test has used up the permits.
public class RateLimitTests
{
    [Fact]
    public async Task SignIn_SixQuickPosts_TheSixthGets429()
    {
        using var factory = new TaskFlowFactory();
        var client = factory.CreateClient();
        var codes = new List<HttpStatusCode>();

        for (int i = 0; i < 6; i++)
        {
            var response = await client.PostAsync("/account/signin",
                new FormUrlEncodedContent(new Dictionary<string, string> { ["Email"] = "x@example.com", ["Password"] = "guess" + i }));
            codes.Add(response.StatusCode);
        }

        // No anti-forgery token: the first five are refused with 400, then the limiter answers 429.
        Assert.All(codes.Take(5), code => Assert.Equal(HttpStatusCode.BadRequest, code));
        Assert.Equal(HttpStatusCode.TooManyRequests, codes[5]);
    }
}
