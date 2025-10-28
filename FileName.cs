using System;
using System.Collections.Generic;
namespace Lesson2_HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyList<int> list = new MyList<int>();
            list.Add(1);

            list.Add(2);

            list.Insert(1,2);

            list.Remove(1);

            list.RemoveAt(1);
            list.Clear();
        }
    }
    public class MyList<T>
    {
        private T[] _items;
        private int _count;
        private int _capacity = 4;
        //public T[] Items { get; }
        public MyList()
        {
            _items = new T[_capacity];
        }
        public void Add(T item)
        {
            T[] array = _items;
            int size = _count;
            if ((uint)size < (uint)array.Length)
            {
                _count = size + 1;
                array[size] = item;
            }
            else
            {
                EnsureCapacity();
            }
        }
        public void Insert(int index, T item)
        {
            if (index >= 0 || index <= _count)
            {

                if (_count == _items.Length)
                {
                    EnsureCapacity();
                }

                // Сдвигаем элементы
                for (int i = _count; i > index; i--)
                {
                    _items[i] = _items[i - 1];
                }

                _items[index] = item;
                _count++;
            }
        }
        public bool Remove(T item)
        {
            int index = findIndex(item);
            if (index >= 0)
            {
                RemoveAt(index);
                return true;
            }
            return false;
        }
        public void RemoveAt(int index)
        {
            if (index >= 0 || index < _count)
            {

                // Сдвигаем элементы
                for (int i = index; i < _count - 1; i++)
                {
                    _items[i] = _items[i + 1];
                }

                _count--;
                _items[_count] = default(T); // Очищаем последний элемент
            }
        }
        // 5. Clear - очистить список
        public void Clear()
        {
            Array.Clear(_items, 0, _count);
            _count = 0;
        }

        // Поиск индекса элемента
        public int findIndex(T item)
        {
            for (int i = 0; i < _count; i++)
            {
                if (Equals(_items[i], item))
                    return i;
            }
            return -1;
        }
        private void EnsureCapacity()
        {
            int newCapacity = _items.Length == 0 ? 4 : _items.Length * 2;
            T[] newArray = new T[newCapacity];
            if ((uint)newCapacity > Array.MaxLength) newCapacity = Array.MaxLength;
            if (newCapacity < _items.Length) newCapacity = _items.Length;
            Array.Copy(_items, newArray, _count);
            _items = newArray;
        }
    }
}
