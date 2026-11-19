using FsCheck;
using FsCheck.Fluent;
using Library_Book_Borrowing_System.Domain;

namespace Library_Book_Borrowing_System.Tests.Arbitraries
{
    public static class LibraryArbitraries
    {
        public static Arbitrary<string> Isbn()
        {
            var isbn10 = Gen.ArrayOf(Gen.Choose(0, 9), 10)
                .Select(digits => string.Concat(digits));

            var isbn13 = Gen.ArrayOf(Gen.Choose(0, 9), 13)
                .Select(digits => string.Concat(digits));

            return Gen.OneOf(isbn10, isbn13).ToArbitrary();
        }
        private static Gen<string> Title()
        {
            return Gen.Elements(
                "Clean Code",
                "The Pragmatic Programmer",
                "Design Patterns",
                "C# in Depth",
                "Refactoring"
            );
        }
        private static Gen<string> UserName()
        {
            return Gen.Elements(
                "Олена Коваль",
                "Максим Ткаченко",
                "Ірина Бондар",
                "Андрій Шевчук",
                "Марія Савченко"
            );
        }
        private static Gen<int> ValidCopies()
        {
            return Gen.OneOf(
                Gen.Constant(1),
                Gen.Choose(1, 10)
            );
        }
        public static Arbitrary<Book> Book()
        {
            var bookGen =
                from isbn in Isbn().Generator
                from title in Title()
                from copies in ValidCopies()
                select new Book(isbn, title, copies);

            return bookGen.ToArbitrary();
        }
        public static Arbitrary<User> User()
        {
            var userGen = UserName()
                .Select(name => new User(name));

            return userGen.ToArbitrary();
        }
    }
}