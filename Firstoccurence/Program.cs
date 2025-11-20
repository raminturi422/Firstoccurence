using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Firstoccurence
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of the array:");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter the element :");
            for(int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Enter the element to find first occurrence:");
            int x = int.Parse(Console.ReadLine());
            for(int i = 0; i < n; i++)
            {
                if (arr[i] == x)
                {
                    Console.WriteLine("First occurence of element{0} is at index{1}: ", x, i);
                    return;
                }
            }
            Console.WriteLine("Element is not found");
        }
    }
}
