namespace HomeTask122
{
    class Program
    {
        static int CompareByTitle(Book b1, Book b2)
        { 
            return string.Compare(b1.Title, b2.Title); 
        }
        static int CompareByAuthor(Book b1, Book b2)
        { 
            return string.Compare(b1.Author, b2.Author); 
        }
        static int CompareByPublisher(Book b1, Book b2)
        { 
            return string.Compare(b1.Publisher, b2.Publisher); 
        }

        static void Main(string[] args)
        {
            List<Book> initialBooks = new List<Book>
            {
                new Book("Преступление и наказание", "Ф. М. Достоевский", "Эксмо"),
                new Book("Мастер и Маргарита", "М. А. Булгаков", "АСТ"),
                new Book("Война и мир", "Л. Н. Толстой", "Азбука")
            };

            BookContainer library = new BookContainer(initialBooks);

            Console.WriteLine("Сортировка по названию");
            library.SortBooks(CompareByTitle);
            library.PrintBooks();

            Console.WriteLine("\nСортировка по автору");
            library.SortBooks(CompareByAuthor);
            library.PrintBooks();

            Console.WriteLine("\nСортировка по издательству");
            library.SortBooks(CompareByPublisher);
            library.PrintBooks();

            Console.ReadKey();
        }
    }
}