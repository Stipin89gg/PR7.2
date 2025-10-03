//***********************************************
//* Практическая работа № 7                     *
//* Выполнил: Казарин А.А., группа 2-ИСПд       *
//* Вариант 5                                   *
//***********************************************

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "PR_7";
            Console.Clear();
            Console.Write("Здравсвуйте!");
            try
            {
                Console.Write("введите число n = ");
                byte n = Convert.ToByte(Console.ReadLine());
                int sum = 0;
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"введите число {i + 1} ");
                    int number = Convert.ToInt32(Console.ReadLine());
                    sum += number;
                }
                int result;
                if (sum < 100)
                {
                    result = (int)Math.Pow(sum, 3);
                }
                else
                {
                    result = (int)Math.Sqrt(sum);
                }
                Console.WriteLine($"количество: {n}");
                Console.WriteLine($"сумма чисел: {sum}");
                Console.WriteLine($"результат: {result}");
                Console.Write("До свидания!");
                Console.ReadKey();
            }
            catch (FormatException fex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(fex.Message);
                Console.ResetColor();
            }
            catch (OverflowException oex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(oex.Message);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }
        }
    }
}
