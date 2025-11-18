using System;

namespace Week4Workshop
{
    // Task 1: Student Class
    class Student
    {
        // Instance fields
        public string Name;
        public int Age;
        public string Program;

        // Static field (shared by all objects)
        public static string University = "Your University Name";

        // Optional: constructor to make assignment easier
        public Student(string name, int age, string program)
        {
            Name = name;
            Age = age;
            Program = program;
        }
    }

    // Task 2: Calculator Class
    class Calculator
    {
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }

    // Task 3: ParameterDemo Class
    class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number += 10;
        }

        public void GetFullName(out string fullname)
        {
            fullname = "Ram Prasad Shrestha";  // Replace with your name
        }

        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int n in numbers)
                sum += n;
            return sum;
        }
    }

    // Task 4: Player Class with Constructors
    class Player
    {
        public string PlayerName;
        public int Level;
        public int Health;

        // Default constructor
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        // Parameterized constructor
        public Player(string playerName, int level, int health)
        {
            PlayerName = playerName;
            Level = level;
            Health = health;
        }

        public void Display()
        {
            Console.WriteLine($"Player: {PlayerName}, Level: {Level}, Health: {Health}");
        }
    }

    // Task 5: Enum and Record
    enum DayType { Weekday, Weekend }

    record Book(string Title, string Author, double Price);

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Week 4 Workshop - OOP Concepts ===\n");

            // Task 1
            Console.WriteLine("Task 1: Class, Object & Fields");
            Student s1 = new Student("Hari Bahadur", 21, "BSc CSIT");
            Student s2 = new Student("Sita Sharma", 20, "BIT");

            Console.WriteLine($"Student 1: {s1.Name}, Age: {s1.Age}, Program: {s1.Program}");
            Console.WriteLine($"Student 2: {s2.Name}, Age: {s2.Age}, Program: {s2.Program}");
            Console.WriteLine($"University (static): {Student.University}\n");

            //  Task 2 
            Console.WriteLine("Task 2: Methods & Return Types");
            Calculator calc = new Calculator();
            calc.PrintWelcome();
            Console.WriteLine($"Add(5, 3) = {calc.Add(5, 3)}");
            Console.WriteLine($"Multiply(7) = {calc.Multiply(7)}");      // uses default num2=1
            Console.WriteLine($"Multiply(6, 4) = {calc.Multiply(6, 4)}\n");

            //  Task 3 
            Console.WriteLine("Task 3: Parameter Types (ref, out, params)");
            ParameterDemo pd = new ParameterDemo();

            int value = 50;
            pd.Increase(ref value);
            Console.WriteLine($"After Increase: {value}");

            pd.GetFullName(out string fullName);
            Console.WriteLine($"Full Name: {fullName}");

            int sum = pd.SumAll(10, 20, 30, 40, 50);
            Console.WriteLine($"Sum of 10,20,30,40,50 = {sum}\n");

            //  Task 4 
            Console.WriteLine("Task 4: Constructors");
            Player p1 = new Player();  // default constructor
            Player p2 = new Player("DragonKnight", 55, 100);

            // p1 has empty fields because default constructor didn't set them
            Console.WriteLine("Player 1 (default constructor):");
            Console.WriteLine($"Name: {p1.PlayerName}, Level: {p1.Level}, Health: {p1.Health}");

            p2.Display();
            Console.WriteLine();

            //  Task 5 
            Console.WriteLine("Task 5: Enums and Records");

            // Enum part
            Console.WriteLine("Enter a day of the week (e.g., Monday): ");
            string inputDay = Console.ReadLine().Trim();

            DayType dayType = (inputDay.ToLower() == "friday" || inputDay.ToLower() == "saturday")
                ? DayType.Weekend : DayType.Weekday;

            Console.WriteLine($"It is: {dayType}\n");

            // Record part
            Book book1 = new Book("Clean Code", "Robert C. Martin", 1200.00);
            Book book2 = book1 with { Title = "The Pragmatic Programmer", Price = 1500.00 };

            Console.WriteLine("Original Book:");
            Console.WriteLine(book1);

            Console.WriteLine("Modified Book (using 'with'):");
            Console.WriteLine(book2);

            // Deconstruction
            var (title, author, price) = book2;
            Console.WriteLine($"Deconstructed -> Title: {title}, Author: {author}, Price: {price}\n");

            // Task 6 
            Console.WriteLine("Task 6: Debugging Integer Division Bug");
            Console.WriteLine("Enter marks obtained: ");
            bool marksSuccess = int.TryParse(Console.ReadLine(), out int marks);

            Console.WriteLine("Enter total marks: ");
            bool totalSuccess = int.TryParse(Console.ReadLine(), out int total);

            if (marksSuccess && totalSuccess && total > 0)
            {
                // BUG: both marks and total are int → integer division → wrong percentage
                // double percentage = marks / total * 100;

                // Correct way:
                double percentage = (double)marks / total * 100;
                Console.WriteLine($"Percentage = {percentage:F2}%");
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }

            // When you debug:
            // Set breakpoint before calculation → hover over marks/total → both int
            // After calculation → percentage becomes 0 or wrong (e.g., 75/100*100 = 0)
            // Fix: cast one operand to double

            Console.ReadKey();
        }
    }
}