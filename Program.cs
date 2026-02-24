using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interface_and_abstract
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Simple demo
            var student = new Student("John", "Doe", "555-0100", "john@example.com", "Computer Science", "S1001");
            student.RegisterCourse("Algorithms");

            var lecturer = new Lecturer("Alice", "Smith", "555-0200", "alice@example.com", "Computer Science", "Associate Professor");
            lecturer.RegisterCourse("Data Structures");
            lecturer.Train("Data Structures");
            lecturer.ApproveResult(student.GetFullName());

            var person = new GeneralPerson("Bob", "Brown", "555-0300", "bob@example.com", "Acme Corp", "Manager");
            person.RegisterCourse("Workplace Safety");
            person.Train("Workplace Safety");
            person.ApproveResult("Trainee X");
        }
    }

    // Abstract base class
    public abstract class Person
    {
        protected string firstName;
        protected string lastName;
        protected string phone;
        protected string email;

        protected Person(string firstName, string lastName, string phone = "", string email = "")
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.phone = phone;
            this.email = email;
        }

        public string GetFullName()
        {
            return $"{firstName} {lastName}";
        }

        public abstract string GetRole();
    }

    // Interfaces
    public interface Trainable
    {
        void RegisterCourse(string courseName);
    }

    public interface Trainer
    {
        void Train(string courseName);
        void ApproveResult(string traineeName);
    }

    // Student implements Trainable
    public class Student : Person, Trainable
    {
        public string Major { get; }
        public string StudentId { get; }
        private readonly List<string> registeredCourses = new List<string>();

        public Student(string firstName, string lastName, string phone, string email, string major, string studentId)
            : base(firstName, lastName, phone, email)
        {
            Major = major;
            StudentId = studentId;
        }

        public void RegisterCourse(string courseName)
        {
            registeredCourses.Add(courseName);
            Console.WriteLine($"{GetFullName()} registered for {courseName}.");
        }

        public override string GetRole()
        {
            return "Student";
        }
    }

    // Lecturer implements Trainable, Trainer
    public class Lecturer : Person, Trainable, Trainer
    {
        public string Major { get; }
        public string AcademicPosition { get; }
        private readonly List<string> registeredCourses = new List<string>();

        public Lecturer(string firstName, string lastName, string phone, string email, string major, string academicPosition)
            : base(firstName, lastName, phone, email)
        {
            Major = major;
            AcademicPosition = academicPosition;
        }

        public void RegisterCourse(string courseName)
        {
            registeredCourses.Add(courseName);
            Console.WriteLine($"Lecturer {GetFullName()} added course {courseName} to their list.");
        }

        public void Train(string courseName)
        {
            Console.WriteLine($"Lecturer {GetFullName()} is training course: {courseName}.");
        }

        public void ApproveResult(string traineeName)
        {
            Console.WriteLine($"Lecturer {GetFullName()} approved result for {traineeName}.");
        }

        public override string GetRole()
        {
            return "Lecturer";
        }
    }

    // GeneralPerson implements Trainable, Trainer
    public class GeneralPerson : Person, Trainable, Trainer
    {
        public string Workplace { get; }
        public string Position { get; }
        private readonly List<string> registeredCourses = new List<string>();

        public GeneralPerson(string firstName, string lastName, string phone, string email, string workplace, string position)
            : base(firstName, lastName, phone, email)
        {
            Workplace = workplace;
            Position = position;
        }

        public void RegisterCourse(string courseName)
        {
            registeredCourses.Add(courseName);
            Console.WriteLine($"{GetFullName()} registered for {courseName} at {Workplace}.");
        }

        public void Train(string courseName)
        {
            Console.WriteLine($"{GetFullName()} from {Workplace} is training: {courseName}.");
        }

        public void ApproveResult(string traineeName)
        {
            Console.WriteLine($"{GetFullName()} approved result for {traineeName}.");
        }

        public override string GetRole()
        {
            return "GeneralPerson";
        }
    }
}
