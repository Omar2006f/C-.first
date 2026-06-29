using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string Publisher { get; set; }
        public Magazine(string title, string id, int issueNumber, string publisher, int yearPublished)
            : base(title, id)
        {
            IssueNumber = issueNumber;
            Publisher = publisher;
            YearPublished = yearPublished;
        }
        public override string GetSummary()
        {
            return $"Magazine: {Title}, Issue: {IssueNumber}, Publisher: {Publisher}, Year Published: {YearPublished}";
        }
    }
}
