using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment03_oop
{
   
    
        public class EBook : Book
        {
            public double FileSizeMB { get; set; } 

            public EBook(string title, string author, string isbn, double fileSizeMB)
                : base(title, author, isbn) 
            {
                FileSizeMB = fileSizeMB;
            }

            public override void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"File Size: {FileSizeMB} MB");
            }
        }
}
