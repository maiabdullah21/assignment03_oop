using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace assignment03_oop
{
    public enum SecurityLevel
    {
        Guest,
        Developer,
        Secretary,
        DBA,
        SecurityOfficer
    }

    public enum Gender
    {
        M, 
        F  
    }

    public enum Permissions
    {
        None = 0,
        Read = 1,
        Write = 2,
        Delete = 4,
        Execute = 8,
        Full = Read | Write | Delete | Execute
    }

    internal class Employee
    {
        //public int ID { get; set; }
        //public string Name { get; set; }
        //public SecurityLevel Security { get; set; }
        //public decimal Salary { get; set; }
        //public DateTime HireDate { get; set; }
        //public Gender GenderType { get; set; }

        public int ID { get; set; }
        public string Name { get; set; }
        public SecurityLevel Security { get; set; }
        public Permissions EmpPermissions { get; set; }
        public decimal Salary { get; set; }
        public HiringDate HireDate { get; set; }
        public Gender Gender { get; set; }
        public Employee(int id, string name, SecurityLevel security, Permissions permissions,
                        decimal salary, HiringDate hireDate, Gender gender)
        {
            //ID = id;
            //Name = name;
            //Security = security;
            //Salary = salary;
            //HireDate = hireDate;
            //GenderType = gender;

            ID = id > 0 ? id : 1;
            Name = !string.IsNullOrEmpty(name) ? name : "Unknown";
            Security = security;
            EmpPermissions = permissions;
            Salary = salary >= 0 ? salary : 0;
            HireDate = hireDate ?? new HiringDate(1, 1, 2000);
            Gender = gender;
        }

        public override string ToString()
        {
            //return string.Format(
            //    "ID: {0}\nName: {1}\nSecurity Level: {2}\nSalary: {3}\nHire Date: {4:dd/MM/yyyy}\nGender: {5}",
            //    ID,
            //    Name,
            //    Security,
            //    String.Format("{0:C}", Salary), 
            //    HireDate,
            //    GenderType
            //);
            return $"ID: {ID}, Name: {Name}, Security: {Security}, " +
                   $"Permissions: {EmpPermissions}, Salary: {Salary:C}, " +
                   $"Hire Date: {HireDate}, Gender: {Gender}";
        }

    }
}
