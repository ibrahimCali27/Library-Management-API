using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using LibraryManagement.Domain.Shared;
namespace LibraryManagement.Application.Contracts.Validators.UserValidations
{
    public class LoginValidator : AbstractValidator<LoginDto>
    {   
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(LibraryConsts.PasswordMinLength)
                .WithMessage($"Şifre en az {LibraryConsts.PasswordMinLength} karakterli olmalıdır.");
        }
    }
}
