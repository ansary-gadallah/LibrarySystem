using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Extensions
{
    public static class StringExtensions
    {
        public static string NormalizeID(this string value)
        {
             return value?.Trim().ToUpperInvariant() ?? string.Empty;

        }
        public static bool IsPhoneValid(this string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                if (!char.IsDigit(value[i]) && value[i] != '-' && value[i] != ' ')
                    return false;
            }
            return true;

        }

        public static bool IsEmailValid(this string value)
        {
           bool hasAt=false;
            bool hasDot=false;
            foreach (char c in value)
            {
                if (c == '@')
                    hasAt = true;
                else if (c == '.')
                    hasDot = true;
            }
            return hasAt && hasDot;
        }   

        




    }
}
