using System;
using System.Collections.Generic;
using System.Text;

namespace Account_Registration
{
    internal class StudentInfoClass
    {
        public delegate long DelegateNumber(long number);
        public delegate string DelegateText(string txt);

        public static string FirstName = string.Empty;
        public static string LastName = string.Empty;
        public static string MiddleName = string.Empty;
        public static string Address = string.Empty;
        public static string Program = string.Empty;

        public static long Age = 0;
        public static long ContactNo = 0;
        public static long StudentNo = 0;

        public static string GetFirstName()
        {
            return FirstName;
        }

        public static string GetLastName()
        {
            return LastName;
        }

        public static string GetMiddleName()
        {
            return MiddleName;
        }

        public static string GetAddress()
        {
            return Address;
        }

        public static string GetProgram()
        {
            return Program;
        }

        public static long GetAge()
        {
            return Age;
        }

        public static long GetContactNo()
        {
            return ContactNo;
        }

        public static long GetStudentNo()
        {
            return StudentNo;
        }
    }
}