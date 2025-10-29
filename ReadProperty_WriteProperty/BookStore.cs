using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadProperty_WriteProperty
{
    internal class BookStore
    {
        private string bookName;
        private long bookId;

        public BookStore(string name, int value)
        {
            bookName = name;
            bookId = value;
        }
        public string BookName { get
            {
                return bookName;
            } }
        public long BookId { 
            get { 
                return bookId; 
            } 
        }


        static void Main(string[] args)
        {
            BookStore bs = new BookStore("C# book",1214);
            Console.WriteLine(bs.BookName);
            Console.WriteLine(bs.BookId);


            Student s = new Student();
            s.Password = "123456";
            s.Display();
            //Console.WriteLine("Password is: " + s.Password);

           



        }
    }
}
