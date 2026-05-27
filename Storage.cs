using System;
using System.Collections.Generic;
using System.Linq;

namespace GenericLab
{
    public class Storage<T>
    {
        private List<T> _items = new List<T>();

        public void Add(T item) 
        {
            if (_items.Count < 5) _items.Add(item);
            else Console.WriteLine("Хранилище заполнено!");
        }
        
        public IEnumerable<T> GetAll() => _items;
        public int Count() => _items.Count;
        public void Clear() => _items.Clear();
    }
}