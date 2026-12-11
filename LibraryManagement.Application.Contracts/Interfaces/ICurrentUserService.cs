using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace LibraryManagement.Application.Contracts.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
        bool IsAuthenticated { get; }
        ClaimsPrincipal? Principal { get; }
        bool IsInRole(string role);
        Guid GetRequiredUserId();


    }
}
