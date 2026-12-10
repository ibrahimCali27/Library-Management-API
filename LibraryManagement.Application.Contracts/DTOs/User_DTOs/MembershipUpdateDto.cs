using LibraryManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.DTOs.User_DTOs
{
    public class MembershipUpdateDto
    {
        public MembershipType MembershipType { get; set; }
        public decimal Price { get; set; }
    }
}
