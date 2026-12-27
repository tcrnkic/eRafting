using Rafting.Domain.Entities.Fleet;

namespace Rafting.Application.Modules.Fleet.Equipment.Commands.Update;

public sealed class UpdateEquipmentCommandValidator : AbstractValidator<UpdateEquipmentCommand>
{
    public UpdateEquipmentCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Kategorija opreme nije ispravna.");

        RuleFor(x => x.Size)
            .MaximumLength(EquipmentEntity.Constraints.SizeMaxLength)
                .WithMessage($"Veličina može imati najviše {EquipmentEntity.Constraints.SizeMaxLength} znakova.");

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Količina ne može biti negativna.");

        RuleFor(x => x.Condition)
            .IsInEnum().WithMessage("Stanje opreme nije ispravno.");
    }
}