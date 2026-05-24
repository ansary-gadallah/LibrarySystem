using LibrarySystem.Helpers;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibraryBranch branch = DataSeeder.Seed();
            DisplayService display = new DisplayService();
            LibraryService library = new LibraryService(branch, display);

            bool running = true;
            while (running)
            {
                try
                {

                    //Show Menue

                    ConsoleHelper.ShowMenu();

                    //Take Option 
                    string? choise = Console.ReadLine()?.Trim();

                    switch (choise)
                    {

                        case "1":
                            display.ShowBranchInfo(branch);
                            break;
                        case "2":
                            display.ShowAllUsers(branch);
                            break;
                        case "3":
                            display.ShowAvailableCopies(branch);
                            break;
                        case "4":
                            display.ShowAllBookCopies(branch);
                            break;
                        case "5":
                            library.HandleBorrow();
                            break;
                        case "6":
                            library.HandleReturn();
                            break;
                        case "7":
                            library.HandleHistory();
                            break;
                        case "8":
                            library.HandleRegister();
                            break;
                        case "0":
                            running = false;
                            Console.WriteLine("End Of Program");
                            break;

                        default:
                            Console.WriteLine("Invalid Options");
                            break;


                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Console.WriteLine("Press Enter To Continue");
                Console.ReadLine();
                Console.Clear();

            }
        }
    }
}
