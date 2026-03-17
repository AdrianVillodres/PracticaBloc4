using Practica.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Core.Models
{
    public class Character
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public CharacterClass Class { get; set; }

        public Character(string name, int level, CharacterClass cclass)
        {
            Name = name;
            Level = level;
            Class = cclass;
        }
        public override string ToString() => $"[{Class}] {Name} - Nivell {Level}";


    }
}
