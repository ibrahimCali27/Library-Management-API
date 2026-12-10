using AutoMapper;
using FluentValidation;
using LibraryManagement.Application.Contracts.ApiResults;
using LibraryManagement.Application.Contracts.DTOs.Auth_DTOs;
using LibraryManagement.Application.Contracts.DTOs.User_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using LibraryManagement.Domain.DomainService;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
using LibraryManagement.EntityFrameworkCore.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;



namespace LibraryManagement.Application.BusinessLayer.AppService
{

    public class UserAppService(UserRepository userRepository,IJWTAppService jwtService,ILogger<UserAppService> logger, IHttpContextAccessor httpContextAccessor,
        IValidator<UserCreateDto> UserCreateValidator, IValidator<UserUpdateDto> UserUpdateValidator, IValidator<LoginDto> UserLoginValidator,IValidator<MembershipUpdateDto> MembershipUpdateValidator,
        UserDomainService userDomainService, CurrentUserService currentUser,UserValidationRepository userValidationRepository, IMapper mapper,
        IAuthorizationService? authorizationService = null) : IUserAppService
    {
        private readonly IJWTAppService _jwtService = jwtService;
        private readonly ILogger<UserAppService> _logger = logger;
        private readonly UserRepository _userRepository = userRepository;
        private readonly IValidator<UserCreateDto> _UserCreateValidator = UserCreateValidator;
        private readonly IValidator<MembershipUpdateDto> MembershipUpdateValidator = MembershipUpdateValidator;
        private readonly IValidator<UserUpdateDto> _UserUpdateValidator = UserUpdateValidator;
        private readonly IValidator<LoginDto> _loginValidator = UserLoginValidator;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly UserDomainService _UserDomainService = userDomainService;
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly IAuthorizationService? _authorizationService = authorizationService;
        private readonly UserValidationRepository UserValidationRepository = userValidationRepository;
        private readonly IMapper Mapper = mapper;
        public async Task<ApiResults<AuthResponseDto>> CreateAsync(UserCreateDto dto)
        {
            var validationResult = await _UserCreateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var existingUser = await _userRepository.CheckUserExists(dto.Email);
            if (existingUser != null)
            {
                throw new BusinessException(
                    LibraryDomainErrorCodes.UserAlreadyExists);
            }
            var user = new User
            {
                Name = dto.Name,
                Surname = dto.Surname,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                MembershipId = (int)dto.MembershipType,
                RegisterDate = DateOnly.FromDateTime(DateTime.Now)
            };

            await _userRepository.CreateUserAsync(user);
            var userDto = mapper.Map<UserDto>(user);
            var token = _jwtService.GenerateToken(user);

            return new ApiResults<AuthResponseDto>
            {
                Success = true,
                Message = "Kullanıcı başarıyla oluşturuldu.",
                Data = new AuthResponseDto
                {
                    Token = token,
                    UserDto = userDto
                }
            };
        }

        public async Task<ApiResults<UserBaseDto>> UpdateAsync(UserUpdateDto dto)
        {
            var validationResult = await _UserUpdateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            int userID = _currentUser.GetRequiredUserId();
            var user = await _userRepository.GetByIdAsync(userID);
            _UserDomainService.UserNullCheck(user);
            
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
            var UserDto = mapper.Map<UserBaseDto>(user);
            return new ApiResults<UserBaseDto>
            {
                Success = true,
                Message = "Kullanıcı başarıyla güncellendi.",
                Data = UserDto
            };
        }

        public async Task<ApiResults<MembershipUpdateDto>> UpdateMembershipAsync(MembershipUpdateDto dto)
        {
            var validationResult = await MembershipUpdateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            int UserId = _currentUser.GetRequiredUserId();
            var User = await _userRepository.GetByIdWithMembershipAsync(UserId);
            _UserDomainService.UserNullCheck(User);

            await _userRepository.CheckMembershipApproval(dto.MembershipType,dto.Price, User);
            return new ApiResults<MembershipUpdateDto>
            {
                Success = true,
                Message = "Üyeliğiniz güncellenmiştir.",
                Data = dto
            };
        }
        public async Task<ApiResults<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var validationResult = await _loginValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _userRepository.LoginUserGetAsync(dto.Email);

            _UserDomainService.UserNullCheck(user);

            bool validPassword = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);
            if (!validPassword) throw new BusinessException(LibraryDomainErrorCodes.IncorrectInputs);
            userDomainService.UserNullInput(user);

            var token = _jwtService.GenerateToken(user);
            var userDto = mapper.Map<UserDto>(user);
            return new ApiResults<AuthResponseDto>
            {
                Success = true,
                Message = "Başarıyla giriş yapıldı.",
                Data = new AuthResponseDto
                {
                    Token = token,
                    UserDto = userDto
                }
            };
        }
        public async Task<ApiResult> DeleteUserAsync(int id)
        {
            await _userRepository.CheckDeleteConditionsAsync(id);
            await _userRepository.DeleteByIdAsync(id);
            return new ApiResult
            {
                Success = true,
                Message = "Kullanıcı başarıyla silindi."
            };

        }
    }
}
