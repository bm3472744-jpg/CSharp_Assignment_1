using System;

class Program
{
    static void Main()
    {
        // Question 1
        int pages = 464;

        if (pages > 300)
            Console.WriteLine("Long Book");
        else
            Console.WriteLine("Short Book");

        // Question 2
        bool isAvailable = true;

        if (pages > 300 && isAvailable)
            Console.WriteLine("You can borrow this book");

        // Question 3
        string title = "Refactoring";

        switch (title)
        {
            case "Clean Code":
                Console.WriteLine("Great choice!");
                break;

            case "Refactoring":
                Console.WriteLine("Nice pick!");
                break;

            default:
                Console.WriteLine("Never heard of it");
                break;
        }

        // Question 4
        string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
        Console.WriteLine(sizeLabel);

        // Shared books array
        string[] books =
        {
            "Clean Code",
            "The Pragmatic Programmer",
            "Refactoring"
        };

        // Question 5
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + books[i]);
        }

        // Question 6
        int index = 0;

        while (index < books.Length)
        {
            Console.WriteLine(books[index]);
            index++;
        }

        // Question 7
        int count = 0;

        do
        {
            Console.WriteLine("Checking book...");
            count++;
        }
        while (count < 3);

        // Question 8
        foreach (string book in books)
        {
            Console.WriteLine(book);
        }

        // Question 9
        foreach (string book in books)
        {
            if (book == "Refactoring")
                break;

            Console.WriteLine(book);
        }

        // Question 10
        foreach (string book in books)
        {
            if (book == "The Pragmatic Programmer")
                continue;

            Console.WriteLine(book);
        }

        // Question 11
        PrintFirstBook(books);
    }

    static void PrintFirstBook(string[] books)
    {
        if (books.Length == 0)
            return;

        Console.WriteLine(books[0]);
    }
}
