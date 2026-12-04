using AutoMapper;
using FluentValidation;
using FluentValidation.TestHelper;
using LibraryManagement.Application.AutoMapper;
using LibraryManagement.Application.BusinessLayer;
using LibraryManagement.Application.BusinessLayer.AppService;
using LibraryManagement.Application.Contracts.Interfaces;
using LibraryManagement.Application.Contracts.Validators.BookValidations;
using LibraryManagement.Application.Contracts.Validators.FineValidation;
using LibraryManagement.Application.Contracts.Validators.UserValidations;
using LibraryManagement.Application.Repository;
using LibraryManagement.Controllers;
using LibraryManagement.Domain.DomainService;
using LibraryManagement.EntityFrameworkCore.Library_DbContext;
using LibraryManagement.GlobalExceptionMiddleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.AspNetCore;
using Serilog.Sinks.File;
using System.Net.Http.Headers;
using System.Text;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// Add services to the containe
builder.Services.AddDbContext<LibraryDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();

builder.Host.UseSerilog();
builder.Services.AddAutoMapper(cfg => {}, typeof(Program));
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var logger = context.HttpContext.RequestServices
            .GetRequiredService<ILogger<Program>>();

        foreach (var state in context.ModelState)
        {
            foreach (var error in state.Value.Errors)
            {
                logger.LogWarning(
                    "Validation failed. Field: {Field}, Error: {Error}",
                    state.Key,
                    error.ErrorMessage);
            }
        }

        return new BadRequestObjectResult(context.ModelState);
    };
});

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            context.HandleResponse();

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            var logger = context.HttpContext.RequestServices
        .GetRequiredService<ILogger<Program>>();

            logger.LogWarning(
                "Unauthorized access attempt. Path: {Path}",
                context.Request.Path);
            await context.Response.WriteAsJsonAsync(new
            {
                Message = "Geçersiz veya eksik token."
            });
        },

        OnForbidden = async context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            var logger = context.HttpContext.RequestServices
        .GetRequiredService<ILogger<Program>>();

            logger.LogWarning(
                "Forbidden access attempt. Path: {Path}",
                context.Request.Path);
            await context.Response.WriteAsJsonAsync(new
            {
                Message = "Bu işlemi yapma yetkiniz yok."
            });
        }
    };
});
builder.Services.AddScoped<IUserAppService, UserAppService>();
builder.Services.AddScoped<IBookAppService, BookAppService>();
builder.Services.AddScoped<IFineAppService, FineAppService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<FineRepository>();
builder.Services.AddScoped<BookRepository>();
builder.Services.AddScoped<UserBookRepository>();
builder.Services.AddScoped<UserValidationRepository>();
builder.Services.AddScoped<IJWTAppService, JWTAppService>();

builder.Services.AddScoped<UserDomainService>();
builder.Services.AddScoped<BorrowDomainService>();
builder.Services.AddScoped<FineDomainService>();

builder.Services.AddValidatorsFromAssemblyContaining<BookCreateValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<BookListFilterValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<BookUpdateValidator>(); 
builder.Services.AddValidatorsFromAssemblyContaining<BookReturnValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserCreateValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<UserUpdateValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<FineViewValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<FinePayValidator>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorization();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
app.UseGlobalExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
