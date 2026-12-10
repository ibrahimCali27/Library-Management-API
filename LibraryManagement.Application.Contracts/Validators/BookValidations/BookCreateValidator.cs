using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Domain.Shared;

namespace LibraryManagement.Application.Contracts.Validators.BookValidations{
    public class BookCreateValidator: AbstractValidator<BookCreateDto>
    {
        public BookCreateValidator()
        {
            
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Writer)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Genre)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Count)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.BookISBN)
                .NotEmpty()
                .Length(LibraryConsts.ISBNLength)
                .Matches(@"^\d{13}$")
                .WithMessage("ISBN 13 rakamdan oluşmalıdır.");
        }
    } 
}