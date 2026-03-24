using AutoMapper;
using Emprestimos.Api.Configurations;
using Emprestimos.Application.UseCases.Parcelas;
using Emprestimos.Application.UseCases.Clientes;
using Emprestimos.Application.UseCases.Emprestimos;
using Emprestimos.Application.UseCases.Implementations.BoletoUseCase;
using Emprestimos.Application.UseCases.Implementations.CreateClienteUseCase;
using Emprestimos.Application.UseCases.Implementations.CreateEmprestimoUseCase;
using Emprestimos.Domain.Interfaces.Repositories;
using Emprestimos.Domain.Validation;
using Emprestimos.Infrastructure.Context;
using Emprestimos.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var mappingConfig = new MapperConfiguration(c =>
{
    c.AddProfile(new AutomapperConfig());
});

IMapper mapper = mappingConfig.CreateMapper();
builder.Services.AddSingleton(mapper);

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICreateEmprestimoUseCase, CreateEmprestimoUseCase>();
builder.Services.AddScoped<ICreateClienteUseCase, CreateClienteUseCase>();
builder.Services.AddScoped<IGetClienteByIdUseCase, GetClienteByIdUseCase>();
builder.Services.AddScoped<IGetEmprestimoByIdUseCase, GetEmprestimoByIdUseCase>();

builder.Services.AddScoped<IGenerateParcelasUseCase, GenerateParcelasUseCase>();

builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IEmprestimoRepository, EmprestimoRepository>();
builder.Services.AddScoped<IParcelaRepository, ParcelaRepository>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (DomainExceptionValidation ex)
    {
        context.Response.StatusCode = 400;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            errors = ex.Errors
        });
    }
    catch (Exception)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            errors = new[] { "Falha interna no servidor." }
        });
    }
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
