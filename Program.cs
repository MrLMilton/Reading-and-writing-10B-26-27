using System.IO;
namespace Reading_and_writing_10B_26_27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StreamWriter fileToRead = new StreamWriter("C:/Users/langb/Documents/Test File.txt",true);//True makes it append instead of overwriting
            fileToRead.WriteLine("this is text from the program");
            for(int i=0; i<5; i++)
            {
                fileToRead.WriteLine(Console.ReadLine());
            }
            fileToRead.Close();

            StreamReader fileToReadAgain = new StreamReader("C:/Users/langb/Documents/Test File.txt");
            Console.WriteLine(fileToReadAgain.ReadToEnd());

        }
    }
}
