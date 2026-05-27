using System;
using System.Linq;

namespace GenericLab
{
    public class Triple<T>
    {
        private T[] _items = new T[3];
        private int _count = 0;

        public void Add(T item)
        {
            if (_count < 3) _items[_count++] = item;
            else Console.WriteLine("Ошибка: Мест нет!");
        }

        public T Get(int index) => (index >= 0 && index < 3) ? _items[index] : default;
        public void PrintAll() => Console.WriteLine(string.Join(", ", _items.Take(_count)));
    }
}