using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Equipment.Commands.Create;

public sealed class CreateEquipmentCommandValidator : AbstractValidator<CreateEquipmentCommand>
{
    public CreateEquipmentCommandValidator()
    {
        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Kategorija opreme nije ispravna.");

        // Veličina je opcionalna; provjeravamo samo dužinu ako je upisana.
        RuleFor(x => x.Size)
            .MaximumLength(EquipmentEntity.Constraints.SizeMaxLength)
                .WithMessage($"Veličina može imati najviše {EquipmentEntity.Constraints.SizeMaxLength} znakova.");

        // Pravilo iz issuea B4: količina opreme nije negativna (nula je dozvoljena).
        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Količina ne može biti negativna.");

        RuleFor(x => x.Condition)
            .IsInEnum().WithMessage("Stanje opreme nije ispravno.");
    }
}