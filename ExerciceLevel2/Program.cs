public class Program
{
    private static void Main(string[] args)
    {
        // Exercise1();
        //Console.WriteLine(factorial(5));//Exercise1
        /*int[] a = [];//Exercise2
        Console.WriteLine(MaxIntArray(a));*///Exercise3
        Console.WriteLine(ReverseString("Polido asSAsa"));//Exercise4
    }




    private static void Exercise1()
    {
        for (int i = 1; i <= 100; i++)
        {
            Console.WriteLine(i);
        }
    }
    private static void Exercise2()
    {
        for (int i = 1; i <= 100; i++)
        {
            if (i % 3 == 0)
            {
                Console.WriteLine(i);
            }

        }
    }


    private static int factorial(int number)
    {
        if (number == 0)
        {
            return 1;
        }
        else
        {
            return number * factorial(number - 1);
        }
    }


    private static int MaxIntArray(int[] Array)
    {
        if (Array.Length == 0)
        {
            Console.WriteLine("Array has no integers.");
            return -1;
        }
        int max = Array[0];
        for (int i = 1; i < Array.Length; i++)
        {
            if (Array[i] > max)
            {
                max = Array[i];
            }
        }
        return max;
    }

    private static string ReverseString(string st)
    {
        string reversest = "";
        for (int i = st.Length - 1; i >= 0; i--)
        {
            reversest += st[i];
        }
        return reversest;
    }
}
