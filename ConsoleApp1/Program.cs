namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Beep(3000, 1000);
            //Console.WriteLine("Hello, World!");

            //int i = 10;
            //long l = 200000000;
            //byte b = 100;

            //float f = 10.5F;
            //double d = 10.5;
            //decimal dec = 10.56m;

            //char s = 'a';
            //char S = 'A';
            //bool bo = true;
            //1
            //Console.WriteLine("It's easy to win forgiveness for being wrong;\n\tbeing right is what gets you into real trouble.\nBjarne Stroustrup");


            Console.WriteLine("print 5 nums");

            Console.Write("1; ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("2; ");
            int num2 = int.Parse(Console.ReadLine());
            Console.Write("3; ");
            int num3 = int.Parse(Console.ReadLine());
            Console.Write("4; ");
            int num4 = int.Parse(Console.ReadLine());
            Console.Write("5; ");
            int num5 = int.Parse(Console.ReadLine());

            //sum
            int sum = num1 + num2 + num3 + num4 + num5;

            //max num
            int max = num1;
            if (num2 > max) max = num2;
            if (num3 > max) max = num3;
            if (num4 > max) max = num4;
            if (num5 > max) max = num5;

            //min num
            int min = num1;
            if (num2 < min) min = num2;
            if (num3 < min) min = num3;
            if (num4 < min) min = num4;
            if (num5 < min) min = num5;

            //multiplicar num
            int mult = num1 * num2 * num3 * num4 * num5;

            Console.WriteLine($"sum nums {sum}");
            Console.WriteLine($"max num", max);
            Console.WriteLine($"min num", min); ;
            Console.WriteLine($"multiplicar num", mult);


        }
    }
}
