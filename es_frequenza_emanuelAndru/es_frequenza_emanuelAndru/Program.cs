using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace es_frequenza_emanuelAndru
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = new int[100];
            int[] array_frequences = new int[6];

            array =fill_array(array);
            array_frequences = chek_frequences(array_frequences, array);
            print(array_frequences);
        }
        private static void print(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array[i]; j++)
                {
                    Console.Write("*" + " ");
                }
                Console.WriteLine();
            }
        }

        private static int[] chek_frequences(int[] array_frequences, int[] array)
        {
            for(int i = 0; i<array.Length; i++)
            {
                switch (array[i]) 
                {
                    case 1:
                        array_frequences[0]++;
                        break;
                    case 2:
                        array_frequences[1]++; 
                        break;
                    case 3:
                        array_frequences[2]++;
                        break;
                    case 4:
                        array_frequences[3]++;
                        break;
                    case 5:
                        array_frequences[4]++;
                        break;
                    case 6:
                        array_frequences[5]++;
                        break;
                }

            }
            return array_frequences;
        }

        private static int[] fill_array(int[] array)
        {
            Random rnd = new Random();
            for(int i=0;i<array.Length; i++)
            {
                array[i] = rnd.Next(1,7);
            }
            return array;
        }
    }
}
