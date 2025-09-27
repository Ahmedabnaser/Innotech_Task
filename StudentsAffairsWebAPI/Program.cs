using Microsoft.EntityFrameworkCore;
using StudentsAffairsWebAPI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string connectingString = "Data Source=.;Initial Catalog=StudentsAffairsDB;Trusted_Connection=True;Encrypt=True;Trust Server Certificate=True";

builder.Services.AddDbContext<StudentsAffairsDbContext>(options => options
                .UseSqlServer(connectingString));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
