using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Domain.Shared
{
    public static class LibraryDomainErrorCodes
    {
        private const string Prefix = "Library.Error";
        //Kullanıcı Hesabı Hataları(10xxx)
        public const string UserAlreadyExists = $"{Prefix}:10001";
        public const string UserNotFound = $"{Prefix}:10003";//
        public const string UserNotChanged = $"{Prefix}:10004";//
        public const string BorrowLimitExceeded = $"{Prefix}:10006";//
        public const string IncorrectInputs = $"{Prefix}:10007";//
        public const string UserNullInputs = $"{Prefix}:10008";//
        public const string MembershipNotFound = $"{Prefix}:10009";
        public const string UserNotAdmin = $"{Prefix}:10010";
        public const string UserMustLogin = $"{Prefix}:10011";
        public const string NotEnoughForMembership = $"{Prefix}:10012";
        //Kitap Hataları(20xxx)
        public const string BookNotFound = $"{Prefix}:20000";
        public const string BookAlreadyExists = $"{Prefix}:20001";
        public const string BookNotChanged = $"{Prefix}:20002";
        public const string BookCountNegative = $"{Prefix}:20003";
        public const string BookNullInputs = $"{Prefix}:20004";
        public const string ISBNAlreadyExists = $"{Prefix}:20005";
        //Ödünç Hataları(30xxx)

        public const string BookOutOfStock = $"{Prefix}:30000";
        public const string BorrowRecordNotFound = $"{Prefix}:30001";
        public const string BorrowLimitReached = $"{Prefix}:30002";
        public const string BookAlreadyReturned = $"{Prefix}30003";
        //Ceza Hataları(40xxx)
        public const string FineNotExist = $"{Prefix}:40000";
        public const string NotEnoughMoney = $"{Prefix}:40001";
        public const string BookNotReturned = $"{Prefix}:40002";
        public const string FineNotCreated = $"{Prefix}:40003";
        public const string FineAlreadyPaid = $"{Prefix}:40004";
        public const string FineMustPaid = $"{Prefix}:40005";

    }
}
