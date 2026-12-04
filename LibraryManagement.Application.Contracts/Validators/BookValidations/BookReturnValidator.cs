using FluentValidation;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.Validators.BookValidations
{
    public class BookReturnValidator : AbstractValidator<BookReturnDto>
    {
        public BookReturnValidator()
        {
            RuleFor(x=>x.UserBookId).NotEmpty();

            RuleFor(x=>x.BookId).NotEmpty();
        }
         
    }
}
