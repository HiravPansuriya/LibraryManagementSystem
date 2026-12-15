using LibraryManagementSystem.Web.Components;
using LibraryManagementSystem.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient("LibraryApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7259/");
});

builder.Services.AddAuthorizationCore();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<TokenStore>();

builder.Services.AddScoped<CustomAuthenticationStateProvider>();

builder.Services.AddScoped<
    Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider>(
    sp => sp.GetRequiredService<
        CustomAuthenticationStateProvider>());

builder.Services.AddScoped<AuthApiService>();

builder.Services.AddScoped<AuthenticatedApiClient>();

builder.Services.AddScoped<BookApiService>();

builder.Services.AddScoped<MemberApiService>();

builder.Services.AddScoped<BookIssueApiService>();

builder.Services.AddScoped<DashboardApiService>();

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
