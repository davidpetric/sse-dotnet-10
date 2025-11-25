using System.Net.ServerSentEvents;
using Bogus;

WebApplicationBuilder builder = WebApplication.CreateBuilder();

builder.Services.AddOpenApi();

WebApplication app = builder.Build();

app.MapOpenApi();

app.UseSwaggerUI(opt => opt.SwaggerEndpoint("/openapi/v1.json", "v1"));

app.MapGet("/", async () => TypedResults.ServerSentEvents(StreamNotification()));

app.Run();

static async IAsyncEnumerable<SseItem<string>> StreamNotification()
{
    await foreach (string notification in GetNotifications())
    {
        await Task.Delay(TimeSpan.FromSeconds(Random.Shared.Next(0, 15)));

        yield return new SseItem<string>(notification);
    }
}

static async IAsyncEnumerable<string> GetNotifications()
{
    while (true)
    {
        yield return new Randomizer().Word();
    }
}
