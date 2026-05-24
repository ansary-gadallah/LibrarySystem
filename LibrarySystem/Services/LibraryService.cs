using ConsoleTheme;
using LibrarySystem.Extensions;
using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    internal class LibraryService
    {
        private readonly LibraryBranch _libraryBranch;
        private readonly DisplayService _displayService;
        public LibraryService(LibraryBranch libraryBranch, DisplayService displayService)
        {
            _libraryBranch = libraryBranch;
            _displayService = displayService;
        }


        public void HandleBorrow()
        {
            string memberId = ThemeHelper.Prompt($"Enter member ID:").NormalizeID();
            Member member = _libraryBranch.FindMember(memberId);
            _displayService.ShowAvailableCopies(_libraryBranch);


            string copyId = ThemeHelper.Prompt($"Enter copy ID:").NormalizeID();
            BookCopy copy = _libraryBranch.FindCopy(copyId);
            copy.Borrow(member);
            _displayService.ShowBorrowSuccess(copy, member);


        }


        public void HandleReturn()
        {
            string copyId = ThemeHelper.Prompt($"Enter copy ID:").NormalizeID();
            BookCopy copy = _libraryBranch.FindCopy(copyId);
            decimal fine = copy.Return();
            _displayService.ShowReturnSuccess(copy, fine);

        }
        public void HandleHistory()
        {
            string memberId = ThemeHelper.Prompt($"Enter Member ID:").NormalizeID();
            Member member = _libraryBranch.FindMember(memberId);
            _displayService.ShowMemberHistory(member);


        }

        public void HandleRegister()
        {
            string name = ThemeHelper.Prompt("Enter Full Name:");
            string phone = ThemeHelper.Prompt("Enter Phone Number:");
            if (!phone.IsPhoneValid())
                throw new ArgumentException("Invalid phone number format.");
            string email = ThemeHelper.Prompt("Enter Email Address:");
            if (!email.IsEmailValid())
                throw new ArgumentException("Invalid email address format.");

            Member member = _libraryBranch.RegisterMember(name, null, email, phone, DateOnly.FromDateTime(DateTime.Today));

            _displayService.ShowRegistrationSuccess(member);
        }

    }












}



    

