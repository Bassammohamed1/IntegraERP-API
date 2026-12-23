using APILayer.DIConfigs;
using Hangfire;
using InfrastructureLayer.BackgroundJobs;
using InfrastructureLayer.Hubs;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDependencies(builder.Configuration, builder.Host);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>("/chat");

app.MapIdentityApi<IdentityUser>();

app.MapControllers();

app.UseExceptionHandler();

app.UseRateLimiter();

app.UseHangfireDashboard("/BackgroundJobsDashboard");

RecurringJob.AddOrUpdate<StockAlertJob>(
    "stock-alert-job",
    job => job.Execute(),
    "0 */12 * * *");

RecurringJob.AddOrUpdate<InvoiceDueDateJob>(
    "invoice-due-date-job",
    job => job.Execute(),
    "0 */12 * * *");

app.Run();