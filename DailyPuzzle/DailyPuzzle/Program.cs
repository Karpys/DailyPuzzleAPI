var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/daily-image", () =>
{
    var imageUrl = $"{app.Urls.First()}/images/PuzzleDemo.png";

    return Results.Ok(new
    {
        imageUrl
    });
});

app.UseStaticFiles();
app.Run();