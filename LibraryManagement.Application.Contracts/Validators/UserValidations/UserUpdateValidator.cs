using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using LibraryManagement.Domain.Shared;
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
                .MinimumLength(LibraryConsts.NameMinLength)
                .WithMessage($"İsim en az {LibraryConsts.NameMinLength} karakter olmalıdır.").
                MaximumLength(LibraryConsts.NameMaxLength)
                .WithMessage($"İsim en fazla {LibraryConsts.NameMinLength} karakter olmalıdır.");

            RuleFor(x => x.Surname);

            RuleFor(x => x.Password)
                .MinimumLength(LibraryConsts.PasswordMinLength)
                .WithMessage($"Şifre en az {LibraryConsts.PasswordMinLength} karakterli olmalıdır.");

        }
    }
    public class MembershipUpdateValidator : AbstractValidator<MembershipUpdateDto>
    {
        public MembershipUpdateValidator()
        {
            RuleFor(x => x.MembershipType).NotEmpty();

            RuleFor(x => x.Price).GreaterThanOrEqualTo(0);

        }
    }
}
