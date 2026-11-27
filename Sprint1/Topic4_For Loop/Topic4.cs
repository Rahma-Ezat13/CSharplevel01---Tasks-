using System;
using System.Collections.Generic;
using System.Text;

namespace Level01_Tasks.Topic4_For_Loop
{
    internal class Topic4
    {
        public static void Run()
        {
            // Q1  Display the first 10 natural numbers.
            #region Q1 

            Console.WriteLine("--Q1-----------------");

            int x = 1;
            do
            {
                Console.WriteLine(x++);

            }
            while (x <= 10);

            Console.WriteLine("\n");

            #endregion

            // Q2  Find the sum of the first 10 natural numbers.
            #region Q2

            Console.WriteLine("--Q2-----------------");

            int number = 1;
            int sum = 0;

            do
            {
                sum = sum + number;
                number++;
            }
            while (number <= 10);

            Console.WriteLine($"their sum = {sum}");

            Console.WriteLine("\n");

            #endregion

            //Q3  Display the first n natural numbers and their sum
            #region Q3 

                        Console.WriteLine("--Q3----------------");

            Console.WriteLine("Enter n:");
            string n = Console.ReadLine();
            int nD = int.Parse(n);
            Console.WriteLine("\n");
            Console.WriteLine("The sum for the first (n) natural you just entered : ");
            int thesum = 0;

            for (int i = 1; i <= nD; i++)
            {
                Console.WriteLine(i);
                thesum= thesum + i;
            }

            Console.WriteLine($"Their Sum is = {thesum} ");

            Console.WriteLine("\n");





            #endregion

            //Q4  Read 10 numbers and calculate their sum and average.  //important
            #region Q4 

                        Console.WriteLine("--Q4----------------");

            Console.WriteLine("Enter 10 Numbers to calculate thier sum and average ");
            int sumN = 0;

            for (int i = 1; i <= 10; i++)
            { 
                Console.WriteLine("Enter number :");
                string num = Console.ReadLine();
                int numi = int.Parse(num);

                sumN = sumN + numi;
            }

            // average = sum/n
            double average = sumN / 10.0; 

            Console.WriteLine($"Sum = " + sumN);
            Console.WriteLine($"Average = " + average);


            Console.WriteLine("\n");

            #endregion

            //Q5 Display the cubes of integers from 1 through a supplied limit.  //important 
            #region Q5

                   Console.WriteLine("--Q5----------------");

            Console.WriteLine("Enter limit: ");
            string limit= Console.ReadLine();
            int limitint = int.Parse(limit);
            Console.WriteLine("\n");
            Console.WriteLine("The cubes of integers from 1 to the limit you just entered is : ");

            for (int i = 1; i <= limitint; i++)
            {
                Console.WriteLine(i * i * i);
            }


            Console.WriteLine("\n");


            #endregion



            //Continue solving the tasks       

            Console.WriteLine("---------------------------Continue solving the tasks--------------------------");
            Console.WriteLine("\n");


            //Q6 Display the multiplication table of a supplied integer.
            #region Q6 

            Console.WriteLine("--Q6---------------");

            Console.WriteLine("Enter a number :");
            int X = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{X}*{i} = {X*i}");
            }

            Console.WriteLine("\n");

            #endregion


            //Q7 Display multiplication tables from 1 through n vertically.                     // ***
            #region Q7 

                        Console.WriteLine("--Q7-------------");

            Console.WriteLine("Enter n:");
            int intn = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= intn; i++)                                  // i       //1 until n 
            {
                Console.WriteLine($"Table of  {i}");

                for (int j = 1; j <= 10; j++)                               // j       // 1 to 10 
                {
                    Console.WriteLine($"{ i } x { j } =  { i * j} ");
                }

                Console.WriteLine();
            }

            Console.WriteLine("\n");

            #endregion


            //Q8 Display the first n odd natural numbers and their sum.                         // ***
            #region Q8 

                              Console.WriteLine("--Q8------------");

            Console.WriteLine("Enter n:");
            int N = Convert.ToInt32(Console.ReadLine());

            int sumnumber = 0;
            int odd = 1;

            for (int i = 1; i <= N; i++)
            {
                Console.WriteLine($"{odd}");

                sumnumber += odd;

                odd += 2;
            }

            Console.WriteLine($" Sum = {sumnumber} ");


            Console.WriteLine("\n");

            #endregion


            //Q9 Print a right-angle triangle made of asterisks.                         
            #region Q9

            Console.WriteLine("--Q9-----------");

            Console.WriteLine("Enter number :");
            int R = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= R; i++)                           //i   lines number 
            {
                for (int j = 1; j <= i; j++)                      // j   *number 
                {
                    Console.Write(" * ");
                }

                Console.WriteLine();
            }

            Console.WriteLine("\n");

            #endregion


            //Q10 Print a right-angle triangle whose rows contain 1, 12, 123, and so on.
            #region Q10

            Console.WriteLine("--Q10-------------");

            Console.WriteLine("Enter number of :");
            int d = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= d; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j);
                }

                Console.WriteLine();
            }

            Console.WriteLine("\n");

            #endregion
























        }
    }
}
