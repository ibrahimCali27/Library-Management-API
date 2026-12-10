using System;
using System.ComponentModel.DataAnnotations;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared.Enums;
namespace LibraryManagement.Application.Contracts.DTOs.User_DTOs
{
    public class UserBaseDto
    {
        public string Name { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;
        
        public string Password { get; set; } = string.Empty;
        public MembershipType MembershipType { get; set; }
    }
    public class UserCreateDto : UserBaseDto
    {
        public string Email { get; set; } = string.Empty;
    }
    public class UserUpdateDto : UserBaseDto
    {

    }
    public class UserDto
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public MembershipType MembershipType { get; set; }

    }
}