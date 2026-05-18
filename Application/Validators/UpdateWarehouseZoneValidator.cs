using Application.WarehouseZones.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Validators
{
    public class UpdateWarehouseZoneValidator : AbstractValidator<UpdateZone.Command>
    {
        public UpdateWarehouseZoneValidator()
        {
            RuleFor(x => x.WarehouseZoneDto.Capacity)
                .GreaterThan(0).WithMessage("Capacity must be greater than 0.");

            RuleFor(x => x.WarehouseZoneDto.Name)
                .NotEmpty();
        }
    }
}
