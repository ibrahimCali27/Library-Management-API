using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared;
namespace LibraryManagement.Domain.DomainService
{
    public class UserDomainService
    {
        public static void UserNullCheck(User user)
        {
            if (user == null) { throw new BusinessException(LibraryDomainErrorCodes.UserNullInputs); }
        }
        public void UserNullInput(User user)
        {
            {
                if (user.Email == null || user.PasswordHash == null) { throw new BusinessException(LibraryDomainErrorCodes.IncorrectInputs); }
            }
        }
        public void UserIncorrectInput(User UserEntry, User UserDTO)
        {
            if (UserEntry.Email != UserDTO.Email || UserEntry.PasswordHash != UserDTO.PasswordHash)
            {
                throw new BusinessException(LibraryDomainErrorCodes.IncorrectInputs);
            }
        }
        public void UpdateMembershipCheck(User UserUpdate,Membership Membership,int Price)
        {
            if (UserUpdate.Membership.BorrowLimit < UserUpdate.UserBooks.Count(x => x.UserId == UserUpdate.Id))
            {
                throw new BusinessException(LibraryDomainErrorCodes.BorrowLimitExceeded);
            }
            if(Membership.Price > Price)
            {
                throw new BusinessException (LibraryDomainErrorCodes.NotEnoughMoney);
            }
        }
    }
}