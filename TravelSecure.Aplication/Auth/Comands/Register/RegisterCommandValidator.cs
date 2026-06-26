using FluentValidation;
using TravelSecure.Aplication.Auth.Comands.Register;

namespace TravelSecure.Aplication.Auth.Comands.Register;

/// <summary>
/// Validador para el comando de registro. Asegura que todos los datos requeridos
/// cumplan con las reglas de negocio antes de procesarlos.
/// Usa FluentValidation para una validación fluida y legible.
/// </summary>
public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        // Validar nombre: obligatorio y máximo 100 caracteres
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100);

        // Validar apellido: obligatorio y máximo 100 caracteres
        RuleFor(x => x.Lastname)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MaximumLength(100);

        // Validar email: obligatorio, formato válido y máximo 200 caracteres
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio.")
            .EmailAddress().WithMessage("Formato de email inválido.")
            .MaximumLength(200);

        // Validar contraseña: obligatoria y mínimo 6 caracteres
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres.");
    }
}
