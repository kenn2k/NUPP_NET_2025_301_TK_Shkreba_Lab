using HospitalSystem.Common;
using HospitalSystem.Infrastructure;
using HospitalSystem.Infrastructure.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<HospitalSystemContext>();


builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));


builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(GenericHospitalServiceAsync<>));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();   
    app.UseSwaggerUI(); 
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
