using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Contracts.ApiResults
{
    public class ApiResultList<T>
    {
        public bool Success { get; set; }
        public string Code { get; set; }
        public string Message { get; set; }
        public List<T> Data { get; set; }
    }
}
