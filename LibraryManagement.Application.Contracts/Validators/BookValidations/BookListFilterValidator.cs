using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;

namespace LibraryManagement.Application.Contracts.Validators.BookValidations
{
    public class BookListFilterValidator : AbstractValidator<BookListFilterDto>
    {
        public BookListFilterValidator()
        {
            RuleFor(x => x.Name)
                .MaximumLength(100);

            RuleFor(x => x.Writer)
                .MaximumLength(100);

            RuleFor(x => x.Genre)
                .MaximumLength(100);

            RuleFor(x => x.Count)
                .GreaterThanOrEqualTo(0);
        }
    }
}
