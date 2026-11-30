using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace challenge_3
{
    public class Book
    {
        public string title;
        public int noofauthors;
        public string[] authors = new string[4];
        public string publisher;
        public double ISBN;
        public double price;
        public int stock;
        public string year;

        public Book()
        {
            title = "";
            publisher = "";
            ISBN = 0;
            price = 0;
            stock = 0;
            year = "";
        }
        public Book(string title, int noofauthors, string[] author, string publisher, double ISBN, double price, int stock, string year)
        {
            this.title = title;
            this.noofauthors = noofauthors;
            this.authors = author;
            this.publisher = publisher;
            this.ISBN = ISBN;
            this.stock = stock;
            this.price = price;
            this.year = year;
        }
        public void ShowBook()
        {
            Console.WriteLine("\n----- BOOK INFORMATION -----");
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Authors: ");
            for (int i = 0; i < noofauthors; i++)
            {
                Console.WriteLine(authors[i]);
            }
            Console.WriteLine("Publisher: " + publisher);
            Console.WriteLine("ISBN: " + ISBN);
            Console.WriteLine("Price: " + price);
            Console.WriteLine("Stock: " + stock);
            Console.WriteLine("Publication Year: " + year);
            Console.WriteLine("----------------------------");
        }
        public void updatestock(int stock)
        {
            this.stock = stock;
        }


    }
    public class Member
    {
        public string name;
        public int memberID;
        public List<Book> books = new List<Book>();
        public int noofbooksbought;
        public double moneyinbank;
        public double moneyspent;
        public List<double> lastTenBookPrices = new List<double>();
        public Member(string name, int memberID)
        {
            this.name = name;
            this.memberID = memberID;
            noofbooksbought = 0;
            moneyinbank = 0;
            moneyspent = 0;
        }
        public void ShowMember()
        {
            Console.WriteLine("\n----- MEMBER INFORMATION -----");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Member ID: " + memberID);
            Console.WriteLine("Books Purchased: " + noofbooksbought);
            Console.WriteLine("Amount Spent in Current Cycle: " + moneyspent);
            Console.WriteLine("Books Bought: ");
            foreach (Book book in books)
            {
                Console.WriteLine(book);
            }
            Console.WriteLine("------------------------------"); }


    }
    internal class Program
    {
        static List<Member> members = new List<Member>();
        static List<Book> books = new List<Book>();
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n========== BOOKSTORE MENU ==========");
                Console.WriteLine("1. Add a Book");
                Console.WriteLine("2. Search Book by Title");
                Console.WriteLine("3. Search Book by ISBN");
                Console.WriteLine("4. Update Book Stock");
                Console.WriteLine("5. Add a Member");
                Console.WriteLine("6. Search Member by Name or ID");
                Console.WriteLine("7. Update Member Information");
                Console.WriteLine("8. Purchase a Book");
                Console.WriteLine("9. Display Sales and Membership Stats");
                Console.WriteLine("10. Exit");
                Console.Write("Enter your choice: ");
                int option = int.Parse(Console.ReadLine());
                if (option == 1)
                {
                    addbook();
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();

                }
                else if (option == 2)
                {
                    searchbookbytitle();
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else if (option == 3)
                {
                    searchbookbyisbn();
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else if (option == 4)
                {
                    addstock();
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else if (option == 5)
                {
                    AddMember();
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else if (option == 6)
                {
                    displaymember();
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else if (option == 7)
                {
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else if (option == 8)
                {
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else if (option == 9)
                {
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else if (option == 10)
                {
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("invalid option choosed ");
                    Console.WriteLine("Enter any key to continue ");
                    Console.ReadKey();
                }
            }
        }
        static void addbook()
        {
            Console.Write("Enter book title: ");
            string title = Console.ReadLine();
            Console.Write("Enter number of authors (1-4): ");
            int n = int.Parse(Console.ReadLine());
            string[] authors = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Enter author " + (i + 1) + ": ");
                authors[i] = Console.ReadLine();
            }
            Console.Write("Enter publisher: ");
            string publisher = Console.ReadLine();
            Console.Write("Enter ISBN: ");
            double ISBN = double.Parse(Console.ReadLine());
            Console.Write("Enter price: ");
            double price = double.Parse(Console.ReadLine());
            Console.Write("Enter stock quantity: ");
            int stock = int.Parse(Console.ReadLine());
            Console.Write("Enter publication year: ");
            string year = Console.ReadLine();
            Book book1 = new Book(title, n, authors, publisher, ISBN, price, stock, year);
            books.Add(book1);
        }
        static void searchbookbyisbn()
        {
            Console.WriteLine("Enter the isbn for a book to find ");
            double isbn = double.Parse(Console.ReadLine());
            bool bookfound = false;
            foreach (Book book in books)
            {
                if (isbn == book.ISBN)
                {
                    book.ShowBook();
                    bookfound = true;
                }

            }
            if (!bookfound)
            {
                Console.WriteLine("NO book found for this isbn");
            }
        }
        static void searchbookbytitle()
        {
            Console.WriteLine("Enter the title for a book to find ");
            string title = Console.ReadLine();
            bool bookfound = false;
            foreach (Book book in books)
            {
                if (title == book.title)
                {
                    book.ShowBook();
                    bookfound = true;
                }

            }
            if (!bookfound)
            {
                Console.WriteLine("NO book found for this title");
            }
        }
        static void addstock()
        {
            Console.WriteLine("Enter the isbn for a book to find ");
            double isbn = double.Parse(Console.ReadLine());
            bool bookfound = false;
            Book toupdate = null;
            foreach (Book book in books)
            {
                if (isbn == book.ISBN)
                {
                    toupdate = book;
                    bookfound = true;
                }

            }
            if (bookfound)
            {
                Console.WriteLine("Enter the stock for a book to update ");
                int stock = int.Parse(Console.ReadLine());
                toupdate.updatestock(stock);
                Console.WriteLine("Stock updated successfully");
            }
            else
            {
                Console.WriteLine("NO book found for this isbn");
            }
        }
        static void AddMember()
        {
            Console.Write("Enter member name: ");
            string name = Console.ReadLine();
            Console.Write("Enter member ID: ");
            int memberID = int.Parse(Console.ReadLine());
            bool memberexists = false;
            foreach (Member member in members)
            {
                if (memberID == member.memberID)
                {
                    memberexists = true;
                }
            }
            if (memberexists)
            {
                Console.WriteLine("Member ID already exists!");
                return;
            }
            Member m = new Member(name, memberID);
            members.Add(m);
            Console.WriteLine("Member added successfully!");
            Console.WriteLine("Yearly membership fee: $10");
        }
        static void displaymember()
        {
            Console.WriteLine("Enter the member name to find info :");
            string n = Console.ReadLine();
            bool found = false;
            foreach (Member member in members)
            {
                if (member.name == n)
                {
                    member.ShowMember();
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("No member found with this name");
            }
        }
        static void searchmember()
        {
            while (true)
            {
                Console.WriteLine("1- search by name ");
                Console.WriteLine("2- search by ID ");
                Console.WriteLine("3- exit  ");
                Console.WriteLine("Enter your option  ");
                int choice  = int .Parse(Console.ReadLine());
                if (choice == 1 )
                {

                }
                else if (choice == 1)
                {

                }
                else
                {
                    Console.WriteLine("invalid option ");
                }
            }
           
        }
    }
}
