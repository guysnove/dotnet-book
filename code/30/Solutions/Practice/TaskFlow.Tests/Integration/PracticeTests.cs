using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskFlow.Tests.Integration;

// Chapter 30's practice exercises (G2, G3, IA, IB), tested through real HTTP requests.
public class PracticeTests : IClassFixture<TaskFlowFactory>
{
    private readonly TaskFlowFactory _factory;
    public PracticeTests(TaskFlowFactory factory) => _factory = factory;

    private async Task<(HttpClient B, string Token, int TaskId, List<int> StepIds)> TaskWithStepsAsync(params string[] steps)
    {
        var b = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await Browser.RegisterAsync(b, $"p-{Guid.NewGuid():N}@example.com", "Pat");
        string token = await Browser.TokenFromAsync(b, "/tasks/quick");
        var r = new HttpRequestMessage(HttpMethod.Post, "/api/tasks") { Content = JsonContent.Create(new { title = "Office move", priority = "High" }) };
        r.Headers.Add("X-CSRF-TOKEN", token);
        int taskId = (await (await b.SendAsync(r)).Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
        var ids = new List<int>();
        foreach (var text in steps)
        {
            var s = new HttpRequestMessage(HttpMethod.Post, $"/api/tasks/{taskId}/steps") { Content = JsonContent.Create(new { text }) };
            s.Headers.Add("X-CSRF-TOKEN", token);
            ids.Add((await (await b.SendAsync(s)).Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32());
        }
        return (b, token, taskId, ids);
    }

    private async Task<HttpResponseMessage> PostAsync(HttpClient b, string path, int taskId)
    {
        string token = await Browser.TokenFromAsync(b, $"/tasks/{taskId}");
        return await b.PostAsync(path, new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = token }));
    }

    private async Task<string> ToggleAsync(HttpClient b, string token, int taskId, int stepId)
    {
        var t = new HttpRequestMessage(HttpMethod.Post, $"/api/tasks/{taskId}/steps/{stepId}/toggle");
        t.Headers.Add("X-CSRF-TOKEN", token);
        return (await b.SendAsync(t)).StatusCode.ToString();
    }

    [Fact]
    public async Task G2_ClearDone_RemovesOnlyTickedSteps()
    {
        var (b, token, taskId, ids) = await TaskWithStepsAsync("Buy boxes", "Pack books", "Book the van");
        await ToggleAsync(b, token, taskId, ids[0]);
        await ToggleAsync(b, token, taskId, ids[2]);

        var response = await PostAsync(b, $"/tasks/{taskId}/steps/clear-done", taskId);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var steps = await b.GetFromJsonAsync<List<JsonElement>>($"/api/tasks/{taskId}/steps");
        Assert.Equal("Pack books", Assert.Single(steps!).GetProperty("text").GetString());
    }

    [Fact]
    public async Task G3_TaskDto_IncludesStepCounts()
    {
        var (b, token, taskId, ids) = await TaskWithStepsAsync("Buy boxes", "Pack books");
        await ToggleAsync(b, token, taskId, ids[1]);

        var task = await b.GetFromJsonAsync<JsonElement>($"/api/tasks/{taskId}");

        Assert.Equal(1, task.GetProperty("stepsDone").GetInt32());
        Assert.Equal(2, task.GetProperty("stepsTotal").GetInt32());
    }

    [Fact]
    public async Task IA_MoveUp_SwapsWithTheStepAbove()
    {
        var (b, _, taskId, ids) = await TaskWithStepsAsync("Buy boxes", "Pack books", "Book the van");

        var response = await PostAsync(b, $"/tasks/{taskId}/steps/{ids[2]}/up", taskId);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var steps = await b.GetFromJsonAsync<List<JsonElement>>($"/api/tasks/{taskId}/steps");
        Assert.Equal(new[] { "Buy boxes", "Book the van", "Pack books" }, steps!.Select(s => s.GetProperty("text").GetString()));
    }

    [Fact]
    public async Task IA_MoveUp_FirstStep_StaysFirst()
    {
        var (b, _, taskId, ids) = await TaskWithStepsAsync("Buy boxes", "Pack books");
        var response = await PostAsync(b, $"/tasks/{taskId}/steps/{ids[0]}/up", taskId);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var steps = await b.GetFromJsonAsync<List<JsonElement>>($"/api/tasks/{taskId}/steps");
        Assert.Equal("Buy boxes", steps![0].GetProperty("text").GetString());
    }

    [Fact]
    public async Task IB_AllStepsDone_SuggestsMarkingTheTaskDone()
    {
        var (b, token, taskId, ids) = await TaskWithStepsAsync("Buy boxes", "Pack books");
        string before = await b.GetStringAsync($"/tasks/{taskId}");
        await ToggleAsync(b, token, taskId, ids[0]);
        await ToggleAsync(b, token, taskId, ids[1]);
        string after = await b.GetStringAsync($"/tasks/{taskId}");

        Assert.DoesNotContain("All steps are done", before);
        Assert.Contains("All steps are done", after);
    }
}
