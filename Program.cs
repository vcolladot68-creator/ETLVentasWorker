using ETLVentasWorker;
using ETLVentasWorker.Extractors;
using ETLVentasWorker.Interfaces;
using ETLVentasWorker.Staging;

var builder = Host.CreateApplicationBuilder(args);

// Worker
builder.Services.AddHostedService<Worker>();

// Servicios
builder.Services.AddSingleton<IExtractor, CsvExtractor>();
builder.Services.AddSingleton<IStagingLoader, StagingLoader>();

var host = builder.Build();

host.Run();