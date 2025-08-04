using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Tienda.Microservicios.Autor.Api.Seguridad;
using System.Collections.Generic;
using System;

public class JwtService
{
    private readonly JwtSettings _jwtSettings;
    // Simulamos almacenamiento de refresh tokens en memoria (solo ejemplo)
    private static readonly Dictionary<string, (string Usuario, DateTime Expiracion)> refreshTokensStore = new();

    public JwtService(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    // Genera access_token y refresh_token, guarda refresh token
    public (string token, string refreshToken) GenerarTokens(string usuario)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, usuario) }),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var refreshTokenExpiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

        // Guardar refresh token en memoria (aquí va la BD o cache)
        refreshTokensStore[refreshToken] = (usuario, refreshTokenExpiration);

        return (tokenString, refreshToken);
    }

    // Refresca tokens validando el refresh token
    public (string token, string refreshToken)? Refresh(string refreshToken)
    {
        if (refreshTokensStore.TryGetValue(refreshToken, out var info))
        {
            if (info.Expiracion > DateTime.UtcNow)
            {
                var nuevosTokens = GenerarTokens(info.Usuario);

                // Opcional: evitar reuso de refresh token removiéndolo
                refreshTokensStore.Remove(refreshToken);

                return nuevosTokens;
            }
            else
            {
                refreshTokensStore.Remove(refreshToken);
                return null;
            }
        }

        return null;
    }

    // Solo genera un access token sin refresh token
    public string GetToken(string usuario)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, usuario) }),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
    public string GenerarToken(string nombreUsuario)
    {
        var claims = new[]
        {
        new Claim(ClaimTypes.Name, nombreUsuario)
    };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}