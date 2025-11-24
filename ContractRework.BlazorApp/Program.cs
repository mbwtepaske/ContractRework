using MudBlazor.Services;

namespace ContractRework.BlazorApp;

public class Program
{
  public static void Main(string[] args)
  {
    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.
    builder.Services.AddMudServices();
    builder.Services.AddRazorPages();
    builder.Services.AddServerSideBlazor();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
      app.UseExceptionHandler("/Error");
    }

    app.MapBlazorHub();
    app.MapFallbackToPage("/_Host");
    app.MapStaticAssets();
    app.UseRouting();
    app.UseStaticFiles();
    app.Run();
  }
}
