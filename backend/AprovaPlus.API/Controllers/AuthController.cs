
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AprovaPlus.API.DTOs;
using AprovaPlus.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AprovaPlus.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(RegistroDTO dados)
    {
        if (string.IsNullOrWhiteSpace(dados.Nome) ||
            string.IsNullOrWhiteSpace(dados.Email) ||
            string.IsNullOrWhiteSpace(dados.Senha))
        {
            return BadRequest(new
            {
                mensagem = "Preencha todos os campos."
            });
        }

        if (dados.Senha.Length < 8)
        {
            return BadRequest(new
            {
                mensagem = "A senha deve possuir pelo menos 8 caracteres."
            });
        }

        var usuario = await _authService.RegistrarAsync(dados);

        if (usuario == null)
        {
            return Conflict(new
            {
                mensagem = "Este e-mail já está cadastrado."
            });
        }

        return Ok(new
        {
            mensagem = "Usuário cadastrado com sucesso!",
            usuario = new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.Tipo
            }
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dados)
    {
        if (string.IsNullOrWhiteSpace(dados.Email) ||
            string.IsNullOrWhiteSpace(dados.Senha))
        {
            return BadRequest(new
            {
                mensagem = "Informe o e-mail e a senha."
            });
        }

        var token = await _authService.LoginAsync(dados);

        if (token == null)
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        return Ok(new
        {
            mensagem = "Login realizado com sucesso!",
            token
        });
    }

    [Authorize]
    [HttpGet("perfil")]
    public IActionResult Perfil()
    {
        var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var nome = User.FindFirst(ClaimTypes.Name)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var tipo = User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new
        {
            id,
            nome,
            email,
            tipo
        });
    }
}
