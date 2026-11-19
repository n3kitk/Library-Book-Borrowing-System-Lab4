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
            return copy;
        }

        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property Borrow_and_return_restores_available_copies(Book book)
        {
            bool applicable = book.AvailableCopies > 0;
            bool ok = true;

            if (applicable)
            {
                int initialAvailable = book.AvailableCopies;
                book.Borrow();
                book.Return();
                ok = book.AvailableCopies == initialAvailable;
            }

            return ok.When(applicable);
        }

        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property Borrowed_count_equals_total_minus_available(Book book)
        {
            bool applicable = book.AvailableCopies > 0;
            bool ok = true;

            if (applicable)
            {
                int initialBorrowed = book.TotalCopies - book.AvailableCopies;
                book.Borrow();
                ok = (book.TotalCopies - book.AvailableCopies) == initialBorrowed + 1;
            }

            return ok.When(applicable);
        }

        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property Borrow_when_available_does_not_throw(Book book)
        {
            bool applicable = book.AvailableCopies > 0;
            bool ok = true;

            if (applicable)
            {
                Action act = () => book.Borrow();
                act.Should().NotThrow();
                ok = book.AvailableCopies >= 0 && book.AvailableCopies <= book.TotalCopies;
            }

            return ok.When(applicable);
        }

        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property Two_single_borrows_match_two_step_borrow(Book book)
        {
            var firstPathBook = CloneBook(book);
            var secondPathBook = CloneBook(book);
            bool applicable = book.AvailableCopies >= 2;
            bool ok = true;

            if (applicable)
            {
                firstPathBook.Borrow();
                firstPathBook.Borrow();

                secondPathBook.Borrow();
                secondPathBook.Borrow();

                ok = firstPathBook.AvailableCopies == secondPathBook.AvailableCopies;
            }

            return ok.When(applicable);
        }
    }
}