using AutoMapper;
using LibraryManagement.Application.Contracts.ApiResults;
using LibraryManagement.Application.Contracts.DTOs.Fine_DTOs;
using LibraryManagement.Application.Contracts.Interfaces;
using LibraryManagement.Domain.DomainService;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
using LibraryManagement.EntityFrameworkCore.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Application.BusinessLayer.AppService
{
    public class FineAppService(
        ILogger<FineAppService> logger,
        FineRepository fineRepository,
        FineDomainService fineDomainService,
        UserBookRepository userBookRepository,
        UserValidationRepository userValidationRepository,
        IMapper mapper,
        ICurrentUserService currentUser,
        IAuthorizationService? authorizationService = null) : IFineAppService
    {
        private readonly ILogger<FineAppService> _logger = logger;
        private readonly FineRepository FineRepository = fineRepository;
        private readonly FineDomainService FineDomainService = fineDomainService;
        private readonly IMapper Mapper = mapper;
        private readonly UserBookRepository UserBookRepository = userBookRepository;
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly IAuthorizationService? _authorizationService = authorizationService;
        private readonly UserValidationRepository UserValidationRepository = userValidationRepository;

        // 1. ADMIN İŞLEMİ: Ceza oluşturma
        public async Task<ApiResults<List<FineDto>>> CreateAsync()
        {
            bool isAdmin = _currentUser.IsInRole("Admin");
            if (!isAdmin)
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotAdmin);
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            var overdueBorrowings = await UserBookRepository
                .GetOverdueUnreturnedBooksAsync(today);

            var existingFineBookIds = (await FineRepository.GetAllUserBookIdsAsync())
                .ToHashSet();

            var createdFines = new List<Fine>();

            foreach (var borrowing in overdueBorrowings)
            {
                if (existingFineBookIds.Contains(borrowing.Id))
                {
                    continue;
                }

                int overdueDays = today.DayNumber - borrowing.ReturnDate.DayNumber;
                if (overdueDays <= 0)
                {
                    continue;
                }

                var fine = FineRepository.CreateFine(borrowing.Id);
                createdFines.Add(await fine);
            }

            if (createdFines.Count > 0)
            {
                await FineRepository.SaveFineDataAsync();
            }

            var resultDtos = Mapper.Map<List<FineDto>>(createdFines);

            return new ApiResults<List<FineDto>>
            {
                Success = true,
                Message = createdFines.Count > 0
                    ? "Cezalar başarıyla oluşturuldu."
                    : "Oluşturulacak yeni ceza bulunamadı.",
                Data = resultDtos
            };
        }

        public async Task<ApiResults<Fine>> PayAsync(int userBookId, PayFineDto dto)
        {
            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserMustLogin);
            }


            if (!int.TryParse(_currentUser.UserId, out int tokenUserId))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNotFound);
            }

            var fineToPay = await FineRepository.GetFineToPay(tokenUserId, userBookId);
            decimal payment = dto.Payment;
            
            FineDomainService.CheckFinePayment(fineToPay, payment);

            await FineRepository.SaveFineDataAsync();
            return new ApiResults<Fine>
            {
                Success = true,
                Message = "Ceza başarıyla ödendi.",
                Data = fineToPay
            };
        }

        public async Task<ApiResults<bool>> UpdateAsync()
        {

            var today = DateOnly.FromDateTime(DateTime.Now);

            var overdueBorrowings = await UserBookRepository
                .GetOverdueUnreturnedBooksWithFinesAsync(today);

            foreach (var borrowing in overdueBorrowings)
            {
                if (borrowing.Fine is null || borrowing.Fine.IsPaid)
                {
                    continue;
                }

                borrowing.Fine.Price = FineDomainService.CalculateOverduePrice(DateOnly.FromDateTime(DateTime.Now), borrowing.Fine.FineDate,LibraryConsts.FineAmountPerDay); 
            }

            var finesToMarkReturned = await FineRepository
                .GetFinesWhereBookIsReturnedAsync();

            foreach (var fine in finesToMarkReturned)
            {
                fine.IsReturned = true;
            }

            await FineRepository.SaveFineDataAsync();

            return new ApiResults<bool>
            {
                Success = true,
                Message = "Cezalar gecikme süresine göre güncellendi.",
                Data = true
            };
        }

        // 4. KULLANICI / ADMIN İŞLEMİ: Normal kullanıcı yalnızca kendi ID'sini görür
        public async Task<ApiResults<List<FineDto>>> ViewAsync(ViewFineDto? dto)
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

            if (dto is not null && dto.Id > 0)
            {
                if (!isAdmin && dto.Id != tokenUserId)
                {
                    throw new BusinessException(LibraryDomainErrorCodes.UserNotAdmin);
                }

                targetUserId = dto.Id;
            }

            var fines = await FineRepository.GetByUserIdAsync(targetUserId);
            var fineDtos = Mapper.Map<List<FineDto>>(fines);

            return new ApiResults<List<FineDto>>
            {
                Success = true,
                Message = "Kullanıcıya ait cezalar aşağıdadır.",
                Data = fineDtos
            };
        }
    }
}