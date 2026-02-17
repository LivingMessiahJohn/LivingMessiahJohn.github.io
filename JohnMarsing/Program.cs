using BlazorStatic;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using JohnMarsing.Components;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseStaticWebAssets();


builder.Services.AddBlazorStaticService(opt =>
{
	//opt.ShouldGenerateSitemap = true;
	opt.SiteUrl = "https://LivingMessiahJohn.github.io";
}
)
.AddBlazorStaticContentService<BlogFrontMatter>(opt =>
{
});

builder.Services.AddRazorComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error", createScopeForErrors: true);
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>();

app.UseBlazorStaticGenerator(shutdownApp: !app.Environment.IsDevelopment());

app.Run();

public static class WebsiteKeys
{
	public const string GitHubRepo = "https://github.com/LivingMessiahJohn/JkmBlog";
	public const string X = "https://x.com/JohnMarsing";
	public const string Title = "John Marsing Blog";
	public const string BlogPostStorageAddress = $"{GitHubRepo}/tree/main/Content/Blog";
	public const string BlogLead = "My GitHub.io blog created with BlazorStatic and TailwindCSS";
}
