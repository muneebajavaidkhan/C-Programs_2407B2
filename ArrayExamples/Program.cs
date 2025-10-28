using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayExamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] count = new int[10];
            //int counter = 0;
            //for (int i = 0; i < count.Length; i++)
            //{
            //    count[i] = counter++;
            //    Console.WriteLine("Count: "+count[i]);//0//1
            //}

            //int[] number = new int[] { 1, 3, 5, 7, 9 };
            //Console.Write("\nTotal number of element in integer Array: ");
            //Console.Write(number.Length);
            //string[] animals = new string[] { "Dog", "Cat", "Rat" };
            //Console.Write("\nTotal number of element in string Array: ");
            //Console.Write(animals.Length);


            //Single Dimensional Array
            //string[] student = new string[] { "James", "Alex", "Fernando" };
            //for (int i = 0; i < student.Length; i++) { 

            //        Console.WriteLine("Students Names: "+student[i]);
            //}

            //***Multi Dimensional Array***
            //Rectangular Array
            //string[,] classroom = new string[3,4] {
            //{ "A101","A102","A103","A11"},
            //{ "A104","A105","A106","A12"},
            //{ "A107","A108","A109","A13"}

            //};

            //Console.WriteLine("classroom Seating Plan");
            //for (int i = 0; i < classroom.GetLength(0); i++) {//1<3 //t
            //    for (int j = 0; j < classroom.GetLength(1); j++) {//4<4//f
            //        Console.Write(classroom[i, j] + "\t"); //[1,0] = A101

            //    }
            //    Console.WriteLine();

            //}

            //***Jagged Array****
            string[][] companies = new string[3][];
            companies[0] = new string[] { "Intel", "AMD" };
            companies[1] = new string[] { "IBM", "Microsoft","Sun"};
            companies[2] = new string[] { "HP", "Canon", "Lexmark","Epson" };

            for(int i = 0; i < companies.GetLength(0); i++) //1<3
            {
                Console.Write("List of companies in group" + (i + 1) + ":\t");
                for(int j = 0; j < companies[i].Length; j++) //3
                {
                    Console.Write(companies[i][j] + ","); //[1][0]
                }
                Console.WriteLine();

            }




        }
    }
}
