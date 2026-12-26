using Microsoft.Extensions.Options;
using Ocelot.Configuration.File;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using StoreServices.Api.Gateway.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json");
builder.Services.AddOcelot(builder.Configuration);
builder.Services.AddSingleton<IPostConfigureOptions<FileConfiguration>, DownstreamServicesConfiguration>();

var app = builder.Build();

await app.UseOcelot();

await app.RunAsync();
