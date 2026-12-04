using LibraryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LibraryManagement.Application.Contracts.DTOs.Auth_DTOs
{
    public class AuthResponseDto
    {
        public string Token {  get; set; }
        public User User{  get; set; }
    }
}
