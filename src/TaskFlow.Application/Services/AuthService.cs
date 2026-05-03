using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

/// <summary>
/// Servicio de autenticacion: orquesta el registro y login de usuarios.
/// 
/// RESPONSABILIDADES:
/// - Validar que el email/username no existan (regla de negocio)
/// - Delegar el hashing de contrasena al PasswordHasher (Infrastructure)
/// - Generar token JWT via IJwtTokenGenerator (Infrastructure)
/// 
/// Este servicio NO sabe COMO se hashea la contrasena ni COMO se genera el token.
/// Solo sabe QUE necesita hacerlo. Esto es inversion de dependencias (D de SOLID).
/// </summary>
public class AuthService : IAuthService
{
    private readonly IRepository<User> _userRepository;
    private readonly IJwtTokenGenerator _jwtGenerator;

    public AuthService(IRepository<User> userRepository, IJwtTokenGenerator jwtGenerator)
    {
        _userRepository = userRepository;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Regla de negocio: email unico en el sistema
        var existingUsers = await _userRepository.GetAllAsync(u => u.Email == dto.Email);
        if (existingUsers.Any())
            throw new DomainException("El email ya esta registrado");

        // Regla de negocio: username unico
        var existingUsername = await _userRepository.GetAllAsync(u => u.Username == dto.Username);
        if (existingUsername.Any())
            throw new DomainException("El nombre de usuario ya existe");

        // Hash de contrasena: se usa BCrypt con salt automatico
        // El factor de costo 12 es un balance entre seguridad y rendimiento
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 12);

        var user = new User(dto.Username, dto.Email, passwordHash);
        await _userRepository.AddAsync(user);

        var token = _jwtGenerator.GenerateToken(user.Id, user.Username, user.Email, user.Role.ToString());
        return new AuthResponseDto(token, user.Username, user.Email, user.Role.ToString());
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        // Buscar por email (unico)
        var users = await _userRepository.GetAllAsync(u => u.Email == dto.Email && u.IsActive);
        var user = users.FirstOrDefault()
            ?? throw new DomainException("Credenciales invalidas", 401);

        // Verificar contrasena con BCrypt
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new DomainException("Credenciales invalidas", 401);

        var token = _jwtGenerator.GenerateToken(user.Id, user.Username, user.Email, user.Role.ToString());
        return new AuthResponseDto(token, user.Username, user.Email, user.Role.ToString());
    }
}
