using Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddCoreServices();

var app = builder.Build();

var apprun = ActivatorUtilities.CreateInstance<CoreLogic>(app.Services);
apprun.Run();
