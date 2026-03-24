using Practica.Core.Models;
using System;
using System.Collections;
using System.Linq;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;

namespace Practica.Core.UI
{
    public class Program
    {
        public static void Main()
        {
            //Ex1
            /*
            Character dalia = new Character("Dalia", 100, Enums.CharacterClass.Mage);
            Character umbra = new Character("Umbra", 12, Enums.CharacterClass.Warrior);
            Character verone = new Character("Verone", 50, Enums.CharacterClass.Healer);

            List<Character> charactersList = new List<Character>();

            charactersList.Add(dalia);
            charactersList.Add(umbra);
            charactersList.Add(verone);

            foreach(var item in charactersList)
            {
                Console.WriteLine(item);
            }*/
            //-------------------------------------------------------------------------
            //Ex2
            /*Point2D p1 = new Point2D(2.5f, 2.6f);
            Point2D p2 = p1;
            Console.WriteLine("------Point2D-------");
            Console.WriteLine(p2);
            Console.WriteLine("-------------");
            p2.X = 3.5f;
            Console.WriteLine(p2);
            //Ex3
            Console.WriteLine("------Point2DRef-------");
            Point2DRef p1R = new Point2DRef(2.5f, 2.6f);
            Point2DRef p2R = p1R;
            Console.WriteLine(p2R);
            Console.WriteLine("-------------");
            p2R.X = 3.5f;
            Console.WriteLine(p2R);*/
            //-------------------------------------------------------------------------
            //Ex3
            /*GraphicSettings defaulti = new GraphicSettings("1920X1080", true, 60);
            Console.WriteLine(defaulti);
            //defaulti.TargetFPS = 120;

            var settings120 = defaulti with { TargetFPS = 120 };
            Console.WriteLine("------------");
            Console.WriteLine(defaulti);
            Console.WriteLine(settings120);*/
            //-------------------------------------------------------------------------
            //Ex4
            /*Inventory<string> weaponNames = new Inventory<string>();
            weaponNames.Add("Espasa del Drac");
            weaponNames.Add("Arc de Plata");

            Inventory<int> goldPiles = new Inventory<int>();
            goldPiles.Add(100);
            goldPiles.Add(250);

            //To mantain some order I don't want to uncomment the exercise 1 code, for not to repeat code just uncomment the exercise 1 code
            Character dalia = new Character("Dalia", 100, Enums.CharacterClass.Mage);
            Character umbra = new Character("Umbra", 12, Enums.CharacterClass.Warrior);
            Character verone = new Character("Verone", 50, Enums.CharacterClass.Healer);

            Inventory<Character> characters = new Inventory<Character>();
            characters.Add(dalia);
            characters.Add(umbra);
            characters.Add(verone);
            Console.WriteLine("---------------------------");
            weaponNames.ShowAllItems();
            goldPiles.ShowAllItems();
            characters.ShowAllItems();*/
            //-------------------------------------------------------------------------
            //Ex5
            /*Console.WriteLine(GameUtils.AreEqual<int>(10, 10));       // True
            Console.WriteLine(GameUtils.AreEqual<string>("A", "B")); // False

            int[] scores = { 99, 85, 72, 60 };
            GameUtils.PrintAll<int>(scores);

            string[] maps = { "Bosc", "Desert", "Castell" };
            Console.WriteLine(GameUtils.GetFirst<string>(maps));*/
            //-------------------------------------------------------------------------
            //Ex6
            //2.Crea un ArrayList amb valors introduïts per teclat i recorre’l, mostrant els valors per consola.
            /*ArrayList items = new ArrayList();
            for(int i = 0; i <= 3; i++)
            {
                Console.WriteLine("Input something");
                items.Add(Console.ReadLine());
            }

            foreach(var item in items)
            {
                Console.WriteLine(item);
            }*/
            //-------------------------------------------------------------------------
            //Ex7
            /*string name;
            int age;
            Dictionary<string, int> AgeDic = new Dictionary<string, int>();
            for (int i = 0; i <= 3; i++)
            {
                Console.WriteLine("Input the name of the student");
                name = Console.ReadLine();
                Console.WriteLine("Input the age of the student");
                age = Int32.Parse(Console.ReadLine());
                AgeDic.Add(name, age);
            }
            foreach (var item in AgeDic)
            {
                Console.WriteLine($"{item.Key} {item.Value}");
            }*/
            //-------------------------------------------------------------------------
            //Ex8
            /*string name;
            List<string> names = new List<string>();
            for (int i = 0; i <= 3; i++)
            {
                Console.WriteLine("Input the name of the student");
                name = Console.ReadLine();
                names.Add(name);
            }
            foreach (var item in names)
            {
                Console.WriteLine(item);
            }
     
            names.Sort();
            Console.WriteLine("---------");
            foreach (var item in names)
            {
                Console.WriteLine(item);
            }*/
            //-------------------------------------------------------------------------
            //Ex9
            /*int num;
            List<int> numbers = new List<int>();
            List<int> PairNumbers = new List<int>();
            Predicate<int> esParell = n => n % 2 == 0;
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine("Input a number");
                num = Int32.Parse(Console.ReadLine());
                if (esParell(num)) 
                    numbers.Add(num);

            }
            Console.WriteLine("----------");
            foreach(var item in numbers)
            {
                Console.WriteLine(item);
            }*/
            //-------------------------------------------------------------------------
            //Ex10
            /*
            ArrayList items = new ArrayList();
            items.Add("Maria");
            items.Add("Joan");
            items.Add("Anna");
            items.Add(42);
            items.Add(true);
            foreach (var item in items)
                Console.WriteLine(item);

            items.RemoveRange(3, 2);
            items.Insert(1, "Pere");
            Console.WriteLine($"Anna esta a la llista?: {items.Contains("Anna")}");
            string[] stringList = items.Cast<string>().ToArray();
            foreach (var item in stringList)
                Console.WriteLine(item);*/
            //-------------------------------------------------------------------------
            //Ex11
            /*
             8. Crea un programa que:
            Declari una List<int> amb els números [5, 10, 15, 20, 25].
            Afegeixi 30 al final de la llista.
            Insereixi 7 a la primera posició.
            Elimini el número 15.
            Ordeni la llista en ordre descendent.
            Filtri els nombres parells i els mostri per pantalla.
             */

            /*List<int> numberList = [5, 10, 15, 20, 25];
            Predicate<int> esParell = n => n % 2 == 0;
            numberList.Add(30);
            numberList.Insert(0, 7);
            numberList.Remove(15);
            numberList.OrderDescending();
            foreach(int item in numberList)
            {
                if(esParell(item))
                    Console.WriteLine(item);
            }*/

            //-------------------------------------------------------------------------
            //Ex12
            /*
             Creï un Dictionary<string, int> per emmagatzemar noms d'estudiants i les seves edats.
            Afegeixi els següents valors:
            "Marc" → 21
            "Laura" → 19 
            "Pau" → 22
            Mostri el diccionari per pantalla.
            Pregunti a l’usuari un nom i indiqui si existeix en el diccionari.
            Si el nom hi és, mostri la seva edat.
            Esborri "Laura" del diccionari.
            Iteri per totes les entrades i les mostri per pantalla.
             */

            string name;
            Dictionary<string, int> students = new Dictionary<string, int>();

            students.Add("Marc", 21);
            students.Add("Laura", 19);
            students.Add("Pau", 22);

            foreach(var item in students)
            {
                Console.WriteLine($"{item.Key} {item.Value}");
            }
            Console.WriteLine("Input a name");
            name = Console.ReadLine();

            if (students.Keys.Contains(name))
            {
                var result = students.Where(s => s.Key.Contains(name));
                foreach (var item in result)
                {
                    Console.WriteLine(item.Value);
                }

            }

            var result2 = students.Where(s => s.Key == "Laura");
            foreach (var item in result2)
            {
                students.Remove(item.Key);
            }

            foreach (var item in students)
            {
                Console.WriteLine($"{item.Key} {item.Value}");
            }

        }
    }
}
