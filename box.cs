using System;

namespace GenericLab
{
    public class Box<T>
    {
        private T _item;
        private bool _isEmpty = true;

        public void Put(T item) { _item = item; _isEmpty = false; }
        public T Take() { _isEmpty = true; return _item; }
        public bool IsEmpty() => _isEmpty;
        public void ShowContent() => Console.WriteLine(IsEmpty() ? "Коробка пуста" : $"В коробке: {_item}");
    }
}