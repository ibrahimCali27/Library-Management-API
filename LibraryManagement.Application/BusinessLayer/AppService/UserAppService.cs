using FluentValidation;
using LibraryManagement.Application.Contracts;
using LibraryManagement.Application.Contracts.DTOs.Auth_DTOs;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using LibraryManagement.Application.Repository;
using LibraryManagement.Domain.DomainService;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;



namespace LibraryManagement.Application.BusinessLayer.AppService
{

    public class UserAppService(UserRepository userRepository,IJWTAppService jwtService,ILogger<UserAppService> logger, IHttpContextAccessor httpContextAccessor,
        IValidator<UserCreateDto> UserCreateValidator, IValidator<UserUpdateDto> UserUpdateValidator, IValidator<LoginDto> UserLoginValidator,
        UserDomainService userDomainService, ICurrentUserService currentUser,UserValidationRepository userValidationRepository,
        IAuthorizationService? authorizationService = null) : IUserAppService
    {
        private readonly IJWTAppService _jwtService = jwtService;
        private readonly ILogger<UserAppService> _logger = logger;
        private readonly UserRepository _userRepository = userRepository;
        private readonly IValidator<UserCreateDto> _UserCreateValidator = UserCreateValidator;
        private readonly IValidator<UserUpdateDto> _UseruUpdateValidator = UserUpdateValidator;
        private readonly IValidator<LoginDto> _loginValidator = UserLoginValidator;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly UserDomainService userDomainService = userDomainService;
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly IAuthorizationService? _authorizationService = authorizationService;
        private readonly UserValidationRepository UserValidationRepository = userValidationRepository;
        public async Task<ApiResult<AuthResponseDto>> CreateUserAsync(UserCreateDto dto)
        {
            var validationResult = await _UserCreateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var existingUser = await _userRepository.CheckUserExists(dto);

            var user = new User
            {
                UserType = dto.UserType,
                Name = dto.Name,
                Surname = dto.Surname,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                MembershipId = (int)dto.MembershipType,
                RegisterDate = DateOnly.FromDateTime(DateTime.Now)
            };

            await _userRepository.CreateUserAsync(user);

            var token = _jwtService.GenerateToken(user);

            return new ApiResult<AuthResponseDto>
            {
                Success = true,
                Code = "200",
                Message = "Kullanıcı başarıyla oluşturuldu.",
                Data = new AuthResponseDto
                {
                    Token = token,
                    User = user
                }
            };
        }

        public async Task<ApiResult<UserBaseDto>> UpdateUserAsync(UserUpdateDto dto)
        {
            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserMustLogin);
            }

            if (!int.TryParse(_currentUser.UserId, out int tokenUserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotFound);
            }

            bool isAdmin = _currentUser.IsInRole("Admin");
            int targetUserId = tokenUserId;

            
            var validationResult = await _UseruUpdateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            
            var user = await _userRepository.GetByIdAsync();
            UserDomainService.UserNullCheck(user);
            
            bool samePassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            var NotChanged = user.Name == dto.Name &&
                            user.Surname == dto.Surname &&
                            samePassword;
            if (NotChanged ) { throw new BusinessException(LibraryDomainErrorCodes.UserNotChanged); }
            if (!samePassword)
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }
            await _userRepository.UpdateAsync(user);
            return new ApiResult<UserBaseDto>
            {
                Success = true,
                Code = "200",
                Message = "Kullanıcı başarıyla güncellendi.",
                Data = new UserBaseDto
                {
                    Name = user.Name,
                    Surname = user.Surname
                }
            };
        }

        public async Task<ApiResult<MembershipUpdateDto>> UpdateMembershipAsync(MembershipUpdateDto dto)
        {
            var User = await _userRepository.GetByIdAsync();
            UserDomainService.UserNullCheck(User);

            await _userRepository.CheckMembershipApproval(dto, User);

            return new ApiResult<MembershipUpdateDto>
            {
                Success = true,
                Code = "200",
                Message = "Üyeliğiniz güncellenmiştir.",
                Data = new MembershipUpdateDto
                {
                    MembershipType = dto.MembershipType,
                    Price = dto.Price
                }
            };
        }
        public async Task<ApiResult<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.LoginUserGetAsync(dto);

            UserDomainService.UserNullCheck(user);

            bool validPassword = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

            userDomainService.UserNullInput(user);

            var token = _jwtService.GenerateToken(user);

            return new ApiResult<AuthResponseDto>
            {
                Success = true,
                Code = "200",
                Message = "Başarıyla giriş yapıldı.",
                Data = new AuthResponseDto
                {
                    Token = token,
                    User = user
                }
            };
        }

        /*public async Task<bool> DeleteUserAsync(DeleteUserDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.UserType == dto.Id); 
            if (user ==null){ _logger.LogWarning("Kullanıcı bulunamadı."); return false; }
            
            Console.WriteLine(dto.Id);
            Console.WriteLine((int)dto.Id);

            _context.Users.Remove(user);
            return await _context.SaveChangesAsync() > 0;
        }*/
    }
}
