using System;

namespace GenericLab
{
    public class Calculator<T> where T : IComparable<T>
    {
        public bool IsGreater(T a, T b) => a.CompareTo(b) > 0;
        public bool IsLess(T a, T b) => a.CompareTo(b) < 0;
        public bool AreEqual(T a, T b) => a.CompareTo(b) == 0;
    }
}