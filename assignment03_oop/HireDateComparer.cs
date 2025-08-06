using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment03_oop
{
    public class HireDateComparer : IComparer
    {
        public int Compare(object x, object y)
        {
            // Boxing happens here: casting reference to value type
            BoxingCounter.Boxing += 2;

            Employee emp1 = (Employee)x;
            Employee emp2 = (Employee)y;

            return emp1.HireDate.CompareTo(emp2.HireDate);
        }
    }
}
