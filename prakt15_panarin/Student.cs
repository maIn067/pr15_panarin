using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt15_panarin
{
    public class Student
    {
        public string Surname { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }


        public string BirthDateString => BirthDate.ToString("dd.MM.yyyy");

        public string FullName => $"{Surname} {Name}";

        public Student()
        {
            Surname = string.Empty;
            Name = string.Empty;
            Phone = string.Empty;
            BirthDate = DateTime.Now;
        }

        public Student(string _surname, string _name, DateTime _birthdate, string _phone)
        {
            this.Surname = _surname;
            this.Name = _name;
            this.Phone = _phone;
            this.BirthDate = _birthdate;
        }
    }
}
