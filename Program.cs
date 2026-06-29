using Microsoft.EntityFrameworkCore;
using PolicyClaimsSystemAPI.Data;
using PolicyClaimsSystemAPI.Repositories;
using PolicyClaimsSystemAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("dbcs")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorWasm",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
// Repository
builder.Services.AddScoped<IClaimsRepositories, ClaimsRepositories>();
builder.Services.AddScoped<IClaimantsRepositories, ClaimantsRepositories>();
builder.Services.AddScoped<ITransactionsRepositories, TransactionsRepositories>();

// Service
builder.Services.AddScoped<IClaimsService, ClaimsService>();
builder.Services.AddScoped<IClaimantsService, ClaimantsService>();
builder.Services.AddScoped<ITransactionsService, TransactionsService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Radzen services
//builder.Services.AddScoped<DialogService>();
//builder.Services.AddScoped<NotificationService>();
//builder.Services.AddScoped<TooltipService>();
//builder.Services.AddScoped<ContextMenuService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowBlazorWasm");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
