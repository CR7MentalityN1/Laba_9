using System;
using System.Collections.Generic;

namespace GenericLab
{
    public class Pair<T>
    {
        public T First { get; set; }
        public T Second { get; set; }

        public Pair(T first, T second) { First = first; Second = second; }

        public void Swap() { (First, Second) = (Second, First); }
        public bool AreEqual() => EqualityComparer<T>.Default.Equals(First, Second);
        public void Print() => Console.WriteLine($"Pair: [{First}, {Second}]");
    }
}