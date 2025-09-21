using System;

namespace AssignmentC_3
{
    //6-	Write C# program that Assigning one reference type variable to another and modifying the object through one variable and mention what will happen
    class Persons
    {
        public string name;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
             //1-	Write a program that allows the user to enter a number then print it.
             Console.WriteLine("Please enter your number");
             Console.Write("numder: ");
             int.TryParse(Console.ReadLine(), out int number);
             Console.WriteLine($"The Number is {number}");
             Console.WriteLine("================================");
             /////////////////////////////////////////////////////// 
            //2-	Write C# program that converts a string to an integer, but the string contains non-numeric characters. And mention what will happen
             string name = "Mai";
             bool isbased = int.TryParse(name, out int MyInt1);
             Console.WriteLine(isbased);
             Console.WriteLine(MyInt1);
             Console.WriteLine("=================================");
             int MyInt2 = int.Parse(name);
             Console.WriteLine(MyInt2);
             Console.WriteLine("=================================");
             int MyInt3 = Convert.ToInt32(name);
             Console.WriteLine(MyInt3);
             Console.WriteLine("=================================");
             ///////////////////////////////////////////////////////
             //3-	Write C# program that Perform a simple arithmetic operation with floating-point numbers And mention what will happen
             float a = 5.55f, b = 2.22f;//تعريف متغيرين من نوع float يحمل رقم عشري 4 بايت
             float result = a / b;//تعريف متغير من نوع float يحمل رقم عشري 4 بايت يتم فيه تخزين ناتج قسمة المتغيرين
             Console.WriteLine(result);
             Console.WriteLine("=================================");
             ///////////////////////////////////////////////////////
            //4-	Write C# program that Extract a substring from a given string.
            Console.WriteLine("please enter your text");
            Console.Write("text: ");
            string text = Console.ReadLine();

            Console.Write("The Start = ");
            int.TryParse(Console.ReadLine(), out int TheStart);

            Console.Write("The Length = ");
            int.TryParse(Console.ReadLine(), out int TheLength);

            string Part = text.Substring(TheStart, TheLength);
            Console.WriteLine(Part);
            Console.WriteLine("=================================");
            ///////////////////////////////////////////////////////
            //5-	Write C# program that Assigning one value type variable to another and modifying the value of one variable and mention what will happen
            int x = 10;
            int y = x;
            Console.WriteLine(y);//implicit casting
                                 /////////////////////////////////////////
            double D = 10.2525;
            int I = Convert.ToInt32(D);
            Console.WriteLine(I);//Explicit casting
            Console.WriteLine("=================================");
            ///////////////////////////////////////////////////////
            //6-	Write C# program that Assigning one reference type variable to another and modifying the object through one variable and mention what will happen
              Persons p1 = new Persons();    // إنشاء كائن جديد
        p1.name = "Ali";             // تعيين الاسم

        Persons p2 = p1;              // p2 تشير لنفس الكائن اللي p1 بتشاور عليه

        p2.name = "Sara";           // نغيّر الاسم من خلال p2

        Console.WriteLine("p1.Name = " + p1.name);  // هيطبع Sara
        Console.WriteLine("p2.Name = " + p2.name);  // هيطبع Sara
            Console.WriteLine("=================================");
            ///////////////////////////////////////////////////////*/
            //7-	Write C# program that take two string variables and print them as one variable*/
            string Fname = "Mai";
            string Lname = "Hussein";
            Console.WriteLine($"{Fname} {Lname}");
            Console.WriteLine(string.Concat(Fname, " ", Lname));

            Console.WriteLine(Fname, " ", Lname);
            Console.WriteLine("=================================");
            ///////////////////////////////////////////////////////
            //8-	Write a program that calculates the simple interest given the principal amount, rate of interest, and time. The formula for simple interest is Interest = (principal * rate * time ) /100.*/
            Console.WriteLine("calculates the simple interest");

            Console.Write("principal: ");
            double.TryParse(Console.ReadLine(), out double principal);

            Console.Write("rate: ");
            double.TryParse(Console.ReadLine(), out double rate);

            Console.Write("time: ");
            double.TryParse(Console.ReadLine(), out double time);

            double Interest = (principal * rate * time) / 100;
            Console.WriteLine($"الفائدة البسيطة = {Interest} جنيه");
            Console.WriteLine("=================================");
            ///////////////////////////////////////////////////////*/
            //9-	Write a program that calculates the Body Mass Index (BMI) given a person's weight in kilograms and height in meters. The formula for BMI is BMI = (Weight)/(Height*Height)*/
             Console.WriteLine("calculates the Body Mass");

             Console.Write("weight in kilograms: ");
             double.TryParse(Console.ReadLine(), out double Weight);

             Console.Write("height in meters: ");
             double.TryParse(Console.ReadLine(), out double Height);

             double BMI = (Weight) / (Height * Height);

             Console.WriteLine($"The Weight is {Weight} KG and The Height is {Height} m The result {BMI}");
             Console.WriteLine("=================================");
             ///////////////////////////////////////////////////////*/
            //10-	Write a program that uses the ternary operator to check if the temperature is too hot, too cold, or just good. Assign the result in a variable then display the result. Assume that below 10 degrees is "Just Cold", above 30 degrees is "Just Hot", and anything else is "Just Good".*/
             int result = 37;
             if (result < 10)
             {
                 Console.WriteLine("degrees is Just Cold");
             }
             else if (result > 30)
             {
                 Console.WriteLine("degrees is Just Hot");
             }
             else
             {
                 Console.WriteLine("degrees is Just Good");
             }
             Console.WriteLine("=================================");
             ///////////////////////////////////////////////////////*/
            /*11-	Write a program that takes the date from the user and displays it in various formats using string interpolation.
            Ex :
            Today’s date : 20 , 11 , 2001
            Today's date : 20 / 11 / 2001
            Today's date : 20 – 11 – 2001*/
            Console.WriteLine("enter the day");
            int.TryParse(Console.ReadLine(), out int TheDay);

            Console.WriteLine("enter the month");
            int.TryParse(Console.ReadLine(),out int TheMonth);

            Console.WriteLine("enter the year");
            int.TryParse(Console.ReadLine(), out int TheYear);

            Console.WriteLine($"Today’s date:{TheDay},{TheMonth},{TheYear} ");
            Console.WriteLine($"Today’s date:{TheDay}/{TheMonth}/{TheYear} ");
            Console.WriteLine($"Today’s date:{TheDay}-{TheMonth}-{TheYear} ");
            Console.WriteLine("=================================");
            /*12-	 What is the output of the following C# code?

            DateTime date = new DateTime(2024, 6, 14); Console.WriteLine($"The event is on {date:MM/dd/yyyy}");

            
            c)	 The event is on 06/14/2024*/
           

           // c)	 The event is on 06/14/2024 (Correct Choise)
            Console.WriteLine("=================================");
            /*13-	Which of the following statements is correct about the C#.NET code snippet given below?

                int d; 
                d = Convert.ToInt32( !(30 < 20) );*/


            //f)	A value 1 will be assigned to d. (Correct Choise)
            Console.WriteLine("=================================");

            /*14-	Which of the following is the correct output for the C# code given below?

                Console.WriteLine(13 / 2 + " " + 13 % 2); 

                a)	6.5 1*/
            Console.WriteLine("=================================");
            /*15-What will be the output of the C# code given below?

                int num = 1, z = 5;

                if (!(num <= 0))
                Console.WriteLine( ++num + z++ + " " + ++z ); 
                else
                Console.WriteLine( --num + z-- + " " + --z ); 
                    d)	7 7*/








        }
}
}
