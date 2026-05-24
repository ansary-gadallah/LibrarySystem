using LibrarySystem.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class Book:IDisplayable
    {
        

        public string ISBN { get; private set; }
        public string Title { get; private set; }
        public string AuthorName { get; private set; }
        public string Category { get; private set; }
        public int PublicationYaer { get; private set; }
        public Book(string iSBN, string title, string authorName, string category, int publicationYaer)
        {
            ISBN = iSBN;
            Title = title;
            AuthorName = authorName;
            Category = category;
            PublicationYaer = publicationYaer;
        }

        public Book(string iSBN, string title):this(iSBN,title,"Unknown","General",0)
        {
            
        }

        public string ToDisplay()
        {
            return $@"ISBN: {ISBN}, Title: {Title}, Author: {AuthorName}, Category: {Category}, Year: {PublicationYaer}";
        }
    }
}
