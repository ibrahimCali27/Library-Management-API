using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.DTOs.Fine_DTOs
{
    public class FineDto
    {
        public int UserBookId { get; set; }
        public decimal Price { get; set; }
        public bool IsReturned { get; set; }
        public bool IsPaid { get; set; }
    }
}
