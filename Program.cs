namespace leetcode_3516
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter x");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter y");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter z");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine("The Answer:");
            Console.WriteLine(FindClosest(a, b, c));

            int FindClosest(int x, int y, int z)
            {
                int dx = x - z;
                int dy = y - z;

                if (dx < 0) dx = -dx;
                if (dy < 0) dy = -dy;

                if (dx < dy)
                    return 1;
                if (dx > dy)
                    return 2;
                return 0;
            }
        }
    }
}
