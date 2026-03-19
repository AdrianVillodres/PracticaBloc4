using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Core.Models
{
    public static class GameUtils
    {
        const string Exception_MSG = "Argument exception";
        //T GetFirst<T>(T[] items): retorna el primer element de l'array. Si l'array és buit, llença una excepció ArgumentException.
        public static bool AreEqual<T>(T a, T b) => a.Equals(b);

        public static void PrintAll<T>(T[] items)
        {
            foreach(var slot in items)
            {
                Console.WriteLine(slot);
            }
        }

        public static T GetFirst<T>(T[] items)
        {
            try
            {
                return items[0];
            }
            catch (ArgumentException)
            {
                throw new ArgumentException();
            }
        }
    }
}
