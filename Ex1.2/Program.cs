using System;



namespace Ex1_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập cạnh thứ nhất: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Nhập cạnh thứ hai: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("Nhập cạnh thứ ba: ");
            int c = int.Parse(Console.ReadLine());

            Triangle t = new Triangle(a, b, c);
            string result = t.Verify();
            Console.WriteLine("Loại tam giác: " + result);
        }
    }
}
