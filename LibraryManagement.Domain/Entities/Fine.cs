using LibraryManagement.Domain.Shared;

namespace LibraryManagement.Domain.Entities
{
    public class Fine
    {
        public Guid Id { get; set; }
        public Guid UserBookId { get; set; }
        public UserBook UserBook { get; set; }
        public decimal Price { get; set; }
        public DateOnly FineDate { get; set; }
        public bool IsReturned { get; set; }
        public bool IsPaid { get; set; }
        public bool IsDeleted { get; set; }

        public void BookIsReturned()
        {
            if (IsReturned==false) { throw new BusinessException(LibraryDomainErrorCodes.BookNotReturned); }
        }

    } 
}
