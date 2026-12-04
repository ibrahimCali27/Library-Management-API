using LibraryManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace LibraryManagement.Application.BusinessLayer.AppService;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public string? UserId =>
        Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
        Principal?.FindFirst("sub")?.Value;

    public bool IsInRole(string role) =>
        !string.IsNullOrWhiteSpace(role) && (Principal?.IsInRole(role) ?? false);
}