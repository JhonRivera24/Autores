using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tienda.Microservicios.Autor.Api.Seguridad;
using Tienda.Microservicios.Autor.Api.Persistencia;
using Tienda.Microservicios.Autor.Modelo;
using Tienda.Microservicios.Autor.Api.Modelo;

namespace Tienda.Microservicios.Autor.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ContextoAutor _context;
        private readonly JwtService _jwtService;

        public AuthController(ContextoAutor context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Nombre == request.Usuario || u.Correo == request.Usuario);

            if (usuario == null)
                return Unauthorized("Usuario no encontrado.");

            if (usuario.PasswordHash != request.Password)
                return Unauthorized("Contraseña incorrecta.");

            var (token, refreshToken) = _jwtService.GenerarTokens(usuario.Nombre);

            // Guardar refresh token en BD
            var existente = _context.RefreshTokens.FirstOrDefault(rt => rt.UsuarioId == usuario.Id);
            if (existente != null)
            {
                existente.Token = refreshToken;
                existente.ExpiryDate = DateTime.UtcNow.AddMinutes(30); // o la duración que quieras
            }
            else
            {
                _context.RefreshTokens.Add(new RefreshToken
                {
                    UsuarioId = usuario.Id,
                    Token = refreshToken,
                    ExpiryDate = DateTime.UtcNow.AddMinutes(30)
                });
            }
            _context.SaveChanges();

            return Ok(new
            {
                access_token = token,
                refresh_token = refreshToken
            });
        }

        // Nuevo refresh que pide usuario y contraseña
        [HttpPost("refresh")]
        [AllowAnonymous]
        public IActionResult Refresh([FromBody] RefreshWithCredentialsRequest request)
        {
            // Validar usuario y contraseña
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Nombre == request.Usuario || u.Correo == request.Usuario);
            if (usuario == null)
                return Unauthorized("Usuario no encontrado.");

            if (usuario.PasswordHash != request.Password)
                return Unauthorized("Contraseña incorrecta.");

            // Buscar refresh token en BD para ese usuario
            var refreshTokenEnDb = _context.RefreshTokens.FirstOrDefault(rt => rt.UsuarioId == usuario.Id);

            if (refreshTokenEnDb == null)
                return Unauthorized("No hay refresh token registrado para este usuario.");

            if (refreshTokenEnDb.Token != request.RefreshToken)
                return Unauthorized("Refresh token no coincide.");

            if (refreshTokenEnDb.ExpiryDate < DateTime.UtcNow)
                return Unauthorized("Refresh token expirado.");

            // Generar nuevos tokens
            var (nuevoAccessToken, nuevoRefreshToken) = _jwtService.GenerarTokens(usuario.Nombre);

            // Actualizar refresh token en BD
            refreshTokenEnDb.Token = nuevoRefreshToken;
            refreshTokenEnDb.ExpiryDate = DateTime.UtcNow.AddMinutes(30);

            _context.SaveChanges();

            return Ok(new
            {
                access_token = nuevoAccessToken,
                refresh_token = nuevoRefreshToken
            });
        }

        [HttpGet("usuario")]
        [Authorize]
        public IActionResult ObtenerUsuario()
        {
            var identity = HttpContext.User.Identity as ClaimsIdentity;

            if (identity != null)
            {
                var usuarioClaim = identity.FindFirst(ClaimTypes.Name);
                var usuario = usuarioClaim?.Value;

                return Ok(new
                {
                    mensaje = "Token válido",
                    usuario
                });
            }

            return Unauthorized("No se pudo leer el token.");
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Registrar([FromBody] RegisterRequest request)
        {
            var existeUsuario = _context.Usuarios.Any(u => u.Nombre == request.Nombre || u.Correo == request.Correo);

            if (existeUsuario)
                return BadRequest("El usuario o correo ya están registrados.");

            var nuevoUsuario = new Usuario
            {
                Nombre = request.Nombre,
                Correo = request.Correo,
                PasswordHash = request.Password, // texto plano (temporal)
                FechaCreacion = DateTime.UtcNow
            };

            _context.Usuarios.Add(nuevoUsuario);
            _context.SaveChanges();

            return Ok(new { mensaje = "Usuario registrado correctamente." });
        }
    }

    public class LoginRequest
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
    }

    public class RefreshWithCredentialsRequest
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
        public string RefreshToken { get; set; }
    }

    public class RegisterRequest
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Password { get; set; }
    }
}