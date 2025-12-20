var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.UseHttpsRedirection();
app.MapGet("/", () =>
{
    return "Welcome to Azure DevOps - Lathika";
});
app.Run();