using FluentAssertions;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class ErrorProperties
    {
        // P2 Інваріант: заборонена видача не змінює нульовий залишок
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public void Borrow_without_available_copies_throws(Book book)
        {
            int available = book.AvailableCopies;

            for (int i = 0; i < available; i++)
            {
                book.Borrow();
            }

            book.AvailableCopies.Should().Be(0);
            Action act = () => book.Borrow();

            var exception = act.Should().Throw<InvalidOperationException>().Which;
            exception.GetType().Should().Be(typeof(InvalidOperationException));
            exception.Message.Should().Be("No copies available");
            book.AvailableCopies.Should().Be(0);
        }

        // P2 Інваріант: зайве повернення не змінює повний залишок
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public void Return_when_all_copies_available_throws(Book book)
        {
            var fullBook = new Book(book.Isbn, book.Title, book.TotalCopies);
            Action act = () => fullBook.Return();

            var exception = act.Should().Throw<InvalidOperationException>().Which;
            exception.GetType().Should().Be(typeof(InvalidOperationException));
            exception.Message.Should().Be("All copies already returned");
            fullBook.AvailableCopies.Should().Be(fullBook.TotalCopies);
        }

        // P2 Інваріант: чужу книгу не можна повернути від свого імені
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) }, MaxTest = 200, MaxRejected = 3000)]
        public void ReturnBook_when_not_borrowed_by_user_throws(User user, Book book)
        {
            var repo = new InMemoryLibraryRepository();
            var otherUser = new User(user.Name);
            var fullBook = new Book(book.Isbn, book.Title, book.TotalCopies);

            repo.AddUser(user);
            repo.AddUser(otherUser);
            repo.AddBook(fullBook);

            var service = new LibraryService(repo);

            service.BorrowBook(otherUser.Id, fullBook.Isbn);
            int initialAvailable = fullBook.AvailableCopies;


            Action act = () => service.ReturnBook(user.Id, fullBook.Isbn);

            var exception = act.Should().Throw<InvalidOperationException>().Which;
            exception.GetType().Should().Be(typeof(InvalidOperationException));
            exception.Message.Should().Be("User did not borrow this book");

            fullBook.AvailableCopies.Should().Be(initialAvailable);
            user.BorrowedIsbns.Should().BeEmpty();
            otherUser.BorrowedIsbns.Should().Equal(fullBook.Isbn);
        }
    }
}
