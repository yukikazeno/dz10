namespace HomeTask122
{

    public delegate int BookComparisonDelegate(Book b1, Book b2);

    public class BookContainer
    {
        private List<Book> _books;

        public BookContainer(List<Book> books)
        {
            _books = books ?? new List<Book>();
        }

        public void SortBooks(BookComparisonDelegate compareMethod)
        {
            if (compareMethod == null)
                throw new ArgumentNullException(nameof(compareMethod));

            for (int i = 0; i < _books.Count - 1; i++)
            {
                for (int j = 0; j < _books.Count - i - 1; j++)
                {
                    if (compareMethod(_books[j], _books[j + 1]) > 0)
                    {
                        Book temp = _books[j];
                        _books[j] = _books[j + 1];
                        _books[j + 1] = temp;
                    }
                }
            }
        }

        public void PrintBooks()
        {
            foreach (Book book in _books)
            {
                Console.WriteLine(book);
            }
        }
    }
}