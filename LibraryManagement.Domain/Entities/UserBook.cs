namespace LibraryManagement.Domain.Entities
{
    public class UserBook
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Guid BookId { get; set; }

        public User User { get; set; }
        public Book Book { get; set; }

        public DateOnly BorrowDate { get; set; }
        public DateOnly ReturnDate { get; set; }
        public bool IsReturned { get; set; } = false;
        public Fine Fine { get; set; }
        public DateOnly ReturnedDate { get; set; }
        public bool IsDeleted { get; set; }
        public void MarkAsReturned()
        {
            IsReturned = true;
            ReturnedDate = DateOnly.FromDateTime(DateTime.Now);
        }

    }
}
