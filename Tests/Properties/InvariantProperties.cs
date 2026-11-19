using FluentAssertions;
using FsCheck;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class InvariantProperties
    {
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Available_copies_always_within_bounds_after_operations(Book book, bool doBorrow)
        {
            if (doBorrow && book.AvailableCopies > 0)
            {
                book.Borrow();
            }
            else if (!doBorrow && book.AvailableCopies < book.TotalCopies)
            {
                book.Return();
            }

            book.AvailableCopies.Should().BeGreaterThanOrEqualTo(0);
            book.AvailableCopies.Should().BeLessThanOrEqualTo(book.TotalCopies);
        }

        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Catalog_books_always_satisfy_copy_invariant(Book[] books)
        {
            var repo = new InMemoryLibraryRepository();
            foreach (var b in books)
            {
                repo.SaveBook(b);
                b.AvailableCopies.Should().BeGreaterThanOrEqualTo(0);
                b.AvailableCopies.Should().BeLessThanOrEqualTo(b.TotalCopies);
            }
        }
    }
}