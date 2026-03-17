using CreditCardApi.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddApiServices();
builder.Services.AddSwaggerServices();

var app = builder.Build();

app.UseApiMiddleware();

app.Run();
