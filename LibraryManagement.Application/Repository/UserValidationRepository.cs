using LibraryManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Application.Repository
{
    public class UserValidationRepository(ICurrentUserService currentUser,
        IAuthorizationService? authorizationService = null)
    {
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly IAuthorizationService? _authorizationService = authorizationService;
        public (string Code, string Message)? ValidateAdminAccess()
        {
            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
                return ("401", "Giriş yapmanız gerekiyor.");

            if (!_currentUser.IsInRole("Admin"))
                return ("403", "Bu işlem yalnızca Admin yetkisine açıktır.");

            return null;
        }
    }
}
