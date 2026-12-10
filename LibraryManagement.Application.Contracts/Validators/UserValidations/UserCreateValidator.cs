using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using LibraryManagement.Domain.Shared;

namespace LibraryManagement.Application.Contracts.Validators.UserValidations
{
    public class UserCreateValidator: AbstractValidator<UserCreateDto>
    {
        public UserCreateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("İsim boş bırakılamaz.")
                .MinimumLength(LibraryConsts.NameMinLength)
                .WithMessage($"İsim en az {LibraryConsts.NameMinLength} karakter olmalıdır.").
                MaximumLength(LibraryConsts.NameMaxLength)
                .WithMessage($"İsim en fazla {LibraryConsts.NameMinLength} karakter olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Surname)
                .NotEmpty()
                .WithMessage("Soyisim boş bırakılamaz.");
            
            RuleFor(x=>x.Password)
                .NotEmpty()
                .MinimumLength(LibraryConsts.PasswordMinLength)
                .WithMessage($"Şifre en az {LibraryConsts.PasswordMinLength} karakterli olmalıdır.");

            RuleFor(X => X.MembershipType)
                .NotEmpty()
                .WithMessage("Bir üyelik seçilmelidir.");

        }
    }
}
