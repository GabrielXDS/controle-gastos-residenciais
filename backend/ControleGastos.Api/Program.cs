using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.Services;

// =============================================
// Program.cs — Ponto de entrada da aplicação
// Configura DI, CORS, JSON, Swagger e banco de dados
// =============================================

var builder = WebApplication.CreateBuilder(args);

// --- Configuração do banco de dados SQLite via EF Core ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Registro dos serviços na injeção de dependência (Scoped) ---
builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ITransacaoService, TransacaoService>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();

// --- Configuração dos controllers com serialização de enums como string ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serializa enums (TipoTransacao, Finalidade) como texto ao invés de número
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// --- Swagger para documentação interativa da API ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Controle de Gastos Residenciais API",
        Version = "v1",
        Description = "API para gerenciamento de gastos residenciais com cadastro de pessoas, categorias e transações."
    });

    // Inclui os comentários XML na documentação do Swagger
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// --- Configuração do CORS para permitir requisições do frontend React ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // URL padrão do Vite dev server
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// --- Garante que o banco de dados SQLite é criado na inicialização ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// --- Pipeline de middleware ---
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();
