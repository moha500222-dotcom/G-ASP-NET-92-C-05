using System;

class Program
{
    static void Main(string[] args)
    {
        Book myBook = new Book();

        // 1 & 2. Access Modifiers Test (private & internal)
        Console.WriteLine("--- Question 1 & 2 ---");
        // myBook.password = "123"; // خطأ (Compile-time error) لأن الـ password دي private ومش هينفع تتشاف بره الكلاس.
        // Console.WriteLine(myBook.copiesInStock); // بتشتغل لو إحنا جوه نفس الـ Assembly، لكن الـ private مستحيل.
        Console.WriteLine();

        // 3. Public field
        Console.WriteLine("--- Question 3 ---");
        myBook.Title = "Clean Code";
        Console.WriteLine("Book Title: " + myBook.Title);
        Console.WriteLine();

        // 4. Enum Assignment
        Console.WriteLine("--- Question 4 ---");
        myBook.BookGenre = Genre.Science;
        Console.WriteLine("Book Genre: " + myBook.BookGenre);
        Console.WriteLine();

        // 5. Casting Enum to Int (Underlying value)
        Console.WriteLine("--- Question 5 ---");
        Console.WriteLine("Fiction int value: " + (int)Genre.Fiction);
        Console.WriteLine("NonFiction int value: " + (int)Genre.NonFiction);
        Console.WriteLine("Science int value: " + (int)Genre.Science);
        Console.WriteLine();

        // 6. Casting int to Enum
        Console.WriteLine("--- Question 6 ---");
        int genreNumber = 1;
        Genre convertedGenre = (Genre)genreNumber;
        Console.WriteLine("Genre from number 1: " + convertedGenre);
        Console.WriteLine();

        // 7. Enum to String
        Console.WriteLine("--- Question 7 ---");
        Genre genre = Genre.Fiction;
        string genreString = genre.ToString();
        Console.WriteLine("Genre as string: " + genreString);
        Console.WriteLine();

        // 8. String to Enum using Enum.Parse
        Console.WriteLine("--- Question 8 ---");
        string genreText = "Science";
        Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
        Console.WriteLine("Parsed Genre: " + parsedGenre);
        Console.WriteLine();

        // 9. Using Enum.TryParse for invalid value
        Console.WriteLine("--- Question 9 ---");
        string invalidGenreText = "Mystery";
        if (Enum.TryParse(invalidGenreText, out Genre resultGenre))
        {
            Console.WriteLine("Parsed successfully: " + resultGenre);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}

// تعريف الـ Enum مطلوب في الشيت
enum Genre
{
    Fiction,     // 0
    NonFiction,  // 1
    Science      // 2
}

// كلاس Book بالتعديلات المطلوبة
class Book
{
    private string password = "secret"; // السؤال الأول
    internal int copiesInStock = 5;     // السؤال الثاني
    public string Title;                // السؤال الثالث
    public Genre BookGenre;             // السؤال الرابع
}