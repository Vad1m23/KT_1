using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp55
{
    public class Book
    {
        public string Title;
        private int _pages;

        public int Pages
        {
            get { return _pages; }
            set
            {
                if (value >= 1)
                    _pages = value;
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Книга: {Title}, страниц: {_pages}");
        }
    }

    public class Rectangle
    {
        private double _width;
        private double _height;

        public double Width
        {
            get { return _width; }
            set
            {
                if (value > 0)
                    _width = value;
            }
        }

        public double Height
        {
            get { return _height; }
            set
            {
                if (value > 0)
                    _height = value;
            }
        }

        public double Area()
        {
            return _width * _height;
        }
    }

    public class Student
    {
        public string Name;
        private int _grade;

        public int Grade
        {
            get { return _grade; }
            set
            {
                if (value >= 1 && value <= 5)
                    _grade = value;
            }
        }

        public void Print()
        {
            Console.WriteLine($"Студент: {Name}, оценка: {_grade}");
        }
    }

    public class Phone
    {
        public string Model;
        private int _battery;

        public int Battery
        {
            get { return _battery; }
            set
            {
                if (value >= 0 && value <= 100)
                    _battery = value;
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Телефон: {Model}, заряд: {_battery}%");
        }
    }

    class Program
    {
        static void ChangeBookTitle(Book b)
        {
            b.Title = "Новое название";
        }

        static void ReassignBook(Book b)
        {
            b = new Book();
            b.Title = "Другая книга";
            b.Pages = 100;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Book b1 = new Book();
            b1.Title = "Преступление и наказание";
            b1.Pages = 500;
            b1.PrintInfo();

            ChangeBookTitle(b1);
            Console.WriteLine("После ChangeBookTitle: " + b1.Title);

            ReassignBook(b1);
            Console.WriteLine("После ReassignBook: " + b1.Title);

            Rectangle r = new Rectangle();
            r.Width = 5;
            r.Height = 10;
            Console.WriteLine($"Площадь: {r.Area()}");

            Student s = new Student();
            s.Name = "Иван";
            s.Grade = 5;
            s.Print();

            s.Grade = 10;
            s.Print();

            Phone p1 = new Phone();
            p1.Model = "iPhone 13";
            p1.Battery = 85;
            p1.ShowInfo();

            Phone p2 = new Phone();
            p2.Model = "Samsung 20";
            p2.Battery = 20;
            p2.ShowInfo();
        }
    }
}
