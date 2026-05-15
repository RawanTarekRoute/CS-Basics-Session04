using System.Diagnostics;
using System.Text;

namespace Basics.Session04
{
    enum DayOfWeek
    {
        Sunday = 1,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday
    }
    class Program
    {
        public static void Main(string[] args)
        {

            #region Nullable Types && Operators
            //int? Age = null; // Nullable<int> Age;
            //Console.WriteLine(Age.HasValue);

            //int? score = 95;
            //Console.WriteLine(score.Value);

            // Nullable Reference Type NRT

            // ! null forgiving operator -> Allow the null temporarily
            // ?? Null Coalescing operator -> Provide a default value if the value is null
            // ? Null Conditional Operator
            // ??= Null Coalescing Assignment Operator => Vairable Carry Null Value, Assign to it a default one.

            //Order? order = null;
            //Console.WriteLine(order?.Name ?? "Default Value");

            //Console.WriteLine(order.Customer.Name ?? "No Name");



            //Order order02 = new();
            //// Id => Default Value => 0
            //// Name => Default Value => Null
            //// Customer => Default Value => Null

            //string text = null;

            //text ??= "Default Value";
            //Console.WriteLine(text);

            #endregion

            //// String is immutable
            //string name = "Rawan";
            //Console.WriteLine(name.GetHashCode());
            //name = "Jana";
            //Console.WriteLine(name.GetHashCode());
            //Console.WriteLine(name);


            //// Heap 
            //// Hello
            //// Hello

            //string originalVariable = "Hello";
            //string modifiedVariable = originalVariable.ToUpper();

            //Console.WriteLine($"Original Variable: {originalVariable}");
            //Console.WriteLine($"Modified Variable: {modifiedVariable}");


            // Hello
            // Hello

            // Heap => Hello  0FXX
            // Heap => Hello  0VXX
            // String Pool => Hello => 0FXX 

            //string s1 = "Hello";
            //string s2 = "Hello";

            //string s3 = new("Hello".ToCharArray());

            //Console.WriteLine($"s1 HashCode: {s1.GetHashCode()}");
            //Console.WriteLine($"s2 HashCode: {s2.GetHashCode()}");
            //Console.WriteLine($"s3 HashCode: {s3.GetHashCode()}");


            //// Objects based on the reference 
            //Console.WriteLine(ReferenceEquals(s1, s2));
            //Console.WriteLine($"Reference Equals S1, S3 {ReferenceEquals(s1, s3)}");
            //// Objects based on the value
            //Console.WriteLine(s1.Equals(s2));
            //Console.WriteLine($"Equals S1, S3 {s1.Equals(s3)}");


            //string sinput = Console.ReadLine();
            ////string.Intern(sinput);

            //string copy = "Ali";
            //Console.WriteLine($"Reference Equals sinput, copy {ReferenceEquals(sinput, copy)}");


            // StringBuilder => Mutable


            //StringBuilder stringBuilder = new();
            //stringBuilder.Append("Ahmed");
            //Console.WriteLine(stringBuilder.GetHashCode());
            //stringBuilder.Append(" ");
            //Console.WriteLine(stringBuilder.GetHashCode());
            //stringBuilder.Append("Mohamed");
            //Console.WriteLine(stringBuilder.GetHashCode());

            //string result = stringBuilder.ToString();
            //Console.WriteLine(result);


            //// S1, S2 => 0FXX => Mohamed Ali

            //StringBuilder s1 = new("Mohamed");
            //StringBuilder s2 = s1;

            //Console.WriteLine(s1);
            //Console.WriteLine(s2);

            //s2.Append(" Ali");

            //Console.WriteLine(s1);
            //Console.WriteLine(s2);

            // Hello s1
            // Hello s2 => new()

            //Stopwatch stopwatch = Stopwatch.StartNew();
            //string strResult = string.Empty; // ""

            //for (int i = 0; i < 100000; i++)
            //{
            //    strResult += i;
            //}

            //stopwatch.Stop();
            //Console.WriteLine($"Time taken to concatenate strings: {stopwatch.ElapsedMilliseconds} ms");

            ////stopwatch.Restart();

            //Stopwatch stopwatch2 = Stopwatch.StartNew();
            //StringBuilder sbResult = new();

            //for (int i = 0; i < 100000; i++)
            //{
            //    sbResult.Append(i);
            //}

            //stopwatch2.Stop();
            //Console.WriteLine($"Time taken to concatenate StringBuilder: {stopwatch2.ElapsedMilliseconds} ms");


            //string name = "Rawan";
            //string lastName = "Ali";

            //// 1. Simple Concatenation
            //Console.WriteLine(name + " " + lastName);

            //// 2. String Interpolation Most Common
            //Console.WriteLine($"First Name is: {name}, Last Name {lastName}  {DateTime.Now}");

            //// 3. String Composition (Format Function)
            //string result = string.Format("First Name is {0}, Last Name {1} ", name, lastName);
            //Console.WriteLine(result);



            // 1. If/Else Statements

            int score = 81;

            if (score >= 90)
            {
                Console.WriteLine("Excellent");
                //.....

            }

            else if (score >= 80)
                Console.WriteLine("Very Good");


            bool hasLicense = true;
            int dirverAge = 25;

            if (hasLicense)
            {
                if (dirverAge >= 25)
                    Console.WriteLine("You can drive");
                else
                    Console.WriteLine("You are too young to drive");

            }
            else 
                Console.WriteLine("You need a license to drive");

            void checkDriver(int age, bool hasLicense)
            { 
                if (!hasLicense)
                {
                    Console.WriteLine("You need a license to drive");
                    return;
                }

                if (age < 25)
                {
                    Console.WriteLine("You are too young to drive");
                    return;
                }

                Console.WriteLine("You can drive");

            }


            if (hasLicense && dirverAge >= 25)
                Console.WriteLine("You can drive");
            
            if (hasLicense || dirverAge >= 25)
                Console.WriteLine("You can drive");


            // 2. Switch Expression


            int dayNumber = 3;

            switch (dayNumber)
            {
                case 1:
                    Console.WriteLine("Sunday");
                    break;
                case 2: 
                    Console.WriteLine("Monday");
                    break;
                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wednesday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday");
                    break;
                case 7:
                    Console.WriteLine("Saturday");
                    break;
                default:
                    Console.WriteLine("Invalid Day Number");
                    break;
            }


            DayOfWeek day = (DayOfWeek)dayNumber;
            switch (day)
            {
                case DayOfWeek.Sunday:
                    break;
                case DayOfWeek.Monday:
                    break;
                case DayOfWeek.Tuesday:
                    break;
                case DayOfWeek.Wednesday:
                    break;
                case DayOfWeek.Thursday:
                    break;
                case DayOfWeek.Friday:
                case DayOfWeek.Saturday:
                    Console.WriteLine("Weekend");
                    break;
                default:
                    break;
            }


            // Switch Expression => C# 8.0
            int month = 12;
            string season = month switch
            {
                12 or 1 or 2 => "Winter",
                3 or 4 or 5 => "Spring",
                6 or 7 or 8 => "Summer",
                9 or 11 or 11 => "Autumn",
                _ => "Invalid Month Number"
            };

            Console.WriteLine(season);


            // 3. Ternary Operator
            //bool isLoggedIn = true;
            //string message = isLoggedIn ? "Welcome User!" : "Please Log In!";


            //int score02 = 85;
            //string result02 = score02 >= 90 ? "Excellent" :
            //                  score02 >= 80 ? "Very Good" :
            //                  score02 >= 70 ? "Good" :
            //                  score02 >= 60 ? "Pass" : "Fail";


            //// 1. For Loop => Count, Range
            //for (int i = 10; i >= 1; i--)
            //{
            //    Console.WriteLine(i);
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.WriteLine(j);
            //    }


            //}

            //// 2. Foreach Loop => Collections
            //string[] names = { "Rawan", "Jana", "Ali" };

            //foreach(string name in names)
            //    Console.WriteLine(name);

            // 3. While Loop

            //string input = Console.ReadLine() ?? string.Empty;

            //while (string.IsNullOrEmpty(input))
            //{
            //    Console.WriteLine("Input cannot be empty. Please enter a value:");
            //    input = Console.ReadLine() ?? string.Empty;
            //}

            string input;

            do
            {
                Console.WriteLine("Please enter a valid input");
                input = Console.ReadLine() ?? string.Empty;
            } while (string.IsNullOrEmpty(input));





        }

    }


    class Order
    {
        // field, Property
        public int Id { get; set; }
        public string Name { get; set; }
        public Customer Customer { get; set; } = null!;
    }

    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
