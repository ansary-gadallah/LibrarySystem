using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Member : LibraryUser
    {


        public string MemberShipId { get; private set; }
        public DateOnly? DateOfBirth { get; private set; }
        public string? Email { get; private set; }
        public DateOnly MemerShipDate { get; private set; }
        private readonly List<BorrowTransaction> _transaction = new List<BorrowTransaction>();

        public IReadOnlyList<BorrowTransaction> Transaction => _transaction;
        private static int _Counter = 1;
        public Member(string name, DateOnly? dateOfBirth, string? email, string phone, DateOnly memerShipDate) : base(name, phone)
        {
            MemberShipId = $"MEM-{_Counter++:D3}";
            DateOfBirth = dateOfBirth;
            Email = email;
            MemerShipDate = memerShipDate;
        }


        public Member(string name, string phone) : this(name, null, null, phone, DateOnly.FromDateTime(DateTime.Today))
        {

        }



        public void AddTransaction(BorrowTransaction transaction)
        {
            _transaction.Add(transaction);
        }

        public string GetHistoryDisplay()
        {
            if (Transaction.Count == 0)
                return "No Transaction Found";
            StringBuilder result = new();

            for (int i = 0; i < Transaction.Count; i++)
            {
                result.Append(Transaction[i].ToDisplay());
            }
            return result.ToString();


        }

        public override string ToDisplay()
        {

            return $@"ID: {MemberShipId}
                Name: {Name}
                Phone: {Phone}
                Email: {Email ?? "N/A"}
                Joined: {MemerShipDate}
                Borrows: {Transaction.Count}";

        }
    }
}
