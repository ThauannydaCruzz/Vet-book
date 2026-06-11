using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetBook.API.Authentication;
using VetBook.CadastroContext.Application.UseCases.Donos;
using VetBook.SharedKernel.Common;

namespace VetBook.API.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[Tags("Auth")]
public class AuthController : ControllerBase
{
    private readonly ValidarCredenciaisDonoUseCase _validarDono;
    private readonly JwtTokenService _jwt;
    private readonly IConfiguration _config;

    public AuthController(ValidarCredenciaisDonoUseCase validarDono, JwtTokenService jwt, IConfiguration config)
    {
        _validarDono = validarDono;
        _jwt         = jwt;
        _config      = config;
    }

    /// <summary>Login unificado — aceita dono (CPF) ou administrador</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        // Verifica admin primeiro
        var adminUser  = _config["AdminSettings:Usuario"] ?? "admin";
        var adminSenha = _config["AdminSettings:Senha"]   ?? "admin123";

        if (request.Usuario == adminUser && request.Senha == adminSenha)
        {
            var adminToken = _jwt.GenerateToken(Guid.Empty, "Administrador", "Admin");
            return Ok(ApiResponse<object>.Ok(new
            {
                token   = adminToken,
                userId  = (string?)null,
                nome    = "Administrador",
                usuario = "Administrador",
                email   = (string?)null,
                role    = "Admin"
            }, "Login de administrador realizado com sucesso."));
        }

        // Valida como dono usando o campo 'usuario' como CPF
        var dono = await _validarDono.ExecuteAsync(request.Usuario, request.Senha, ct);
        if (dono == null)
            return Unauthorized(ApiResponse<object>.Fail("CPF ou senha invalidos."));

        var token = _jwt.GenerateToken(dono.Id, dono.Nome, "Dono");

        return Ok(ApiResponse<object>.Ok(new
        {
            token,
            userId  = dono.Id.ToString(),
            nome    = dono.Nome,
            usuario = dono.Nome,
            email   = dono.Email,
            role    = "Dono"
        }, "Login realizado com sucesso."));
    }

    /// <summary>Valida o token JWT atual</summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        var userId = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        var nome   = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Name)?.Value;
        var role   = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        return Ok(ApiResponse<object>.Ok(new { userId, nome, role }, "Token valido."));
    }
}

public record LoginRequest(string Usuario, string Senha);
