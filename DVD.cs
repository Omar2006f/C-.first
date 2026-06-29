using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public class DVD : LibraryItem, ILendable
    {
        public string Director { get; set; }
        public int Duration { get; set; }

        public int MaxLoanDays => 7;

        public DateTime? DueDate { get; private set; }

        public DVD(string title, string id, string director, int duration, int yearPublished)
            : base(title, id)
        {
            Director = director;
            Duration = duration;
            YearPublished = yearPublished;
        }
        public override string GetSummary()
        {
            return $"DVD: {Title}, Director: {Director}, Duration: {Duration} minutes, Year Published: {YearPublished}";
        }
       
    }
}
