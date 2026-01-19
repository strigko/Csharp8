using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CS8
{
    internal class StudentJournal : IEnumerable, IJson
    {
        Random r;
        public Student1[] students { get; private set; }

        public StudentJournal()
        {
            r = new Random();
            students = new Student1[]
            {
                new Student1 { Name="John", Surname="Miller", BirthDate= new DateTime(1997,3, 12) },
                new Student1 { Name="Billy", Surname="Mayson", BirthDate= new DateTime(r.Next(1990, 2015), r.Next(1,13), r.Next(1, 25)) },
                new Student1 { Name="Steve", Surname="Carlson", BirthDate= new DateTime(r.Next(1990, 2015), r.Next(1,13), r.Next(1, 25)) },
                new Student1 { Name="Mike", Surname="Tyson", BirthDate= new DateTime(r.Next(1990, 2015), r.Next(1,13), r.Next(1, 25)) },
            };
        }

        public void Sort(IComparer? comparer = null)
        {
            if (comparer != null)
                Array.Sort(students, comparer);
            else
                Array.Sort(students);
        }

        public IEnumerator GetEnumerator()
        {
            return students.GetEnumerator();
        }

        public string ToJson()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("[");
            for (int i = 0; i < students.Length; i++)
            {
                sb.Append(students[i].ToJson());
                if (i != students.Length - 1)
                    sb.AppendLine(",");
            }
            sb.AppendLine();
            sb.Append("]");
            return sb.ToString();
        }
    }
}