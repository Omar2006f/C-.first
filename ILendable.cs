using System;
using System.Collections.Generic;
using System.Text;

namespace C_.first
{
    public interface ILendable
    {
        public int MaxLoanDays { get; }

        DateTime? DueDate {  get; }
    }
}
