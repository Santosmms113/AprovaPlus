
using AprovaPlus.API.Data;
using AprovaPlus.API.DTOs;
using AprovaPlus.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AprovaPlus.API.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        AppDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<Usuario?> RegistrarAsync(RegistroDTO dados)
    {
        bool emailExiste = await _context.Usuarios
            .AnyAsync(u => u.Email == dados.Email);

        if (emailExiste)
            return null;

        var usuario = new Usuario
        {
            Nome = dados.Nome,
            Email = dados.Email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dados.Senha),
            Tipo = "Aluno"
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return usuario;
    }

    public async Task<string?> LoginAsync(LoginDTO dados)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == dados.Email);

        if (usuario == null)
            return null;

        bool senhaValida = BCrypt.Net.BCrypt.Verify(
            dados.Senha,
            usuario.SenhaHash
        );

        if (!senhaValida)
            return null;

        return GerarToken(usuario);
    }

    private string GerarToken(Usuario usuario)
    {
        var chave = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Chave JWT não configurada."
            );

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(chave)
        );

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256
        );

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Tipo)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
