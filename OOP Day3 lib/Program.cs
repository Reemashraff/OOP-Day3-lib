namespace OOP_Day3_lib
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EBook ebook = new EBook();
            ebook.Title = "Learn C#";
            ebook.Author = "Ali";
            ebook.ISBN = "52";
            ebook.FileSize = 25.5;

            PrintedBook pbook = new PrintedBook();
            pbook.Title = "OOP ";
            pbook.Author = "Reem";
            pbook.ISBN = "0222";
            pbook.PageCount = 10;

            ebook.ShowEBook();
            pbook.ShowPrintedBook();

        }
    }
}
