using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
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
                .MinimumLength(8)
                .WithMessage("Şifre en az 8 karakterli olmalıdır.");
        }
    }
}
