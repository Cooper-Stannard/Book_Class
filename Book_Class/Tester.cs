using System;

class Prog
{
    public static void Main()
    {
        Book B = new Book("Very nice book", "This is a testing book.");
        B.print();
        B.encrypt(2);
        B.print();
    }
}