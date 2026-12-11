using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;

namespace LibraryManagement.Application.Contracts.Validators.BookValidations
{
    public class BookListFilterValidator : AbstractValidator<BookListSearchDto>
    {
        public BookListFilterValidator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Name));

            RuleFor(x => x.Writer)
                .MaximumLength(100).When(x=>!string.IsNullOrWhiteSpace(x.Writer));

            RuleFor(x => x.Genre)
                .MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Genre)); 
        }
    }
}
