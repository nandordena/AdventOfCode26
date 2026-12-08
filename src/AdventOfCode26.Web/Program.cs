using AdventOfCode26.Web.Components;
using AdventOfCode26.Core;
using AdventOfCode26.Core.Days.Day01;
using AdventOfCode26.Core.Days.Day02;
using AdventOfCode26.Core.Days.Day03;
using AdventOfCode26.Core.Days.Day04;
using AdventOfCode26.Core.Days.Day05;
using AdventOfCode26.Core.Days.Day06;
using AdventOfCode26.Core.Days.Day07;
using AdventOfCode26.Core.Days.Day08;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IAdventDayCatalog, AdventDayCatalog>();
builder.Services.AddSingleton<Day01Solver>();
builder.Services.AddSingleton<Day02Solver>();
builder.Services.AddSingleton<Day03Solver>();
builder.Services.AddSingleton<Day04Solver>();
builder.Services.AddSingleton<Day05Solver>();
builder.Services.AddSingleton<Day06Solver>();
builder.Services.AddSingleton<Day07Solver>();
builder.Services.AddSingleton<Day08Solver>();
builder.Services.AddSignalR(options =>
{
    options.MaximumReceiveMessageSize = 128 * 1024;
});
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
