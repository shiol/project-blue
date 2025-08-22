using Agenda.Data;
using Agenda.Handlers;
using Agenda.Mappings;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=agenda.db"));

builder.Services.AddScoped<ContatoCommandHandler>();
builder.Services.AddScoped<ContatoQueryHandler>();
builder.Services.AddAutoMapper(typeof(ContatoProfile));
builder.Services.AddFluentValidation(fv =>
    fv.RegisterValidatorsFromAssemblyContaining<Program>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
