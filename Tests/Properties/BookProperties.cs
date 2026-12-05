using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class BookProperties
    {
        private static Book CloneBook(Book source)
        {
            var copy = new Book(source.Isbn, source.Title, source.TotalCopies);
            int borrowedCount = source.TotalCopies - source.AvailableCopies;

            for (int i = 0; i < borrowedCount; i++)
            {
                copy.Borrow();
            }

            copy.AvailableCopies.Should().Be(source.AvailableCopies);
            return copy;
        }

        // P1 Туди й назад
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public Property Borrow_and_return_restores_available_copies(Book book)
        {
            bool applicable = book.AvailableCopies > 0;
            bool ok = true;

            if (applicable)
            {
                int initialAvailable = book.AvailableCopies;

                book.Borrow();
                book.AvailableCopies.Should().BeLessThan(initialAvailable);

                book.Return();

                ok = book.AvailableCopies == initialAvailable;
            }

            return ok.When(applicable);
        }
        // P7  Легко перевірити: усі доступні примірники можна видати
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public Property Borrowing_all_available_copies_leaves_zero(Book book)
        {
            bool applicable = book.AvailableCopies > 0;
            bool ok = true;

            if (applicable)
            {
                int initialAvailable = book.AvailableCopies;

                for (int i = 0; i < initialAvailable; i++)
                {
                    book.Borrow();
                }

                ok = book.AvailableCopies == 0;
            }

            return ok.When(applicable);
        }
        // P8 Без винятків: повернення за наявності виданих примірників
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public Property Return_when_borrowed_does_not_throw(Book book)
        {
            bool applicable = book.AvailableCopies < book.TotalCopies;
            bool ok = true;

            if (applicable)
            {
                int initialAvailable = book.AvailableCopies;
                Action act = () => book.Return();
                act.Should().NotThrow();

                ok = book.AvailableCopies > initialAvailable &&
                     book.AvailableCopies <= book.TotalCopies;
            }

            return ok.When(applicable);
        }
        // P4  Різні шляхи: Borrow та Return 
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public Property Different_paths_leave_same_available_copies(Book book)
        {
            bool applicable = book.AvailableCopies > 0 &&
            book.AvailableCopies < book.TotalCopies;
            bool ok = true;

            if (applicable)
            {
                var firstPathBook = CloneBook(book);
                var secondPathBook = CloneBook(book);

                firstPathBook.Borrow();
                secondPathBook.Return();
                secondPathBook.Borrow();
                secondPathBook.Borrow();

                ok = firstPathBook.AvailableCopies == secondPathBook.AvailableCopies;
            }

            return ok.When(applicable);
        }
    }
}
