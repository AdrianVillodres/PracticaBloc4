using Practica.Core.Models;

namespace Practica.Core.Model.UI
{
    public class Program
    {
        public static void Main()
        {
            Character dalia = new Character("Dalia", 100, Enums.CharacterClass.Mage);
            Character umbra = new Character("Umbra", 12, Enums.CharacterClass.Warrior);
            Character verone = new Character("verone", 50, Enums.CharacterClass.Healer);

            List<Character> charactersList = new List<Character>();

            charactersList.Add(dalia);
            charactersList.Add(umbra);
            charactersList.Add(verone);

            foreach(var item in charactersList)
            {
                Console.WriteLine(item);
            }
        }
    }
}
