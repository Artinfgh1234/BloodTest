using Blood.EntityFrameWork;
using Blood.EntityFrameWork.People;
using Blood.EntityFrameWork.Personales;
using Blood.EntityFrameWork.Testes;
using Blood.Servies.Commna;
using Blood.Servies.People;
using Blood.Servies.People.Contract;
using Blood.Servies.Personales;
using Blood.Servies.Personales.Contract;
using Blood.Servies.Testes;
using Blood.Servies.Testes.Contract;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<PersonServies,PersonAppServies>();
builder.Services.AddScoped<PersonRepostory, PersonEFRepostory>();
builder.Services.AddScoped<PersonalServies ,PersonalAppServies>();
builder.Services.AddScoped<PersonalRepostory, PersonalEFReposotry>();
builder.Services.AddScoped<TestServies, TestAppServies>();
builder.Services.AddScoped<TestRepostory, TestEFreposotry>();
builder.Services.AddScoped<UnitOfwork, EFUnitOfwork>();










builder.Services.AddDbContext<EFDataContext>(options =>
{
    options.UseSqlServer(config.GetConnectionString("SqlServer"));
});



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
