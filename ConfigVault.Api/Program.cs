using ConfigVault.Api.Models;
using ConfigVault.Application;
using ConfigVault.Domain;
using ConfigVault.Infrastructure.Repositories;
using ConfigVault.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ConfigVault")
                       ?? "Data Source=configvault.db";

builder.Services.AddDbContext<ConfigVaultDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IConfigVersionRepository, EfCoreConfigVersionRepository>();
builder.Services.AddScoped<ApproveConfigVersionHandler>();
builder.Services.AddScoped<ActivateConfigVersionHandler>();
builder.Services.AddScoped<CreateDraftConfigurationCommandHandler>();
builder.Services.AddScoped<RejectConfigurationCommandHandler>();
builder.Services.AddScoped<ArchiveConfigurationCommandHandler>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

app.MapPost("/config-versions/draft", async (
    CreateDraftConfigurationCommandHandler handler,
    CreateConfigVersionRequest request,
    CancellationToken ct
) =>
{
    try
    {
        var command = new CreateDraftConfigurationCommand(request.Key, request.Content);
        var version = await handler.Handle(command, ct);

        var response = new ConfigVersionResponse(version.Id, version.Status.ToString());
        return Results.Created($"/config-versions/{version.Id}", response);
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/config-versions/{id:guid}/approve", async (Guid id, ApproveConfigVersionHandler handler, CancellationToken ct) =>
{
    try
    {
        var command = new ApproveConfigVersionCommand(id);
        await handler.Handle(command, ct);
        return Results.NoContent();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/config-versions/{id:guid}/activate", async (Guid id, ActivateConfigVersionHandler handler, CancellationToken ct) =>
{
    try
    {
        var command = new ActivateConfigVersionCommand(id);
        await handler.Handle(command, ct);
        return Results.NoContent();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/config-versions/{id:guid}", async (Guid id, IConfigVersionRepository repo, CancellationToken ct) =>
{
    var version = await repo.Get(id, ct);

    if (version is null)
    {
        return Results.NotFound();
    }

    var response = new ConfigVersionResponse(version.Id, version.Status.ToString());
    return Results.Ok(response);
});

app.MapPost("/config-versions/{id:guid}/reject", async (Guid id, RejectConfigurationCommandHandler handler, CancellationToken ct) =>
{
    try
    {
        var command = new RejectConfigurationCommand(id);
        await handler.Handle(command, ct);
        return Results.NoContent();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPost("/config-versions/{id:guid}/archive", async (Guid id, ArchiveConfigurationCommandHandler handler, CancellationToken ct) =>
{
    try
    {
        var command = new ArchiveConfigurationCommand(id);
        await handler.Handle(command, ct);
        return Results.NoContent();
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();
