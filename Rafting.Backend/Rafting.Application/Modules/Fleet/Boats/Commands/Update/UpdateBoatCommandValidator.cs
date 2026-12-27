using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Boats.Commands.Update;

public sealed class UpdateBoatCommandValidator : AbstractValidator<UpdateBoatCommand>
{
    public UpdateBoatCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Naziv čamca je obavezan.")
            .MaximumLength(BoatEntity.Constraints.NameMaxLength)
                .WithMessage($"Naziv može imati najviše {BoatEntity.Constraints.NameMaxLength} znakova.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Tip čamca nije ispravan.");

        RuleFor(x => x.Capacity)
            .InclusiveBetween(BoatEntity.Constraints.MinCapacity, BoatEntity.Constraints.MaxCapacity)
                .WithMessage($"Kapacitet mora biti između {BoatEntity.Constraints.MinCapacity} i {BoatEntity.Constraints.MaxCapacity}.");

        RuleFor(x => x.Condition)
            .IsInEnum().WithMessage("Stanje čamca nije ispravno.");
    }
}