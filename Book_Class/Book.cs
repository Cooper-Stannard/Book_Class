using System;

public class Book
{
    private string title = "", contents = "";
    private double value = 0;
    private int totalPages = 0;

    public Book(string title, string contents)
    {
        this.title = title;
        this.contents = contents;
        BookWriter(); //Calls bookwriter to calculate the pages and value
    }

    public string getTitle()
    {
        return title;
    }

    public string getContents()
    {
        return contents;
    }

    public double getValue()
    {
        return value;
    }

    public int getPages()
    {
        return totalPages;
    }

    public void print()
    {
        // Print the book's information
        Console.WriteLine(
            $"Title: {title}" +
            $"\nBody: {contents}" +
            $"\nValue: ${value}" +
            $"\nPages: {totalPages}");
    }

    private void BookWriter()
    {
        string tempBook = title + contents;
        int len = tempBook.Replace(" ", "").Length; // Remove spaces from the book and count the characters

        value = len * .5; // Multiplies the character count by the price

        if (len % 5 != 0) // Check if the text can fit evenly on a page
            totalPages = (len / 5) + 2; // If not, add an extra page
        else
            totalPages = (len / 5) + 1;
    }

    public void encrypt(int key) 
    { 
        // Call the lock function to encrypt the title and contents
        title = Lock(title, key);
        contents = Lock(contents, key);
    }

    private string Lock(string input, int key)
    {
        input = input.ToUpper(); // Converts the input to uppercase
        string encryptedString = "";

        foreach (char c in input)
        {
            if (char.IsLetter(c)) // Only perform encryption if the char is a letter
            {
                char encryptedChar = (char)(((c - 'A' + key) % 26) + 'A'); // Applies the key and makes the character wrap if necessary
                encryptedString += encryptedChar;
            }
            else
            {
                encryptedString += c;
            }
        }

        return encryptedString;
    }
}