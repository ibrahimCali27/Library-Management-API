using AutoMapper;
using LibraryManagement.Domain.Entities;
// İlgili DTO namespace'lerini kendi projene göre düzenle:
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User eşlemeleri
        CreateMap<User, UserDto>().ReverseMap();
        CreateMap<User, UserBaseDto>();
        CreateMap<User, LoginDto>();
        CreateMap<User, MembershipUpdateDto>();

        // Fine eşlemeleri
        CreateMap<Fine, FineDto>().ReverseMap();
        CreateMap<Fine, PayFineDto>();


        // Book eşlemeleri
        CreateMap<Book, BookDto>().ReverseMap();
        CreateMap<Book, BookBaseDto>();
        CreateMap<BookCreateDto, Book>();
        CreateMap<BookUpdateDto, Book>();
        CreateMap<BookBorrowDto, UserBook>();
        CreateMap<UserBook, BookBorrowDto>();
        CreateMap<BookDto, UserBook>();
    }
}