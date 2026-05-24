using LibrarySystem.Contract;
using LibrarySystem.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class LibraryBranch:IDisplayable
    {
        public string BranchId { get;private set; }
        public string BranchName { get;private set; }
        public string Address { get;private set; }
        public string Phone { get;private set; }
        public string OpeningHours { get;private set; }
        public Librarian Manager { get; private set; }

        private readonly List<Member> _members = new();
        private readonly List<BookCopy> _bookCopies = new(); 
        public IReadOnlyList<Member> Members => _members;
        public IReadOnlyList<BookCopy> BookCopies => _bookCopies;

        public IReadOnlyList<LibraryUser> Users
        {
            get
            {
                List<LibraryUser> users = new();
                users.Add(Manager);
                users.AddRange(Members);
                return users;   
            }
        }
        public LibraryBranch(string branchId, string branchName, string address, string phone, string openingHours, Librarian manager)
        {
            BranchId = branchId;
            BranchName = branchName;
            Address = address;
            Phone = phone;
            OpeningHours = openingHours;
            Manager = manager;
        }

        //private RegisterMember() : Member
        public Member RegisterMember(string name, string phone)
        {
            var newMember = new Member(name, phone);
            _members.Add(newMember);
            return newMember;
        }

        public Member RegisterMember(string name, DateOnly? dateOfBirth, string? email, string phone, DateOnly memerShipDate)
        {

            var newMember = new Member(name, dateOfBirth, email, phone, memerShipDate);
            _members.Add(newMember);
            return newMember;

        }

        //FindMember(id) : Member 
        public Member FindMember(string id)
        {
            foreach (var member in _members)
            {
           
                if (member.MemberShipId == id.NormalizeID())
                {
                    return member;
                }
            }
            throw new Exception($"Member with ID {id} not found.");

        }

        // FindCopy(id) : BookCopy
        public BookCopy FindCopy(string id)
        {
            foreach (var copy in _bookCopies)
            {

                if (copy.CopyId == id.NormalizeID())
                {
                    return copy;
                }
            }
            throw new Exception($"Copy with ID {id} not found.");

        }               
               
       // AddBookCopy(copy) : void
       public void AddBookCopy(BookCopy copy)
       {
           _bookCopies.Add(copy);
       }

        // GetAvailableCopies() : List
        public List<BookCopy> GetAvailableCopies()
        {
            List<BookCopy> availableCopies = new();
            foreach (var copy in _bookCopies)
            {
                if (copy.IsAvailable())
                {
                    availableCopies.Add(copy);
                }
               
            }
            return availableCopies;
        }

        //ToDisplayString() : string
        public string ToDisplay()
        {
            return $@"Branch ID: {BranchId}
                    Branch Name: {BranchName}
                    Address: {Address}
                    Phone: {Phone}
                    Opening Hours: {OpeningHours}
                    Manager: {Manager.Name}
                    Total Members: {Members.Count}
                    Total Books: {BookCopies.Count}
                    ";
        }








    }
}
