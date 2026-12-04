using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.Validators.UserValidations
{
    public class UserUpdateValidator : AbstractValidator<UserUpdateDto>
    {
        public UserUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("İsim boş bırakılamaz.")
                .MinimumLength(3)
                .WithMessage("İsim en az 3 karakter olmalıdır.");

            RuleFor(x => x.Surname)
                .NotEmpty()
                .WithMessage("Soyisim boş bırakılamaz.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Şifre boş bırakılamaz.")
                .MinimumLength(8)
                .WithMessage("Şifre en az 8 karakterli olmalıdır.");

            RuleFor(X => X.MembershipType)
                .NotEmpty()
                .WithMessage("Bir üyelik seçilmelidir.");

        }
    }
}
