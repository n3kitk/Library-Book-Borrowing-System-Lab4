using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class InvariantProperties
    {
        // P2 Інваріант: межі після кожної операції
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public Property Available_copies_always_within_bounds_after_operations(
            Book book, bool[] operations)
        {
            bool applicable = operations.Length > 0;
            bool ok = true;

            if (applicable)
            {
                ok = WithinBounds(book);

                foreach (bool doBorrow in operations)
                {
                    int before = book.AvailableCopies;
                    Action act;
                    bool allowed;

                    if (doBorrow)
                    {
                        act = book.Borrow;
                        allowed = before > 0;
                    }
                    else
                    {
                        act = book.Return;
                        allowed = before < book.TotalCopies;
                    }

                    CheckOperation(act, allowed);

                    if (!allowed)
                        book.AvailableCopies.Should().Be(before);
                    else if (doBorrow)
                        book.AvailableCopies.Should().BeLessThan(before);
                    else
                        book.AvailableCopies.Should().BeGreaterThan(before);

                    ok &= WithinBounds(book);
                }
            }

            return ok.When(applicable);
        }
        // P2 Інваріант: узгодженість доступних і виданих примірників
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public Property Catalog_books_always_satisfy_copy_invariant(
            Book[] books, User user, bool[] operations)
        {
            bool applicable = books.Length > 0 && operations.Length > 0;
            bool ok = true;

            if (applicable)
            {
                var repo = new InMemoryLibraryRepository();
                var isbns = new List<string>();
                repo.AddUser(user);

                foreach (var book in books)
                {
                    if (!isbns.Contains(book.Isbn))
                    {
                        repo.AddBook(new Book(book.Isbn, book.Title, book.TotalCopies));
                        isbns.Add(book.Isbn);
                    }
                }
                var service = new LibraryService(repo);

                for (int i = 0; i < operations.Length; i++)
                {
                    string isbn = isbns[i % isbns.Count];
                    var book = repo.GetBook(isbn);

                    int before = book.AvailableCopies;
                    int borrowedBefore = user.BorrowedIsbns.Count;

                    Action act;
                    bool allowed;

                    if (operations[i])
                    {
                        act = () => service.BorrowBook(user.Id, isbn);
                        allowed = before > 0;
                    }
                    else
                    {
                        act = () => service.ReturnBook(user.Id, isbn);
                        allowed = user.BorrowedIsbns.Contains(isbn);
                    }
                    CheckOperation(act, allowed);

                    if (!allowed)
                    {
                        book.AvailableCopies.Should().Be(before);
                        user.BorrowedIsbns.Count.Should().Be(borrowedBefore);
                    }

                    foreach (string catalogIsbn in isbns)
                    {
                        var catalogBook = repo.GetBook(catalogIsbn);
                        int borrowed = user.BorrowedIsbns.Count(
                            item => item == catalogIsbn);

                        ok &= WithinBounds(catalogBook);
                        ok &= catalogBook.AvailableCopies + borrowed
                              == catalogBook.TotalCopies;
                    }
                }
            }

            return ok.When(applicable);
        }
        private static void CheckOperation(Action act, bool allowed)
        {
            if (allowed)
                act.Should().NotThrow();
            else
                act.Should().Throw<InvalidOperationException>();
        }
        private static bool WithinBounds(Book book)
        {
            return book.AvailableCopies >= 0 &&
                   book.AvailableCopies <= book.TotalCopies;
        }
    }
}
