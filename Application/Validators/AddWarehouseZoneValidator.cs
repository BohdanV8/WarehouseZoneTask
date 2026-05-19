using Application.WarehouseZones.Commands;
using Application.WarehouseZones.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Validators
{
    public class AddWarehouseZoneValidator : AbstractValidator<AddWarehouseZone.Command>
    {
        public AddWarehouseZoneValidator()
        {
            RuleFor(x => x.CreateWarehouseZoneDto.Code)
                .NotEmpty()
                .Length(3, 20).WithMessage("Code must be between 3 and 20 characters.")
                .Matches("^[A-Z0-9-]+$").WithMessage("Code must contain only uppercase letters, numbers, and dashes.");

            RuleFor(x => x.CreateWarehouseZoneDto.Capacity)
                .GreaterThan(0).WithMessage("Capacity must be greater than 0.");

            RuleFor(x => x.CreateWarehouseZoneDto.Name)
                .NotEmpty();
            RuleFor(x => x.CreateWarehouseZoneDto.WarehouseId).NotEmpty();
        }
    }
}
