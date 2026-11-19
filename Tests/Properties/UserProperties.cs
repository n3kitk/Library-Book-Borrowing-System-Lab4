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
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public Property BorrowBook_and_ReturnBook_restores_state(User user, Book book)
        {
            var repo = new InMemoryLibraryRepository();
            repo.AddUser(user);
            repo.AddBook(book);
            var service = new LibraryService(repo);

            bool applicable = book.AvailableCopies > 0;
            bool ok = true;

            if (applicable)
            {
                int initialAvailable = book.AvailableCopies;
                int initialBorrowedCount = user.BorrowedIsbns.Count;

                service.BorrowBook(user.Id, book.Isbn);
                service.ReturnBook(user.Id, book.Isbn);

                ok = book.AvailableCopies == initialAvailable &&
                     user.BorrowedIsbns.Count == initialBorrowedCount &&
                     !user.BorrowedIsbns.Contains(book.Isbn);
            }

            return ok.When(applicable);
        }

        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Saving_same_user_twice_is_idempotent(User user)
        {
            var repo = new InMemoryLibraryRepository();

            repo.SaveUser(user);
            var firstRead = repo.GetUser(user.Id);

            repo.SaveUser(user);
            var secondRead = repo.GetUser(user.Id);

            secondRead.Id.Should().Be(firstRead.Id);
            secondRead.Name.Should().Be(firstRead.Name);
            secondRead.BorrowedIsbns.Should().BeEquivalentTo(firstRead.BorrowedIsbns);
        }
    }
}