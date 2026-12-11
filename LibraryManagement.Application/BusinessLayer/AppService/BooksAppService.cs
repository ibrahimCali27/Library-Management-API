using AutoMapper;
using FluentValidation;
using LibraryManagement.Application.Contracts.ApiResults;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using LibraryManagement.Application.Contracts.Validators.BookValidations;
using LibraryManagement.Application.Contracts.Validators.UserValidations;
using LibraryManagement.Domain.DomainService;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
using LibraryManagement.EntityFrameworkCore.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Application.BusinessLayer.AppService
{
    public class BookAppService(ILogger<BookAppService> logger,BorrowDomainService borrowDomainService,
        BookRepository bookRepository,UserRepository userRepository,UserBookRepository userBookRepository,IMapper mapper,
        UserValidationRepository userValidationRepository, ICurrentUserService currentUser,
        IValidator<BookCreateDto> BookCreateValidator, IValidator<BookUpdateDto> BookUpdateValidator, 
        IValidator<BookListSearchDto> BookListFilterValidator,IAuthorizationService? authorizationService = null) 
        : IBookAppService
    {
        private readonly ILogger<BookAppService> _logger = logger;
        private readonly BorrowDomainService _borrowDomainService=borrowDomainService;
        private readonly BookRepository _bookRepository = bookRepository;
        private readonly UserRepository userRepository = userRepository;
        private readonly UserBookRepository UserBookRepository = userBookRepository;
        private readonly IMapper Mapper = mapper;
        private readonly UserValidationRepository UserValidationRepository = userValidationRepository;
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly IAuthorizationService? _authorizationService = authorizationService;
        private readonly IValidator<BookCreateDto> BookCreateValidator = BookCreateValidator;
        private readonly IValidator<BookUpdateDto> BookUpdateValidator = BookUpdateValidator;
        private readonly IValidator<BookListSearchDto> BookListFilterValidator = BookListFilterValidator;

        public async Task<ApiResults<BookBorrowDto>> BorrowAsync(Guid bookId)
        {
            
            var book = await _bookRepository.GetBookAsync(bookId);

            if (book == null || book.IsDeleted)
            {
                throw new BusinessException(
                    LibraryDomainErrorCodes.BookNotFound);
            }
            var UserId = _currentUser.GetRequiredUserId();
            var user = await userRepository.GetByIdWithMembershipAsync(UserId);

            if (user == null)
            {
                throw new BusinessException(
                    LibraryDomainErrorCodes.UserNotFound);
            }

            var activeBorrowCount = await _bookRepository.GetActiveBorrowByUserAsync(UserId);

            book.CheckRequiredFields();
            user.UserNullInfoCheck();
            user.CheckBorrowLimit(activeBorrowCount);
            var userBook =
                _borrowDomainService.BookBorrow(
                    user,
                    book
                    );

            await UserBookRepository.AddBorrowRecord(userBook);
            var UserBook = mapper.Map<BookBorrowDto>(userBook);
            return new ApiResults<BookBorrowDto> 
            {
                Success = true,
                Message = "Kitap başarıyla ödünç alındı.",
                Data = UserBook
            };
        }

        public async Task<ApiResults<BookBorrowDto>> ReturnAsync(Guid UserBookId)
        {
            var UserId =Guid.Parse(_currentUser.UserId);
            var User = await userRepository.GetByIdWithMembershipAsync(UserId);
            var borrowRecord = await _bookRepository.GetActiveBorrowAsync(UserBookId);
            if(User.Id != borrowRecord.UserId) { throw new BusinessException(LibraryDomainErrorCodes.UserNotFound); }

            var book = await _bookRepository.GetBookByBorrowAsync(UserBookId);

            if (book == null || book.IsDeleted)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotFound);
            }
            book.Count++;
            _borrowDomainService.Return(User,borrowRecord);
            await _bookRepository.SaveBookDataAsync();
            var BorrowRecord = mapper.Map<BookBorrowDto>(borrowRecord);
            return new ApiResults<BookBorrowDto>
            {
                Success = true,
                Message = "Kitap başarıyla geri verildi.",
                Data = BorrowRecord
            };
        }

        //Bu kısımda admin rolü gerekmektedir.
        public async Task<ApiResults<Guid>> CreateAsync(BookCreateDto dto)
        {
            var validationResult = await BookCreateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            await _bookRepository.CheckExistingBookAsync(dto.BookISBN);
            var book =  new Book
            {
                Name = dto.Name,
                Writer = dto.Writer,
                Genre = dto.Genre,
                Count = dto.Count,
                BookISBN = dto.BookISBN
            };
            await _bookRepository.AddBookAsync(book);
            return new ApiResults<Guid>
            {
                Success = true,
                Code = "200",
                Message = "Kitap başarıyla eklendi.",
                Data = book.Id
            };
        }


        public async Task<ApiResult> DeleteAsync(Guid id)
        {
            await _bookRepository.CheckNonExistingBookAsync(id);
            Guid deletedRows = await _bookRepository.DeleteBookCountAsync(id);
            return new ApiResult
            {
                Success = true,
                Message = "Kitap başarıyla silindi."
            };
        }
        public async Task<ApiResults<BookDto>> UpdateAsync(Guid BookId,BookUpdateDto dto)
        {
            var validationResult = await BookUpdateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            await _bookRepository.CheckUpdatedBook(dto.BookISBN,BookId);
            var ExistingBook = await _bookRepository.UpdateBookAsync(BookId,dto.BookISBN);
            bool noChanges =
            ExistingBook.Name == dto.Name &&
            ExistingBook.Writer == dto.Writer &&
            ExistingBook.Genre == dto.Genre &&
            ExistingBook.Count == dto.Count &&
            ExistingBook.BookISBN == dto.BookISBN;

            if (noChanges)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotChanged);
            }
            if (dto.Count < 0) { throw new BusinessException(LibraryDomainErrorCodes.BookCountNegative); }
            
            mapper.Map(dto, ExistingBook);
            await _bookRepository.SaveBookDataAsync();
            var bookDto = mapper.Map<BookDto>(ExistingBook);

            return new ApiResults<BookDto>
            {
                Success = true,
                Message = "Kitap başarıyla güncellendi.",
                Data = bookDto
            };
        }

        public async Task<ApiResultList<BookDto>> GetListAsync(BookListSearchDto dto)
        {
            var validationResult = await BookListFilterValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var books = await bookRepository.GetFilteredBooksAsync(dto.Genre,dto.Writer,dto.Name);
            var bookDtos = mapper.Map<List<BookDto>>(books);
            return new ApiResultList<BookDto>
            {
                Success = true,
                Message = "Kitaplar başarıyla bulundu.",
                Data = bookDtos
            };
        }

        public async Task<ApiResults<BookDto>> GetAsync(Guid id)
        {
            var book = _bookRepository.GetBookAsync(id);
            var Book = Mapper.Map<BookDto>(book);
            return new ApiResults<BookDto>
            {
                Success = true,
                Message = "Kitaplar başarıyla bulundu.",
                Data = Book
            };
        }
        public async Task<ApiResultList<BookBorrowDto>> GetMyBorrowsAsync()
        {
            var userId = Guid.Parse(_currentUser.UserId);

            var borrowedBooks = await UserBookRepository.BorrowBooksRecordAsync(userId);
            if (borrowedBooks.Count == 0)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotFound);
            }

            var bookDtos = mapper.Map<List<BookBorrowDto>>(borrowedBooks);

            return new ApiResultList<BookBorrowDto>
            {
                Success = true,
                Message = "Kitaplar başarıyla bulundu.",
                Data = bookDtos
            };
        }


    }
}