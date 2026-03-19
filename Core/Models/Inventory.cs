using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Core.Models
{
    public class Inventory <T>: IEnumerable<T>
    {
        public List<T> _items { get; set; }
        public int Count { get; set; }

        public Inventory()
        {
            _items = new List<T>();
        }

        public void Add(T item)
        {
            _items.Add(item);
        }
        public void Get(int index)
        {
            Console.WriteLine(_items[index]);
        }

        public void ShowAllItems()
        {
            foreach(var slot in _items)
            {
                Console.WriteLine(slot);
            }
            Console.WriteLine("---------------------------");
        }

        public IEnumerator<T> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
