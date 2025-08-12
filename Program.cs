using System.Text;
using apiCarrinho.Repositories;
using apiCleanPet;
using apiCleanPet.Repositories;
using apiCleanPet.Repositories.IRepositories;
using apiCleanPet.Repository;
using apiCleanPet.Repository.Interfaces;
using apiCleanPet.Service;
using apiCleanPet.Service.Interfaces;
using apiCleanPet.Services;
using CadastroPetAPI.Repositories;
using CadastroPetAPI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SeuNamespace.Repositories;
using SeuNamespace.Services;

var builder = WebApplication.CreateBuilder(args);

// ✅ CORS correto para o frontend em http://localhost:5173
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:5173")
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .AllowCredentials();
                      });
});

// 🔐 Leitura da configuração do token
var jwtToken = builder.Configuration.GetSection("JwtTokenConfig");
builder.Services.Configure<JwtTokenConfig>(jwtToken);
var JwtTokenConfig = jwtToken.Get<JwtTokenConfig>();

// 🔐 Validação do token JWT
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAudience = JwtTokenConfig.Audience,
            ValidIssuer = JwtTokenConfig.Issuer,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(JwtTokenConfig.SecretKey))
        };
    });

// 🔗 Banco de dados MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(op =>
    op.UseMySql(connectionString, ServerVersion.Parse("5.7.0")));

// 🔧 Injeção de dependências
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IPetRepository, PetRepository>();
builder.Services.AddScoped<ICarrinhoItemRepository, CarrinhoItemRepository>();
builder.Services.AddScoped<ICarrinhoItemService, CarrinhoItemService>();
builder.Services.AddScoped<IServicoRepository, ServicoRepository>();
builder.Services.AddScoped<IServicoService, ServicoService>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IProdutoService, ProdutoService>();
builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
builder.Services.AddScoped<IAgendamentoService, AgendamentoService>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IAnimalService, AnimalService>();
builder.Services.AddScoped<IRacaService, RacaService>();
builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();
builder.Services.AddScoped<IRacaRepository, RacaRepository>();
builder.Services.AddScoped<ITamanhoPeloRepository, TamanhoPeloRepository>();
builder.Services.AddScoped<ITamanhoPeloService, TamanhoPeloService>();
builder.Services.AddScoped<ICategoriaComplementarRepository, CategoriaComplementarRepository>();
builder.Services.AddScoped<ICategoriaComplementarService, CategoriaComplementarService>();
builder.Services.AddScoped<ISubCategoriaRepository, SubCategoriaRepository>();
builder.Services.AddScoped<ISubCategoriaService, SubCategoriaService>();
// 📘 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "API Clean Pet",
        Version = "v1"
    });

    // 🔐 JWT no Swagger
    var securityScheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Insira: Bearer {seu_token_jwt}"
    };

    var securityRequirement = new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    };

    options.AddSecurityDefinition("Bearer", securityScheme);
    options.AddSecurityRequirement(securityRequirement);
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();

var app = builder.Build();

// ✅ Usa CORS corretamente (com credenciais)
app.UseCors(MyAllowSpecificOrigins);

// 🔧 Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
