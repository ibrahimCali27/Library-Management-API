using AutoMapper;
using LibraryManagement.Application.Contracts;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using LibraryManagement.Application.Repository;
using LibraryManagement.Domain.DomainService;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
using LibraryManagement.EntityFrameworkCore.Library_DbContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Application.BusinessLayer.AppService
{
    public class BookAppService(LibraryDbContext context,ILogger<BookAppService> logger,BorrowDomainService borrowDomainService,
        BookRepository bookRepository,UserRepository userRepository,UserBookRepository userBookRepository,IMapper mapper,
        UserValidationRepository userValidationRepository, ICurrentUserService currentUser,
        IAuthorizationService? authorizationService = null) : IBookAppService
    {
        private readonly ILogger<BookAppService> _logger = logger;
        private readonly LibraryDbContext _context = context;
        private readonly BorrowDomainService _borrowDomainService=borrowDomainService;
        private readonly BookRepository _bookRepository = bookRepository;
        private readonly UserRepository userRepository = userRepository;
        private readonly UserBookRepository UserBookRepository = userBookRepository;
        private readonly IMapper Mapper = mapper;
        private readonly UserValidationRepository UserValidationRepository = userValidationRepository;
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly IAuthorizationService? _authorizationService = authorizationService;

        public async Task<ApiResult<UserBook>> BorrowBookAsync(int bookId)
        {
            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserMustLogin);
            }

            if (!int.TryParse(_currentUser.UserId, out int tokenUserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotFound);
            }
            var book = await _bookRepository.GetBookAsync(bookId);

            if (book == null)
            {
                throw new BusinessException(
                    LibraryDomainErrorCodes.BookNotFound);
            }

            var user = await userRepository.GetByIdAsync();

            if (user == null)
            {
                throw new BusinessException(
                    LibraryDomainErrorCodes.UserNotFound);
            }

            var activeBorrowCount =
                await UserBookRepository.GetBorrowCount(int.Parse(_currentUser.UserId));

            book.CheckRequiredFields();
            user.UserNullInfoCheck();

            var userBook =
                _borrowDomainService.BookBorrow(
                    user,
                    book,
                    activeBorrowCount);

            await UserBookRepository.AddBorrowRecord(userBook);

            return new ApiResult<UserBook>
            {
                Success = true,
                Code = "200",
                Message = "Kitap başarıyla ödünç alındı.",
                Data = userBook
            };
        }

        public async Task<ApiResult<UserBook>> ReturnBookAsync(BookReturnDto dto)
        {
            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserMustLogin);
            }

            if (!int.TryParse(_currentUser.UserId, out int tokenUserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotFound);
            }
            var borrowRecord = await _context.UserBook
                .FirstOrDefaultAsync(x =>
                    x.BookId == dto.BookId &&
                    x.UserId == int.Parse(_currentUser.UserId) &&
                    !x.IsReturned);
            
            if (borrowRecord == null)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BorrowRecordNotFound);
            }

            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == dto.BookId);

            if (book == null)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotFound);
            }
            book.Count++;
            borrowRecord.IsReturned = true;
            borrowRecord.ReturnedDate = DateOnly.FromDateTime(DateTime.Now);

            return new ApiResult<UserBook>
            {
                Success = true,
                Code = "200",
                Message = "Kitap başarıyla geri verildi.",
                Data = borrowRecord
            };
        }

        //Bu kısımda admin rolü gerekmektedir.
        public async Task<ApiResult<int>> BookCreateAsync(BookCreateDto dto)
        {
            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserMustLogin);
            }

            if (!int.TryParse(_currentUser.UserId, out int tokenUserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotFound);
            }

            bool isAdmin = _currentUser.IsInRole("Admin");       
            if (!isAdmin)
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotAdmin);
            }

            
            await _bookRepository.CheckExistingBookAsync(dto.BookISBN);
            var Book = _bookRepository.AddBookAsync(dto);
            return new ApiResult<int>
            {
                Success = true,
                Code = "200",
                Message = "Kitap başarıyla eklendi.",
                Data = 1
            };
        }


        public async Task<ApiResult<int>> DeleteBookAsync(int id)
        {
            await _bookRepository.CheckNonExistingBookAsync(id);
            int deletedRows = await _bookRepository.DeleteBookCountAsync(id);

            return new ApiResult<int>
            {
                Success = true,
                Code = "200",
                Message = "Kitap başarıyla silindi.",
                Data = deletedRows
            };
        }
        public async Task<ApiResult<Book>> UpdateBookAsync(BookUpdateDto dto)
        {
            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserMustLogin);
            }

            if (!int.TryParse(_currentUser.UserId, out int tokenUserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotFound);
            }

            bool isAdmin = _currentUser.IsInRole("Admin");
            int targetUserId = tokenUserId;

            if (dto is not null)
            {
                if (!isAdmin)
                {
                    throw new BusinessException(LibraryDomainErrorCodes.UserNotAdmin);
                }
                
            }
            await _bookRepository.CheckExistingBookAsync(dto.BookISBN);
            var UpdatedBook = await _bookRepository.UpdateBookAsync(dto);

            return new ApiResult<Book>
            {
                Success = true,
                Code = "200",
                Message = "Kitap başarıyla güncellendi.",
                Data = UpdatedBook
            };
        }

        public async Task<ApiResult<List<BookListFilterDto>>> ViewBookAsync(BookListFilterDto dto)
        {
            var books = await bookRepository.GetFilteredBooksAsync(dto);
            if (books.Count == 0)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotFound);
            }

            return new ApiResult<List<BookListFilterDto>>
            {
                Success = true,
                Code = "200",
                Message = "Kitaplar başarıyla bulundu.",
                Data = books
            };
        }

        public async Task<ApiResult<List<UserBook>>> ViewBorrowedBookAsync()
        {

            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserMustLogin);
            }

            if (!int.TryParse(_currentUser.UserId, out int tokenUserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotFound);
            }
            var UserId = int.Parse(_currentUser.UserId);
            var borrowedBooks =await UserBookRepository.BorrowBooksRecordAsync(UserId);

            return new ApiResult<List<UserBook>>
            {
                Success = true,
                Code = "200",
                Message = "Kitaplar başarıyla bulundu.",
                Data = borrowedBooks
            };
        }
    }
}