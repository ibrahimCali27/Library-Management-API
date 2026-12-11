using LibraryManagement.Domain.Shared;
using LibraryManagement.Domain.Shared.Enums;

namespace LibraryManagement.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public UserType UserType { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateOnly RegisterDate { get; set; }

        public Guid MembershipId { get; set; }
        public Membership Membership { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<UserBook> UserBooks { get; set; }


        public void UserNullInfoCheck()
        {
            if (string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(Name) ||
                string.IsNullOrEmpty(Surname) ||
                string.IsNullOrEmpty(PasswordHash))
            {
                throw new BusinessException(LibraryDomainErrorCodes.UserNullInputs);
            }
        }
        public void CheckBorrowLimit(int activeBorrowCount)
        {
            if (Membership is null)
                throw new BusinessException(LibraryDomainErrorCodes.MembershipNotFound);

            if (!Membership.IsUnlimited && activeBorrowCount >= Membership.BorrowLimit)
                throw new BusinessException(LibraryDomainErrorCodes.BorrowLimitExceeded);
        }
    }
}
    

