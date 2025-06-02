using RaspberryPiData.Core.Interfaces;
using RaspberryPiData.Services;
using RaspberryPiData.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IRaspberryPiDataService, RaspberryPiDataService>();
builder.Services.AddScoped<IDataNotifier, DataNotifier>();

//builder.WebHost.UseUrls("http://192.168.254.242:7246");//todo

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHub<DataHub>("/hub/data");

app.Run();
