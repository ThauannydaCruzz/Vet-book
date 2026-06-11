using Serilog;
using VetBook.API.Extensions;
using VetBook.API.Middlewares;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/vetbook-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

try
{
    Log.Information("Iniciando VetBook API com Supabase PostgreSQL...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    builder.Services.AddControllers()
        .AddJsonOptions(o =>
        {
            o.JsonSerializerOptions.PropertyNamingPolicy        = System.Text.Json.JsonNamingPolicy.CamelCase;
            o.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        });
    builder.Services.AddEndpointsApiExplorer();

    builder.Services
        .AddDatabase(builder.Configuration)
        .AddRepositories()
        .AddUnitOfWorks()
        .AddAutoMapperProfiles()
        .AddValidators()
        .AddUseCases()
        .AddApplicationServices()
        .AddJwtAuthentication(builder.Configuration)
        .AddSwagger()
        .AddCorsPolicy();

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        try
        {
            var cadastro = scope.ServiceProvider
                .GetRequiredService<VetBook.CadastroContext.Infrastructure.Data.CadastroDbContext>();
            var podeConectar = cadastro.Database.CanConnect();
            if (podeConectar)
                Log.Information("Conexao com Supabase PostgreSQL estabelecida com sucesso.");
            else
                Log.Warning("Nao foi possivel conectar ao Supabase. Verifique a senha na connection string.");
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Erro ao verificar conexao com Supabase. Verifique a connection string em appsettings.json.");
        }
    }

    app.UseMiddleware<GlobalExceptionMiddleware>();

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "VetBook API v1");
        c.RoutePrefix = string.Empty; // Swagger fica na raiz: http://localhost:5000/
        c.DocumentTitle = "VetBook API";
        c.DefaultModelsExpandDepth(1);
        c.DefaultModelExpandDepth(2);
        c.DisplayRequestDuration();
        c.EnableFilter();
        c.EnableDeepLinking();
    });

    app.UseSerilogRequestLogging();

    app.UseCors("AllowAll");

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow, Database = "Supabase PostgreSQL" });

    Log.Information("VetBook API iniciada com sucesso.");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Falha critica ao iniciar a aplicacao.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }
