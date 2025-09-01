using System;

namespace AssignmentSolution
{
    // ========================= ENUMS =========================
    enum Weekdays
    {
        Monday = 1,
        Tuesday,
        Wednesday,
        Thursday,
        Friday
    }

    enum Grades : short
    {
        F = 1,
        D,
        C,
        B,
        A
    }

    enum Gender : byte
    {
        Male,
        Female
    }

    // ========================= CLASSES =========================
    class Person
    {
        public string Name { get; set; }
        public string Department { get; set; }   // Added property
    }

    class Parent
    {
        public virtual int Salary { get; set; } = 5000;
    }

    class Child : Parent
    {
        public sealed override int Salary { get; set; } = 7000;

        public void DisplaySalary()
        {
            Console.WriteLine($"Salary: {Salary}");
        }
    }

    static class Utility
    {
        public static int RectanglePerimeter(int length, int width)
        {
            return 2 * (length + width);
        }

        public static double ConvertTemp(double temp, bool toCelsius)
        {
            return toCelsius ? (temp - 32) * 5 / 9 : (temp * 9 / 5) + 32;
        }
    }

    class ComplexNumber
    {
        public int Real { get; set; }
        public int Imag { get; set; }

        public ComplexNumber(int r, int i)
        {
            Real = r;
            Imag = i;
        }

        public static ComplexNumber operator *(ComplexNumber c1, ComplexNumber c2)
        {
            return new ComplexNumber(c1.Real * c2.Real - c1.Imag * c2.Imag,
                                     c1.Real * c2.Imag + c1.Imag * c2.Real);
        }

        public override string ToString()
        {
            return $"{Real} + {Imag}i";
        }
    }

    class Employee
    {
        public string Name { get; set; }
        public Department Department { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is Employee e)
                return Name == e.Name && Department.Equals(e.Department);
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Name, Department);

        public override string ToString() => $"{Name} - {Department.DeptName}";
    }

    class Department
    {
        public string DeptName { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is Department d)
                return DeptName == d.DeptName;
            return false;
        }

        public override int GetHashCode() => DeptName.GetHashCode();
    }

    // ========================= GENERICS =========================
    class Helper
    {
        public static T Max<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }
    }

    class Helper2<T>
    {
        public static int SearchArray(T[] arr, T value)
        {
            for (int i = 0; i < arr.Length; i++)
                if (arr[i].Equals(value)) return i;
            return -1;
        }

        public static void ReplaceArray(T[] arr, T oldValue, T newValue)
        {
            for (int i = 0; i < arr.Length; i++)
                if (arr[i].Equals(oldValue)) arr[i] = newValue;
        }
    }

    // ========================= STRUCTS =========================
    struct Rectangle
    {
        public int Length { get; set; }
        public int Width { get; set; }
    }

    struct Circle
    {
        public double Radius { get; set; }
        public string Color { get; set; }
    }

    class CircleClass
    {
        public double Radius { get; set; }
        public string Color { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // Problem 1: Weekdays
            foreach (Weekdays day in Enum.GetValues(typeof(Weekdays)))
                Console.WriteLine($"{day} = {(int)day}");

            // Problem 2: Grades enum
            foreach (Grades g in Enum.GetValues(typeof(Grades)))
                Console.WriteLine($"{g} = {(short)g}");

            // Problem 3: Person
            var p1 = new Person { Name = "Ali", Department = "IT" };
            var p2 = new Person { Name = "Sara", Department = "HR" };
            Console.WriteLine($"{p1.Name} - {p1.Department}");
            Console.WriteLine($"{p2.Name} - {p2.Department}");

            // Problem 4: Child salary
            var c = new Child();
            c.DisplaySalary();

            // Problem 5: Static method perimeter
            Console.WriteLine($"Perimeter: {Utility.RectanglePerimeter(5, 10)}");

            // Problem 6: Complex multiplication
            var n1 = new ComplexNumber(2, 3);
            var n2 = new ComplexNumber(4, 5);
            Console.WriteLine($"Multiplication: {n1 * n2}");

            // Problem 7: Gender memory usage
            Console.WriteLine($"Size of Gender (byte): {sizeof(byte)} vs Default int: {sizeof(int)}");

            // Problem 8: Temperature conversion
            Console.WriteLine($"100F to C: {Utility.ConvertTemp(100, true)}");

            // Problem 9: Enum.TryParse
            string input = "A";
            if (Enum.TryParse(input, out Grades grade))
                Console.WriteLine($"Parsed grade: {grade}");
            else
                Console.WriteLine("Invalid input!");

            // Problem 10: Employee Equals & Search
            var dept1 = new Department { DeptName = "IT" };
            var dept2 = new Department { DeptName = "HR" };
            Employee[] emps = {
                new Employee { Name = "Ali", Department = dept1 },
                new Employee { Name = "Sara", Department = dept2 }
            };
            var target = new Employee { Name = "Sara", Department = dept2 };
            Console.WriteLine($"Found at index: {Helper2<Employee>.SearchArray(emps, target)}");

            // Problem 11: Generic Max
            Console.WriteLine($"Max of 5 and 10: {Helper.Max(5, 10)}");
            Console.WriteLine($"Max of 5.5 and 2.2: {Helper.Max(5.5, 2.2)}");
            Console.WriteLine($"Max of 'apple' and 'banana': {Helper.Max("apple", "banana")}");

            // Problem 12: ReplaceArray
            int[] nums = { 1, 2, 2, 3 };
            Helper2<int>.ReplaceArray(nums, 2, 9);
            Console.WriteLine(string.Join(", ", nums));

            string[] words = { "hi", "bye", "hi" };
            Helper2<string>.ReplaceArray(words, "hi", "hello");
            Console.WriteLine(string.Join(", ", words));

            // Problem 13: Swap Rectangles
            Rectangle r1 = new Rectangle { Length = 5, Width = 2 };
            Rectangle r2 = new Rectangle { Length = 8, Width = 3 };
            Swap(ref r1, ref r2);
            Console.WriteLine($"R1: {r1.Length}x{r1.Width}, R2: {r2.Length}x{r2.Width}");

            // Problem 14: Circle struct vs class
            Circle s1 = new Circle { Radius = 5, Color = "Red" };
            Circle s2 = new Circle { Radius = 5, Color = "Red" };
            Console.WriteLine($"Struct Equals: {s1.Equals(s2)}");

            var cs1 = new CircleClass { Radius = 5, Color = "Red" };
            var cs2 = new CircleClass { Radius = 5, Color = "Red" };
            Console.WriteLine($"Class Equals: {cs1.Equals(cs2)}");
            Console.WriteLine($"Class == : {cs1 == cs2}");
        }

        // Swap method for Rectangles
        static void Swap(ref Rectangle r1, ref Rectangle r2)
        {
            Rectangle temp = r1;
            r1 = r2;
            r2 = temp;
        }
    }
}

