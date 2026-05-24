using LibrarySystem.Contract;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LibrarySystem.Models
{
    public class BorrowTransaction : IDisplayable
    {

        private static int _counter = 1000;
        const decimal FinePerDay = 10m;
        private const string _DateFormat = "yyyy-MM-dd";

        public int TransactionId { get; private set; }
        public DateOnly BorrowDate { get; private set; }
        public DateOnly DueDate { get; private set; }
        public DateOnly? ReturnDate { get; private set; }
        public Member Member { get; private set; }
        public BookCopy BookCopy { get; private set; }



        public BorrowTransaction(Member member, BookCopy bookCopy, int loanDays)
        {
            TransactionId = ++_counter;
            BorrowDate = DateOnly.FromDateTime(DateTime.Today);
            DueDate = BorrowDate.AddDays(loanDays);
            ReturnDate = null;
            Member = member;
            BookCopy = bookCopy;

        }

        public bool IsReturned()
        {
            return ReturnDate.HasValue;
        }

        public decimal CalculateFine()
        {

            DateOnly effdate = ReturnDate ?? DateOnly.FromDateTime(DateTime.Today);
            int overdueDays = effdate.DayNumber - DueDate.DayNumber;
            return overdueDays > 0 ? overdueDays * FinePerDay : 0m;
        }

        public decimal CalculateFine(DateOnly returnDate)
        {
            int overdueDays = returnDate.DayNumber - DueDate.DayNumber;
            return overdueDays > 0 ? overdueDays * FinePerDay : 0m;
        }
        public void MarkReturned(DateOnly returnDate)
        {
            ReturnDate = returnDate;

        }




        public string ToDisplay()
        {
            string status = IsReturned() ? "Returned" : "Not Returned";
            decimal fine = CalculateFine();
            string fineline = fine > 0 ? $"Fine: {fine:F2} EGP" : "No Fine";
            string returnInfo = ReturnDate.HasValue ? $"Returned on: {ReturnDate.Value.ToString(_DateFormat)}" : "Not Returned Yet";


            return $@"Transaction ID: {TransactionId}
                       Book  : {BookCopy.Book.Title} 
                       Copy ID: {BookCopy.CopyId}
                       Borrow Date: {BorrowDate.ToString(_DateFormat)}
                       Due Date: {DueDate.ToString(_DateFormat)}
                       Returned: {returnInfo}
                       Status: {status}
                       Fine  :   {fineline}";








        }
    }
}






    

