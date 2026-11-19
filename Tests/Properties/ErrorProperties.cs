using FluentAssertions;
using FsCheck.Xunit;
using Library_Book_Borrowing_System.Domain;
using Library_Book_Borrowing_System.Tests.Arbitraries;

namespace Library_Book_Borrowing_System.Tests.Properties
{
    public class ErrorProperties
    {
        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Borrow_without_available_copies_throws(Book book)
        {
            for (int i = 0; i < book.TotalCopies; i++)
            {
                book.Borrow();
            }

            Action act = () => book.Borrow();

            act.Should().Throw<InvalidOperationException>();
        }

        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void Return_when_all_copies_available_throws(Book book)
        {
            Action act = () => book.Return();

            act.Should().Throw<InvalidOperationException>();
        }

        [Property(Arbitrary = new[] { typeof(LibraryArbitraries) })]
        public void ReturnBook_when_not_borrowed_by_user_throws(User user, Book book)
        {
            var repo = new InMemoryLibraryRepository();
            repo.AddUser(user);
            repo.AddBook(book);
            var service = new LibraryService(repo);

            Action act = () => service.ReturnBook(user.Id, book.Isbn);

            act.Should().Throw<InvalidOperationException>();
        }
    }
}