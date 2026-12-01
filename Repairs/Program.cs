using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Repairs.Api;
using Repairs.Components;
using Repairs.Data;
using Repairs.Models;
using Repairs.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents();

builder.Services.AddDbContextFactory<RepairsContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddQuickGridEntityFrameworkAdapter();

builder.Services.AddOpenApi();

var app = builder.Build();

var factory = app.Services.GetRequiredService<IDbContextFactory<RepairsContext>>();
await using (var db = await factory.CreateDbContextAsync())
{
    await db.Database.MigrateAsync();
}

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
app.MapRazorComponents<App>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// вебсервіс
var api = app.MapGroup("/api")
    .AddEndpointFilter(async (context, next) =>
    {
        // щоб 404 з api не підмінявся html-сторінкою
        var pages = context.HttpContext.Features.Get<IStatusCodePagesFeature>();
        if (pages is not null)
            pages.Enabled = false;
        return await next(context);
    });

api.MapGet("/repairs",
    async Task<Ok<List<RepairDto>>> (IDbContextFactory<RepairsContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var data = await db.Repairs
        .OrderByDescending(x => x.ReceivedOn)
        .Select(x => new RepairDto(x.Id, x.DeviceName, x.DeviceType!.Name, x.ServiceType!.Name,
            x.ReceivedOn, x.CompletedOn, x.Price, x.Status.ToUkrainian()))
        .ToListAsync();
    return TypedResults.Ok(data);
});

api.MapGet("/repairs/{id:int}",
    async Task<Results<Ok<RepairDto>, NotFound>> (int id, IDbContextFactory<RepairsContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var repair = await db.Repairs
        .Where(x => x.Id == id)
        .Select(x => new RepairDto(x.Id, x.DeviceName, x.DeviceType!.Name, x.ServiceType!.Name,
            x.ReceivedOn, x.CompletedOn, x.Price, x.Status.ToUkrainian()))
        .FirstOrDefaultAsync();
    return repair is null
        ? TypedResults.NotFound()
        : TypedResults.Ok(repair);
});

api.MapGet("/summary",
    async Task<Ok<List<SummaryRow>>> (IDbContextFactory<RepairsContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    return TypedResults.Ok(await SummaryCalculator.ByDeviceTypeAsync(db.Repairs));
});

// особливість проєкту - гарантія
api.MapGet("/warranty",
    async Task<Ok<List<WarrantyRow>>> (IDbContextFactory<RepairsContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var today = DateOnly.FromDateTime(DateTime.Today);
    return TypedResults.Ok(await WarrantyCalculator.ActiveAsync(db.Repairs, today));
});

app.Run();
