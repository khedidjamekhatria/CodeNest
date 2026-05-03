using CodeNest;
using CodeNestWebsite.Components;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.StaticFiles;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


//builder.Services.AddBlazoredLocalStorage();

// Localization
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

var supportedCultures = new[]
{
    new CultureInfo("ar"),
    new CultureInfo("en"),
    new CultureInfo("fr"),
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("ar");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// App State
builder.Services.AddSingleton<AppState>();
builder.Services.AddScoped<LanguageService>();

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

// ✅ هذا الترتيب الصحيح
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        // السماح بـ Range requests للفيديو (ضروري لـ seek)
        ctx.Context.Response.Headers["Accept-Ranges"] = "bytes";
    },
    ContentTypeProvider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider(
        new Dictionary<string, string>(
            new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider().Mappings)
        {
            [".mp4"] = "video/mp4",
            [".webm"] = "video/webm",
            [".ogg"] = "video/ogg"
        })
}); 
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
