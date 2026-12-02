using System.IO;
namespace Reading_and_writing_10B_26_27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //StreamWriter fileToRead = new StreamWriter("C:/Users/langb/Documents/Test File.txt",true);//True makes it append instead of overwriting
            //fileToRead.WriteLine("this is text from the program");
            //for(int i=0; i<5; i++)
            //{
            //    fileToRead.WriteLine(Console.ReadLine());
            //}
            //fileToRead.Close();

            //StreamReader fileToReadAgain = new StreamReader("C:/Users/langb/Documents/Test File.txt");
            //Console.WriteLine(fileToReadAgain.ReadToEnd());
            //fileToReadAgain.Close();

            StreamReader GreenEggs = new StreamReader("C:/Users/langb/Documents/GreenEggsAndHam.txt");
            Console.WriteLine(GreenEggs.ReadToEnd());
            GreenEggs.Close();

            GreenEggs = new StreamReader("C:/Users/langb/Documents/GreenEggsAndHam.txt");

            int counter = 0;
            do 
            {
                Console.WriteLine(GreenEggs.ReadLine());
                counter++; 
            } 
            while (!GreenEggs.EndOfStream);
            Console.WriteLine(counter);

            GreenEggs.Close();
            GreenEggs = new StreamReader("C:/Users/langb/Documents/GreenEggsAndHam.txt");
            string[] greenEggsArray = new string[counter];
            int charsInText = 0;
            for (int i = 0; i < greenEggsArray.Length; i++)
            {
                greenEggsArray[i] = GreenEggs.ReadLine();
                charsInText += greenEggsArray[i].Length;
            }
            Console.WriteLine(greenEggsArray[4]);
            Console.WriteLine(greenEggsArray[11]);
            Console.WriteLine(greenEggsArray[29]);

        }
    }
}
