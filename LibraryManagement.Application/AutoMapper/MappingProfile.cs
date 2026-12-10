using LibraryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using LibraryManagement.Application.Contracts.DTOs.Book_DTOs;
using LibraryManagement.Application.Contracts.DTOs.Auth_DTOs;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
namespace LibraryManagement.Application.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, LoginDto>();
            CreateMap<User, MembershipUpdateDto>();
            CreateMap<User,UserBaseDto>();
            CreateMap<UserDto, User>();

            CreateMap<Fine, FineDto>();
            CreateMap<Fine, PayFineDto>();
            CreateMap<Fine, ViewFineDto>();

            CreateMap<Book, BookDto>().ReverseMap(); 
            CreateMap<BookCreateDto, Book>();
            CreateMap<BookUpdateDto, Book>();
            CreateMap<List<BookDto>, List<Book>>();
            
            CreateMap<Book, BookBaseDto>();
            CreateMap<BookDto, Book>();
            CreateMap<Book, BookDto>();
            CreateMap<List<BookDto>, List<UserBook>>();

        }
    }
}
