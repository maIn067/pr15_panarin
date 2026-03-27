using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt15_panarin
{
    public class StudentGroup
    {
        private List<Student> students;

        public StudentGroup()
        {
            students = new List<Student>();
        }

        public int Count => students.Count;

        public List<Student> GetAll()
        {
            return new List<Student>(students);
        }
        public void RemoveAt(int index)
        {
            if (index >= 0 && index < students.Count)
            {
                students.RemoveAt(index);
            }
        }

        public void Clear()
        {
            students.Clear();
        }

        public List<Student> SearchBySurname(string query)
        {
            if (String.IsNullOrEmpty(query))
            {
                return GetAll();
            }
            return students.Where(s => s.Surname.ToLower().Contains(query.ToLower())).ToList();
        }
        public List<Student> SearchByPhone(string query)
        {
            if (String.IsNullOrEmpty(query))
            {
                return GetAll();
            }
            return students.Where(s => s.Phone.Contains(query)).ToList();
        }
        public List<Student> SearchByBirthDate(DateTime date)
        {
            return students.Where(s => s.BirthDate.Date == date.Date).ToList();
        }
        public void SortBySurname()
        {
            students = students.OrderBy(s => s.Surname).ThenBy(s => s.Name).ToList();
        }

        public void SortByBirthDate() 
        {
            students = students.OrderBy(s => s.BirthDate).ToList();
        }

        public string GetReport()
        {
            if (students.Count == 0)
            {
                return "Группа без людей/пуста";
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Отчет по группе");
            sb.AppendLine($"Всего студентов: {students.Count}");
            sb.AppendLine(new string('-', 40));
            for (int i = 0; i < students.Count; i++)
            {
                var s = students[i];
                sb.AppendLine($"{i + 1}. {s.Surname} {s.Name}");
                sb.AppendLine($"Дата рождения: {s.BirthDate:dd.MM.yyyy}");
                sb.AppendLine($"Телефон: {s.Phone}");
                sb.AppendLine();
            }
            return sb.ToString();
        }
        public void AddStudent(Student student)
        {
            students.Add(student);
        }

    }
}
