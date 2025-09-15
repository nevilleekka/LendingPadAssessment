using AI_Console.Components;
using Microsoft.SemanticKernel;
using MudBlazor.Services;
using WebApi.Startup;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddMudServices();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddKernel();

WebApiStartup startup = new();
startup.ConfigureServices(builder.Services);
builder.Services.AddSingleton(typeof(IStartupFilter), startup);

builder.Services.AddAzureOpenAIChatCompletion(
     deploymentName: "gpt-35-turbo",
     endpoint: "https://eastus.api.cognitive.microsoft.com/",
     apiKey: "Key is provided seperately",
     modelId: "gpt-35-turbo"
  );
//builder.Configuration["ApiKey"],

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

