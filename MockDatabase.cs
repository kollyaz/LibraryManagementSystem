using LibraryManagementSystem.Models;

namespace LibraryManagementSystem;

internal static class MockDatabase
{
    internal static List<LibraryItem> LibraryItems =
    [
        new Book(1, "The Great Gatsby", "F. Scott Fitzgerald", "Fiction", "A1", 218),
        new Book(2, "To Kill a Mockingbird", "Harper Lee", "Fiction", "A2", 324),
        new Book(3, "1984", "George Orwell", "Dystopian", "A3", 328),
        new Book(4, "Pride and Prejudice", "Jane Austen", "Romance", "A4", 279),
        new Book(5, "The Catcher in the Rye", "J.D. Salinger", "Fiction", "A5", 214),

        new Magazine(1, "National Geographic", "National Geographic Partners", "B1", new DateTime(2024, 8, 1), 12),
        new Magazine(2, "Time", "Time USA, LLC", "B2", new DateTime(2024, 7, 15), 8),
        new Magazine(3, "The Economist", "The Economist Group", "B3", new DateTime(2024, 6, 10), 16),
        new Magazine(4, "Forbes", "Forbes Media", "B4", new DateTime(2024, 5, 20), 10),
        new Magazine(5, "Wired", "Condé Nast", "B5", new DateTime(2024, 4, 5), 15),

        new Newspaper(1, "The New York Times", "The New York Times Company", "C1", new DateTime(2024, 8, 18)),
        new Newspaper(2, "The Guardian", "Guardian Media Group", "C2", new DateTime(2024, 8, 17)),
        new Newspaper(3, "The Washington Post", "Nash Holdings", "C3", new DateTime(2024, 8, 16)),
        new Newspaper(4, "The Wall Street Journal", "Dow Jones & Company", "C4", new DateTime(2024, 8, 15)),
        new Newspaper(5, "USA Today", "Gannett", "C5", new DateTime(2024, 8, 14))
    ];
}