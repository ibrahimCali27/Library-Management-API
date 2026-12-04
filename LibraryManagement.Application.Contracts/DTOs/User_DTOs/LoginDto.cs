using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.DTOs.User_DTOs
{
    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
