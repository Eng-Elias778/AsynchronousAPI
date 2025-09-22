using AsyncAPI.Data;
using AsyncAPI.Dtos;
using AsyncAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite("Data Source=AsyncAPI.db"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Start Endpoint
app.MapPost("api/v1/products", async (AppDbContext context, ListingRequest listingRequest) =>
{
    if(listingRequest == null || string.IsNullOrEmpty(listingRequest.RequestBody))
    {
        return Results.BadRequest("Invalid request body.");
    }

    listingRequest.RequestStatus = "COMPLETE";
    listingRequest.EstimatedCompetionTime = DateTime.Now.ToString();

    await context.ListingRequests.AddAsync(listingRequest);

    await context.SaveChangesAsync();
    return Results.Created($"api/v1/products/{listingRequest.RequestId}", listingRequest);
});

// Status Endpoint
app.MapGet("api/v1/products-status/{requestId}", (AppDbContext context, string requestId) =>
{
    var listingRequest = context.ListingRequests.FirstOrDefault(x => x.RequestId == requestId);

    if (listingRequest == null)
        return Results.NotFound();

    ListingStatusDto listingStatus = new ListingStatusDto
    {
        RequestStatus = listingRequest.RequestStatus,
        EstimatedCompetionTime = listingRequest.EstimatedCompetionTime,
        ResourceURL = string.Empty,

    };

    if(listingRequest.RequestStatus!.ToUpper() == "COMPLETE")
    {
        listingStatus.ResourceURL = $"api/v1/products/{Guid.NewGuid().ToString()}";
        return Results.Ok(listingStatus);
    }

    listingStatus.EstimatedCompetionTime = DateTime.Now.ToString();
    return Results.Ok(listingStatus);
});

// Final Endpoint
app.MapGet("api/v1/products/{requestId}", (string requestId) =>
{
    return Results.Ok("This Is Final Endpoint :) ");
});


app.Run();
