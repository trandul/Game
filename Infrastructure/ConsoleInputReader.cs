using Game.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game.Infrastructure
{
    //SRP
    public class ConsoleInputReader : IInputReader
    {
        public int ReadNumber()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int number))
                    return number;
                Console.Write("Ошибка! Введите число: ");
            }
        }
        public bool ReadContinue()
        {
            return Console.ReadLine()?.ToLower() == "д";
        }
        public void WaitForExit()
        {
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
