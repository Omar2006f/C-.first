using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public class Member 
    {
        private string name;
        private string memberId;
        private DateTime joinDate;

        private List<LibraryItem> BorrowedItems;

       public string Name { get => name; set => name = value; }

       public string MemberId { get => memberId; set => memberId = value; }

        public DateTime JoinDate {get => joinDate;
            set
            {
                if (value>DateTime.Now)
                {
                    throw new ArgumentException("cant set ");
                }
                    joinDate = value;
            }
        }

        public void BorrowItem(LibraryItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Item cannot ");

            item.CheckOut();

            BorrowedItems.Add(item);
        }

        public void ReturnItem(LibraryItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Item cannot");

            item.ReturnItem();

            BorrowedItems.Remove(item);
        }

        public Member(string name, string memberId, DateTime joinDate)
        {
            Name = name;
            MemberId = memberId;
            JoinDate = joinDate;
            BorrowedItems = new List<LibraryItem>();
        }

    }
}
