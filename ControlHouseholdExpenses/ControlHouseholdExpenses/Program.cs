using Microsoft.EntityFrameworkCore;
using ControlHouseholdExpenses.Infrastructure.Data;
using ControlHouseholdExpenses.Domain.Interfaces;
using ControlHouseholdExpenses.Infrastructure.Repositories;
using ControlHouseholdExpenses.Application.UseCases.People;
using ControlHouseholdExpenses.Application.UseCases.Category;
using ControlHouseholdExpenses.Application.UseCases.Transaction;
using FluentValidation;
using ControlHouseholdExpenses.API.Validators.Transaction;
using ControlHouseholdExpenses.Application.DTOs.Transaction;
using ControlHouseholdExpenses.Application.DTOs.People;
using ControlHouseholdExpenses.Validators.Category;
using ControlHouseholdExpenses.Application.DTOs.Category;
using System.Text;
using ControlHouseholdExpenses.Infrastructure.Services;
using ControlHouseholdExpenses.Application.UseCases.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;

/*
===============================================================
Fluxo da Aplicação

Controller → UseCase → Repository → Database

Controller
Responsável por receber requisições HTTP e retornar respostas.

UseCase
Responsável por executar regras de negócio da aplicação.

Repository
Responsável por acessar e persistir dados no banco.

Database
Armazenamento das informações da aplicação.

Essa separação segue princípios de Clean Architecture e DDD,
permitindo baixo acoplamento entre camadas e maior facilidade
de manutenção e evolução do sistema.
===============================================================
*/

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configuração do banco de dados
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registro automático de validators
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Add Validators Transaction
builder.Services.AddScoped<IValidator<CreateTransactionDto>, CreateTransactionDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateTransactionDto>, UpdateTransactionDtoValidator>();

// Add Validators People
builder.Services.AddScoped<IValidator<CreatePeopleDto>, CreatePeopleDtoValidator>();
builder.Services.AddScoped<IValidator<UpdatePeopleDto>, UpdatePeopleDtoValidator>();

// Add Validators Category
builder.Services.AddScoped<IValidator<CreateCategoryDto>, CreateCategoryDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateCategoryDto>, UpdateCategoryDtoValidator>();

// Add Interface/Repository.
builder.Services.AddScoped<IPeopleRepository, PeopleRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Add UseCases People.
builder.Services.AddScoped<CreatePeopleUseCase>();
builder.Services.AddScoped<GetAllPeopleUseCase>();
builder.Services.AddScoped<GetPeopleByIdUseCase>();
builder.Services.AddScoped<DeletePeopleUseCase>();
builder.Services.AddScoped<UpdatePeopleUseCase>();

// Add UseCases Category.
builder.Services.AddScoped<CreateCategoryUseCase>();
builder.Services.AddScoped<GetAllCategoryUseCase>();
builder.Services.AddScoped<GetCategoryByIdUseCase>();
builder.Services.AddScoped<UpdateCategoryUseCase>();

// Add UseCases Transaction.
builder.Services.AddScoped<CreateTransactionUseCase>();
builder.Services.AddScoped<GetAllTransactionsUseCase>();
builder.Services.AddScoped<GetTransactionByIdUseCase>();
builder.Services.AddScoped<UpdateTransactionUseCase>();
builder.Services.AddScoped<DeleteTransactionUseCase>();
builder.Services.AddScoped<GetLastHourTransactionsUseCase>();
builder.Services.AddScoped<GetTransactionTotalsUseCase>();
builder.Services.AddScoped<GetTransactionTotalsByPeopleUseCase>();
builder.Services.AddScoped<GetTransactionTotalsByCategoryUseCase>();

// Add UseCases Auth.
builder.Services.AddScoped<RegisterUserUseCase>();
builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<UpdateProfileUseCase>();

// Configuração do JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

// Configuração do CORS para permitir chamadas do frontend
// Durante o teste técnico, AllowAnyOrigin facilita a execução
// independentemente da porta/local onde o frontend estiver rodando.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Control Household Expenses API",
        Version = "v1",
        Description = "API de controle de gastos residenciais com arquitetura DDD"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT no formato: Bearer {seu_token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Habilita o CORS antes da autenticação/autorização
app.UseCors("FrontendPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();