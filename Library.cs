using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public class Library
    {
        private List<LibraryItem> _items = new List<LibraryItem>();
        private List<Member> _members = new List<Member>();

        
        public void AddItem(LibraryItem item)
        {
            _items.Add(item);
        }
        public LibraryItem FindById(string id)
        {
            return _items.Find(item => item.Id == id);
        }
        public bool RemoveItem(LibraryItem item)
        {
            LibraryItem find = FindById(item.Id);
            if (find != null)
            {
                _items.Remove(find);
            return true;
            }
            else
            {
                return false;
            }
}

        public List<LibraryItem> SearchByTitle(string keyword)
        {
            List<LibraryItem> results = new List<LibraryItem>();

            foreach (LibraryItem item in _items)
            {
                if (item.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                { 
                    results.Add(item);
                }
            }
            return results;
        }
    





    }
}
