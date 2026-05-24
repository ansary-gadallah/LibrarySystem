using LibrarySystem.Contract;
using LibrarySystem.Models.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class BookCopy : IDisplayable, IBorrowable
    {
     

        public string CopyId { get; private set; }
        public string Condition { get; private set; }
        public Book Book { get; private set; }
        public CopyStatus Status { get; private set; }
       
        public BorrowTransaction? ActiveTransaction { get; private set; }

        public BookCopy(string copyId, Book book, string condition="Good")
        {
            CopyId = copyId;
            Condition = condition;
            Book = book;
            Status = CopyStatus.Available;
        }


        public void Borrow(Member member, int loanDays=14)
        {
            if (!IsAvailable())
                throw new InvalidOperationException($"Book copy {CopyId} is not available for borrowing.");
            Status= CopyStatus.Borrowed;
            ActiveTransaction = new BorrowTransaction(member, this, loanDays);
            member.AddTransaction(ActiveTransaction);


        }

        public decimal Return()
        {
           if(ActiveTransaction==null)
                throw new InvalidOperationException($"Book copy {CopyId} is not currently borrowed.");

           if(Status!= CopyStatus.Borrowed)
                throw new InvalidOperationException($"Book copy {CopyId} is not currently borrowed.");

            decimal fine = ActiveTransaction.CalculateFine();
            ActiveTransaction.MarkReturned(DateOnly.FromDateTime(DateTime.Today));
            Status = CopyStatus.Available;
            ActiveTransaction=null;
            return fine;
        }

        public bool IsAvailable()
        {
            if (Status == CopyStatus.Available)
                return true;
            return false;
        }
        public string ToDisplay()
        {
            return $@"Copy ID: {CopyId}, Title: {Book.Title}, Condition: {Condition}, Status: {Status} "; 
        }
    }
}
