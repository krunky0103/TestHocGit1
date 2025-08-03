using System;



namespace Ex1_1
{
    class TestRectangle
    {
        static void Main(string[] args)
        {
                Console.Write("Enter width: ");
                int w = int.Parse(Console.ReadLine());

                Console.Write("Enter height: ");
                int h = int.Parse(Console.ReadLine());

                Rectangle tamgiac  = new Rectangle(w, h);
                tamgiac.Visualize();
        }
    }
} 
