using System.IO;
using ASPNETCoreCreateDrillThroughReports.PredefinedReports;
using ASPNETCoreCreateDrillThroughReports.Services;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using DevExpress.XtraReports.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDevExpressControls();
builder.Services
    .AddControllersWithViews()
    .AddNewtonsoftJson();

builder.Services.ConfigureReportingServices(configurator => {
    configurator.ConfigureWebDocumentViewer(viewerConfigurator => {
        viewerConfigurator.UseCachedReportSourceBuilder();
    });
    configurator.UseAsyncEngine();
});
builder.Services.AddScoped<IReportProviderAsync, CustomReportProviderAsync>();

var app = builder.Build();

app.UseDevExpressControls();

if(!Directory.Exists(CustomReportProviderAsync.MyReportsDirectoryName))
    Directory.CreateDirectory(CustomReportProviderAsync.MyReportsDirectoryName);
foreach(var report in ReportsFactory.Reports) {
    report.Value().SaveLayoutToXml(Path.Combine(app.Environment.ContentRootPath, CustomReportProviderAsync.MyReportsDirectoryName, report.Key + ".repx"));
}

if(app.Environment.IsDevelopment()) {
    app.UseDeveloperExceptionPage();
} else {
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
