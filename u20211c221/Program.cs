using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using u20211c221.IAM.Application.Internal.CommandServices;
using u20211c221.IAM.Application.Internal.OutboundServices;
using u20211c221.IAM.Application.Internal.QueryServices;
using u20211c221.IAM.Domain.Repositories;
using u20211c221.IAM.Domain.Services;
using u20211c221.IAM.Infrastructure.Hashing.BCrypt.Services;
using u20211c221.IAM.Infrastructure.Persistence.EFC.Repositories;
using u20211c221.IAM.Infrastructure.Tokens.JWT.Configuration;
using u20211c221.IAM.Infrastructure.Tokens.JWT.Services;
using u20211c221.IAM.Interfaces.ACL;
using u20211c221.IAM.Interfaces.ACL.Services;
using u20211c221.Plans.Application.Internal.CommandServices;
using u20211c221.Plans.Application.Internal.QueryServices;
using u20211c221.Plans.Domain.Repositories;
using u20211c221.Plans.Domain.Services;
using u20211c221.Plans.Infrastructure.Persistence.EFC.Repositories;
using u20211c221.Profile.Application.Internal.CommandServices;
using u20211c221.Profile.Application.Internal.QueryServices;
using u20211c221.Profile.Domain.Repositories;
using u20211c221.Profile.Domain.Services;
using u20211c221.Profile.Infrastructure.Persistence.EFC.Repositories;
using u20211c221.Shared.Domain.Repositories;
using u20211c221.Shared.Infrastructure.Interfaces.ASP.Configuration;
using u20211c221.Shared.Infrastructure.Persistence.EFC.Configuration;
using u20211c221.Shared.Infrastructure.Persistence.EFC.Repositories;
using u20211c221.Suscriptions.Application.Internal.CommandServices;
using u20211c221.Suscriptions.Application.Internal.QueryServices;
using u20211c221.Suscriptions.Domain.Repositories;
using u20211c221.Suscriptions.Domain.Services;
using u20211c221.Suscriptions.Infrastructure.Persistence.EFC.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container. 

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy",
        policy => policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

if (connectionString == null) throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    else if (builder.Environment.IsProduction())
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Error);
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "Backend Development for Web Applications - HostelManagers",
            Version = "v1",
            Description = "This is a project developed by Software Engineering students from the Web Applications course.",
            TermsOfService = new Uri("https://github.com/velardesoft"),
            Contact = new OpenApiContact
            {
                Name = "Todos los Integrantes de HostelManagers",
                Email = "u20211c221@upc.edu.pe"
            },
            License = new OpenApiLicense
            {
                Name = "Apache 2.0",
                Url = new Uri("https://www.apache.org/licenses/LICENSE-2.0.html")
            }
        });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "bearer"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
    options.EnableAnnotations();
});

// Dependency Suscriptions
builder.Services.AddScoped<ISuscriptionRepository, SuscriptionRepository>();
builder.Services.AddScoped<ISuscriptionCommandService, SuscriptionCommandService>(); 
builder.Services.AddScoped<ISuscriptionQueryService, SuscriptionQueryService>();

// Dependency Plans
builder.Services.AddScoped<IPlanRepository, PlanRepository>(); 
builder.Services.AddScoped<IPlanCommandService, PlanCommandService>();
builder.Services.AddScoped<IPlanQueryService, PlanQueryService>(); 

// Dependency Profiles
builder.Services.AddScoped<IProfileRepository, ProfileRepository>(); 
builder.Services.AddScoped<IProfileCommandService, ProfileCommandService>();
builder.Services.AddScoped<IProfileQueryService, ProfileQueryService>(); 

// TokenSettings Configuration
builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<IIamContextFacade, IamContextFacade>();


// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Verify if the database exists and create it if it doesn't
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();

    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Apply CORS Policy
app.UseCors("AllowAllPolicy");


app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();