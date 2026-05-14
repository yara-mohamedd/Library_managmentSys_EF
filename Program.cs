using Dap.Data;
using Dap.Model;
using Microsoft.EntityFrameworkCore;
using practice.Model;

namespace Dap
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            while (true)
            {

                var context = new AppDbContext();
                Console.WriteLine("*** Please Enter Your Choice ***");
                Console.WriteLine("1- Add Author");
                Console.WriteLine("2- Add Book");
                Console.WriteLine("3- Show Books");
                Console.WriteLine("4- Update Book Price");
                Console.WriteLine("5- Delete Book");
                Console.WriteLine("6- Borrow Book");
                Console.WriteLine("7- Show Borrowed Books");
                Console.WriteLine("0- Exit ");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 0) break;

                switch (choice) {

                    case 1:
                        Console.WriteLine(" Please Enter Name of Author : ");
                        string NameAu = Console.ReadLine();

                        Console.WriteLine(" Please Enter Age of Author : ");
                        int AgeAU = int.Parse(Console.ReadLine());

                         context.Authors.Add( new Authors { Name = NameAu, Age = AgeAU });

                        context.SaveChanges();

                        Console.WriteLine("author added successfully ");

                        break;


                    case 2:

                        Console.WriteLine(" Please Enter Name of Book : ");
                        string title = Console.ReadLine();


                        Console.WriteLine(" Please Enter Price of Book : ");
                        int price = int.Parse(Console.ReadLine());


                        Console.Write(" Please Enter AuthorId: ");
                        int authorId = int.Parse(Console.ReadLine());

                        context.Books.Add(new books { Title = title, Price = price, AuthorId = authorId });

                        context.SaveChanges();

                        Console.WriteLine("Book added successfully ");
                        break ;

                    case 3:
                        var books = context.Books.ToList();
                        foreach (var bookk in books)
                        {
                            Console.WriteLine(bookk.Title);
                        }

                        break;

                    case 4:

                        Console.Write("Book Id: ");
                        var id = int.Parse(Console.ReadLine());

                        var book = context.Books.FirstOrDefault(b => b.Id == id);

                        if (book != null)
                        {
                            Console.Write("Please Enter New Price: ");
                            book.Price = int.Parse(Console.ReadLine());
                            context.SaveChanges();
                        }
                        break;

                    case 5:

                        Console.Write(" Please Enter Book Id: ");
                        var delId = int.Parse(Console.ReadLine());

                        var bookDel = context.Books.Find(delId);

                        if (bookDel != null) { 
                        context.Books.Remove(bookDel);
                            context.SaveChanges();
                        }
                        break;

                    case 6:
                        Console.Write("Member Id: ");
                        var mId = int.Parse(Console.ReadLine());

                        Console.Write("Book Id: ");
                        var bId = int.Parse(Console.ReadLine());

                        context.Borrowings.Add(new Borrowings
                        {
                            MemberId = mId,
                            BookId = bId,
                            BorrowDate = DateTime.Now
                        });

                        context.SaveChanges();
                        break;

                    case 7:
                        var borrowed = context.Borrowings
                        .Include(x => x.Book)
                        .Include(x => x.Member)
                        .Where(x => x.ReturnDate == null)
                        .ToList();

                        foreach (var item in borrowed)
                            Console.WriteLine($"{item.Member.FullName} borrowed {item.Book.Title}");
                        break;


                }

            }
        }
    }
}
