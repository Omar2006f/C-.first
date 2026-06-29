using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public  class Book : LibraryItem , ILendable 
    {
    public string Author { get; set; }
        public string Genre { get; set; }
        public int PageCount { get; set; }

        public int MaxLoanDays => 21;
        public DateTime? DueDate { get; private set; }   

        public Book(string title, string id, string author, string genre, int pageCount, int yearPublished)
            : base(title, id)
        {
            Author = author;
            Genre = genre;
            PageCount = pageCount;
            YearPublished = yearPublished;
        }
        public override string GetSummary()
        {
            return $"Book: {Title}, Author: {Author}, Genre: {Genre}, Pages: {PageCount}, Year Published: {YearPublished}";
        }


    }
}
