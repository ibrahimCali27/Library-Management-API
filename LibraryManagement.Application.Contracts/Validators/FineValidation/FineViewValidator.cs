using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.Validators.FineValidation
{
    public class FineViewValidator : AbstractValidator<ViewFineDto>
    {
        public FineViewValidator() 
        {
            RuleFor(x=>x.Id).NotEmpty().WithMessage("Kullanıcı bilgisi girilmelidir.");
        }
    }
}
