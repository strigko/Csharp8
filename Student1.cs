using System;
using System.Text;

namespace CS8
{
    internal class Student1 : IJson, IComparable
    {
        public Guid Id { get; private set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }

        public Student1()
        {
            Id = Guid.NewGuid();
            Name = string.Empty;
            Surname = string.Empty;
        }

        public Student1(string name, string surname)
        {
            Id = Guid.NewGuid();
            Name = name;
            Surname = surname;
        }

        public void Print()
        {
            Console.WriteLine(@$"
StudentId: {Id}
Name: {Name}
Surname: {Surname}
BirthDate: {BirthDate:dd-MM-yyyy}
");
        }

        public override string ToString()
        {
            return $"Student: {Id}";
        }

        public int CompareTo(object? obj)
        {
            if (obj is Student1 student)
                return BirthDate.CompareTo(student.BirthDate);

            throw new NotImplementedException("Use only Student1");
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public string ToJson()
        {
            return @$"{{
  ""Id"" : ""{Id}"",
  ""Name"" : ""{Name}"",
  ""Surname"" : ""{Surname}"",
  ""BirthDate"" : ""{BirthDate:dd-MM-yyyy}""
}}";
        }
    }
}
