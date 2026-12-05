using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class UserProperties
    {
        // P1 Туди й назад
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public Property BorrowBook_and_ReturnBook_restores_state(
            User user, Book book, Book otherBook)
        {
            bool applicable = book.AvailableCopies > 0 &&
            book.Isbn != otherBook.Isbn;
            bool ok = true;

            if (applicable)
            {
                var repo = new InMemoryLibraryRepository();
                var other = new Book(otherBook.Isbn, otherBook.Title, otherBook.TotalCopies);

                repo.AddUser(user);
                repo.AddBook(book);
                repo.AddBook(other);

                var service = new LibraryService(repo);
                service.BorrowBook(user.Id, other.Isbn);
                user.BorrowedIsbns.Should().Contain(other.Isbn);

                string[] initialBorrowed = user.BorrowedIsbns.ToArray();
                int initialAvailable = book.AvailableCopies;
                service.BorrowBook(user.Id, book.Isbn);

                book.AvailableCopies.Should().BeLessThan(initialAvailable);
                user.BorrowedIsbns.Should().Contain(book.Isbn);
                user.BorrowedIsbns.Count.Should().Be(initialBorrowed.Length + 1);
                service.ReturnBook(user.Id, book.Isbn);

                ok = repo.GetBook(book.Isbn).AvailableCopies == initialAvailable &&
                repo.GetUser(user.Id).BorrowedIsbns.SequenceEqual(initialBorrowed);
            }

            return ok.When(applicable);
        }

        // P3 Ідемпотентність
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public void Saving_same_user_twice_is_idempotent(User user, Book book)
        {
            var repo = new InMemoryLibraryRepository();
            var fullBook = new Book(book.Isbn, book.Title, book.TotalCopies);

            fullBook.Borrow();
            repo.AddBook(fullBook);
            user.BorrowedIsbns.Add(fullBook.Isbn);

            repo.SaveUser(user);
            var firstRead = repo.GetUser(user.Id);
            firstRead.BorrowedIsbns.Should().Equal(fullBook.Isbn);

            Guid firstId = firstRead.Id;
            string firstName = firstRead.Name;
            string[] firstBorrowed = firstRead.BorrowedIsbns.ToArray();

            repo.SaveUser(user);
            var secondRead = repo.GetUser(user.Id);
            secondRead.Id.Should().Be(firstId);
            secondRead.Name.Should().Be(firstName);
            secondRead.BorrowedIsbns.Should().Equal(firstBorrowed);
        }
    }
}
