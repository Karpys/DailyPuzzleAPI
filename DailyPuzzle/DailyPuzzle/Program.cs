var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/daily-image", (HttpContext context) =>
{
    var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
    var imageUrl = $"{baseUrl}/images/PuzzleDemo.png";

    return Results.Ok(new
    {
        imageUrl = imageUrl
    });
});

app.UseStaticFiles();
app.Run();