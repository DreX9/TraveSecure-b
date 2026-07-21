using FluentValidation;

namespace TravelSecure.Aplication.Incidents.Comands.CreateIncident;

public class CreateIncidentCommandValidator : AbstractValidator<CreateIncidentCommand>
{
    public CreateIncidentCommandValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("UserId inválido");
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).WithMessage("Latitud inválida");
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).WithMessage("Longitud inválida");
        RuleFor(x => x.Description).MaximumLength(1000).WithMessage("La descripción es muy larga");
    }
}
