using FluentValidation;

namespace TravelSecure.Aplication.Auth.Comands.Login;

/// <summary>
/// Validador para el comando de login. Valida que las credenciales cumplan con
/// los requisitos mínimos antes de procesarlas.
/// </summary>
public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        // Validar email: obligatorio y formato válido
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio.")
            .EmailAddress().WithMessage("Formato de email inválido.");

        // Validar contraseña: obligatoria
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.");
    }
}
