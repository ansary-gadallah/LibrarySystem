using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Contract
{
    public interface IBorrowable
    {
        // void Borrow(Member member ,int loanDays=14);
        decimal Return();
        bool IsAvailable();

    }
}
