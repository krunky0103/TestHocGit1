
internal class Rectangle

{
    private int Width {  get; set; }
    private int Height { get; set; }
    internal Rectangle(int width, int height) 
    {
        if (width <= 0)
        {
            Console.WriteLine("Warning: input width is negative!");
            width = 1;
        }
        if (height <= 0)
        {
            Console.WriteLine("Warning: input height is negative!");
            height = 1;
        }
        Width= width;
        Height = height;
    }
   

    // Visualize method
    internal void Visualize()
    {
        for (int i = 0; i < Height; i++)
        {
            Console.WriteLine(new string('*', Width));
        }
    }
}

