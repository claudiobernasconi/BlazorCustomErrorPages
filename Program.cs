using BlazorCustomErrorPages.Components;
using BlazorCustomErrorPages.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler("/Error", createScopeForErrors: true);
app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/status/{0}", createScopeForStatusCodePages: true);

app.MapGet("/simulate-error", () =>
{
    throw new InvalidOperationException("This is a simulated server-side failure.");
});

app.MapGet("/products/missing", () => Results.NotFound());

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
