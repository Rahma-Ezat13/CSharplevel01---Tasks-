using System;
using System.Collections.Generic;
using System.Text;

namespace Level01_Tasks.Topic5_String
{
    internal class Topic5
    {
        public static void Run()
        {

            //Q1  Read a string and print it.
            #region Q1 

            Console.WriteLine("--Q1-----------------");

            Console.WriteLine("Enter a string : ");
            string text = Console.ReadLine();

            Console.WriteLine($"your text is : {text}");

            Console.WriteLine("\n");

            #endregion

            //Q2 Find a string's length without using a library length function.
            #region Q2

            Console.WriteLine("--Q2----------------");

            Console.WriteLine("Enter a string:");
            string letter = Console.ReadLine();

            int count = 0;

            foreach (char c in letter)
            {
                count++;
            }

            Console.WriteLine($"String length = {count} ");

            Console.WriteLine("\n");




            #endregion

            //Q3  Print the individual characters in a string.
            #region Q3 

            Console.WriteLine("--Q3----------------");


            Console.WriteLine("Enter a string:");
            string word = Console.ReadLine();

            //i [<] word.length not [<=] because index start from 0 & length start from 1 .

            for (int i = 0; i < word.Length; i++)
            {
                Console.WriteLine(word[i]);

            }

            Console.WriteLine("\n");

            #endregion

            //Q4 Print the characters of a string in reverse order.
            #region Q4 

            Console.WriteLine("--Q4----------------");

            Console.WriteLine("Enter a string:");
            string w = Console.ReadLine();

            for (int i = w.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(w[i]);
            }

            Console.WriteLine("\n");

            #endregion

            //Q5 Count the words in a string.    //important 
            #region Q5

            Console.WriteLine("--Q5----------------");

            Console.WriteLine("Enter a sentence :");
            string sentence = Console.ReadLine();

            int countS = 0;

            for (int i = 0; i < sentence.Length; i++)
            {
                if (sentence[i] != ' ' && (i == 0 || sentence[i - 1] == ' '))
                {
                    countS++;
                }
            }

            Console.WriteLine($"The Number of words =  {countS}");


            Console.WriteLine("\n");

            #endregion



            //Continue solving the tasks                 // VERY IMPORTANT TO CHECK //

            Console.WriteLine("---------------------------Continue solving the tasks-------------------------");
            Console.WriteLine("\n");


            //Q6 Compare two strings without string-library comparison functions. 
            #region Q6     

            Console.WriteLine("--Q6-------------");

            // without string-library comparison functions.
            // use length 


            Console.WriteLine("Enter first string:");
            string first = Console.ReadLine();

            Console.WriteLine("Enter second string:");
            string second = Console.ReadLine();

            bool equal = true;         //defualt 


            if (first.Length != second.Length)
            {
                equal = false;
            }
            else                              //length 1=2
            {

                for (int i = 0; i < first.Length; i++)
                {
                    if (first[i] != second[i])
                    {
                        equal = false;
                    }
                }

            }



            if (equal)      //equal=true
            {
                Console.WriteLine("Strings are equal");
            }
            else
            {
                Console.WriteLine("Strings are not equal");
            }



            Console.WriteLine("\n");

            #endregion


            //Q7 Count alphabetic characters, digits, and special characters in a string.
            #region Q7 

            Console.WriteLine("--Q7------------");

            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            int letters = 0;
            int digits = 0;
            int specialcharacters = 0;

            foreach (char c in input)                           // every letter from input put it in c 
                                                                // c carry one letter
            {

                if (char.IsLetter(c))
                {
                    letters++;
                }
                else if (char.IsDigit(c))
                {
                    digits++;
                }
                else
                {
                    specialcharacters++;
                }


            }

            Console.WriteLine($"Alphabetic characters: {letters}");
            Console.WriteLine($"Digits: {digits}");
            Console.WriteLine($"Special characters: {specialcharacters}");


            Console.WriteLine("\n");

            #endregion


            //Q8 Copy one string into another and report the number of copied characters.
            #region Q8 

            Console.WriteLine("--Q8--------------");


            Console.WriteLine("Enter a string:");                                        //str1
            string string1 = Console.ReadLine();

            string string2 = string1;

            Console.WriteLine($"Copied string ={string2} ");                              //str2
            Console.WriteLine("Number of copied characters = " + string2.Length);

            Console.WriteLine("\n");

            #endregion


            //Q9 Count vowels and consonants in a string.
            #region Q9

            Console.WriteLine("--Q9-----------");


            Console.Write("Enter a string: ");
            string str = Console.ReadLine();

            int vowels = 0;
            int consonants = 0;

            foreach (char c in str)
            {
                char lower = char.ToLower(c);                 //make every character small


                if (lower == 'a' || lower == 'e' || lower == 'i' ||
                    lower == 'o' || lower == 'u')
                {
                    vowels++;
                }
                else if (char.IsLetter(lower))
                {
                    consonants++;
                }


            }

            Console.WriteLine($"Vowels: {vowels}");
            Console.WriteLine($"Consonants: {consonants}");


            Console.WriteLine("\n");

            #endregion


            //Q10 Find the most frequently occurring character in a string.
            #region Q10

            Console.WriteLine("--Q10----------");


            Console.WriteLine("Enter a string:");
            string stringx = Console.ReadLine();

            char maxChar = str[0];                             //char
            int maxCount = 0;                                //count

            for (int i = 0; i < stringx.Length; i++)
            {
                int countn = 0;


                for (int j = 0; j < stringx.Length; j++)
                {
                    if (stringx[i] == stringx[j])
                    {
                        countn++;
                    }
                }

                if (countn > maxCount)
                {
                    maxCount = countn;
                    maxChar = str[i];
                }
            }

            Console.WriteLine($"Most frequent character = {maxChar}");
            Console.WriteLine("Number of occurrences = " + maxCount);


            Console.WriteLine("\n");

            #endregion


















        }
    }
}
