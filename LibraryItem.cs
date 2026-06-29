using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public abstract class LibraryItem
    {
        private string _title;
        public string Title
        {
            get=>_title; set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("Title cannot be space.");
                }
                else
                {
                    _title = value;
                }
            }
        }
        public string Id { get; private set; }

        public LibraryItem(string title, string id)
        {
            Title = title;
            Id = id;
        }
        public bool IsCheckedOut { get; set; } = false;

        private int _yearPublished; 
        public int YearPublished { get => _yearPublished; set
            {
                if (value >= 1450 && value <= 2026)
                {
                    _yearPublished = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Year published must be a valid year (1450-2026).");
                }
            }
        }

        public void CheckOut()
        {
            if (IsCheckedOut)
            {
                throw new InvalidOperationException("Item is already checked out.");
            }
            IsCheckedOut = true;
        }
        public void ReturnItem()
        {
            if (!IsCheckedOut)
            {
                throw new InvalidOperationException("Item is not checked out.");
            }
            IsCheckedOut = false;
        }

        public abstract string GetSummary();

        public override string ToString()
        {
            return GetSummary();
        }   
    }
}
