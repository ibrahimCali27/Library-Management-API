namespace LibraryManagement.Domain.Shared
{
    public static class LibraryConsts
    {
        public const int NameMaxLength = 255;
        public const int NameMinLength = 3;
        public const int EmailMaxLength = 255;
        public const int PasswordMinLength = 8;
        public const int ISBNLength = 13;
        public const int BookBorrowTime = 7;
        public static decimal FineAmountPerDay = 5;
    }
}
