using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
namespace LibraryManagement.Domain.DomainService
{
    public class FineDomainService
    {
        public void UpdateFine(Fine Fine)
        {
            if (!Fine.IsReturned)
            {
                var days =
    DateOnly.FromDateTime(DateTime.Now).DayNumber -
    Fine.UserBook.ReturnDate.DayNumber;
                Fine.Price = LibraryConsts.FineAmountPerDay * days;
            }

        }
        public void PayFine(Fine Fine,decimal Price) {
            if (Fine.Price < Price)
            {
                throw new BusinessException(LibraryDomainErrorCodes.NotEnoughMoney);
            }
            Fine.IsPaid = true;
        }
        public void CheckFinePayment(Fine? FineToPay, decimal PaymentAmount)
        {
            if (FineToPay is null)
            {
                throw new BusinessException(LibraryDomainErrorCodes.FineNotExist);
            }

            if (FineToPay.IsPaid)
            {
                throw new BusinessException(LibraryDomainErrorCodes.FineAlreadyPaid);
            }

            if (PaymentAmount < FineToPay.Price)
            {
                throw new BusinessException(LibraryDomainErrorCodes.NotEnoughMoney);
            }

            if (FineToPay.UserBook is null || !FineToPay.UserBook.IsReturned)
            {
                throw new BusinessException(LibraryDomainErrorCodes.BookNotReturned);
            }
            FineToPay.IsPaid = true;

            
        }
        public decimal CalculateOverduePrice(DateOnly returnDate, DateOnly currentDate, decimal dailyFineAmount)
        {
            int overdueDays = currentDate.DayNumber - returnDate.DayNumber;
            if (overdueDays <= 0)
            {
                throw new BusinessException(LibraryDomainErrorCodes.FineNotCreated);
            }

            return overdueDays * dailyFineAmount;
        }

    }
}
