using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.Validators.FineValidation
{
    public class FinePayValidator : AbstractValidator<PayFineDto>
    {
        public FinePayValidator() 
        {
            RuleFor(x => x.Payment).NotEmpty().WithMessage("Ödeme miktarı girilmelidir.");
        }
    }
}
