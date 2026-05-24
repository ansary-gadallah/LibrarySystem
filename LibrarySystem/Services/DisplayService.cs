using ConsoleTheme;
using LibrarySystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Services
{
    public class DisplayService
    {
        public void ShowBranchInfo(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("LIBRARY BRANCH INFO");
            Console.WriteLine($"{branch.ToDisplay}");
        }
        public void ShowAllUsers(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("All Registered Users\r\n");
            foreach (LibraryUser user in branch.Users)
            {
                string Header = user is Librarian ? "LIBRARIAN PROFILE" : "MEMBER PROFILE";
                ThemeHelper.PrintSectionTitle(Header);
                Console.WriteLine($"{user.ToDisplay()}");
            }
        }

        public void ShowAvailableCopies(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("Available Book Copies:\r\n");

            if (branch.GetAvailableCopies().Count == 0)
            {
                ThemeHelper.PrintWarning("No available book copies in this branch.");
            }
            else
            {
                foreach (BookCopy copy in branch.GetAvailableCopies())
                {
                    Console.WriteLine($"{copy.ToDisplay()}");
                }

            }

        }

        public void ShowAllBookCopies(LibraryBranch branch)
        {
            ThemeHelper.PrintHeader("All Book Copies:\r\n");
            if (branch.BookCopies.Count == 0)
            {
                ThemeHelper.PrintWarning("No available book copies in this branch.");
                return;
            }
            else
            {
                foreach (BookCopy copy in branch.BookCopies)
                {
                    Console.WriteLine($"{copy.ToDisplay()}");
                }

            }
        }
        public void ShowMemberHistory(Member member)
        {
            ThemeHelper.PrintSectionTitle($" Borrowing History for {member.Name}");
            Console.WriteLine(member.GetHistoryDisplay());
        }

        public void ShowBorrowSuccess(BookCopy copy, Member member)
        {
            ThemeHelper.PrintSuccess($"Copy with ID {copy.CopyId}: {copy.Book.Title} borrowed successfully.");
            ThemeHelper.PrintSuccess("due date: " + copy.ActiveTransaction!.DueDate.ToShortDateString());
        }

        public void ShowReturnSuccess(BookCopy copy, decimal fine)
        {
            ThemeHelper.PrintSuccess($"Copy with ID {copy.CopyId}: {copy.Book.Title} returned successfully.");
            if (fine > 0)
            {
                ThemeHelper.PrintWarning($"A fine of {fine:F2} EGP is due for late return.");
            }
            else
            {
                ThemeHelper.PrintSuccess("No fine due. Thank you for returning on time!");
            }
        }


        public void ShowRegistrationSuccess(Member member)
        {
            ThemeHelper.PrintSuccess($"Member {member.Name} registered successfully with Membership ID: {member.MemberShipId}");
        }
        public void ShowAddBookCopySuccess(BookCopy copy)
        {
            ThemeHelper.PrintSuccess($"Book copy with ID {copy.CopyId}:{copy.Book.Title} added successfully to the library.");
        }   



    }
} 
