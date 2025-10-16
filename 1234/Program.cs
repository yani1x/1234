using System;

namespace ExampleCollection
{
    public class MyGeneric
    {
        private object[] list;

        public MyGeneric()
        {
            list = new object[0];
        }

        public void Add(object item)
        {
            int n = list.Length;
            object[] temp = new object[n + 1];
            for (int i = 0; i < n; i++)
            {
                temp[i] = list[i];
            }
            temp[n] = item;
            list = temp;
        }

        public void ViewItems()
        {
            if (list.Length == 0)
            {
                Console.WriteLine("Список порожній.");
                return;
            }

            Console.WriteLine("Елементи списку:");
            foreach (object item in list)
                Console.WriteLine(item);
        }

        public int SearchIndex(object itemSearch)
        {
            for (int i = 0; i < list.Length; i++)
            {
                var item = list[i];
                if (item.Equals(itemSearch))
                    return i;
            }
            return -1;
        }

        public bool Search(object itemSearch)
        {
            return SearchIndex(itemSearch) != -1;
        }

        public bool Delete(object itemDelete)
        {
            int index = SearchIndex(itemDelete);
            if (index == -1)
            {
                Console.WriteLine("Елемент не знайдено.");
                return false;
            }

            object[] temp = new object[list.Length - 1];
            int j = 0;
            for (int i = 0; i < list.Length; i++)
            {
                if (i == index) continue;
                temp[j++] = list[i];
            }
            list = temp;
            Console.WriteLine($"Елемент '{itemDelete}' видалено.");
            return true;
        }

        public bool RemoveRange(int indexBegin, int indexEnd)
        {
            if (list.Length == 0)
            {
                Console.WriteLine("Список порожній.");
                return false;
            }

            if (indexBegin < 0 || indexEnd >= list.Length || indexBegin > indexEnd)
            {
                Console.WriteLine("Помилка: неправильний діапазон індексів.");
                return false;
            }

            int newLength = list.Length - (indexEnd - indexBegin + 1);
            object[] temp = new object[newLength];
            int j = 0;

            for (int i = 0; i < list.Length; i++)
            {
                if (i < indexBegin || i > indexEnd)
                {
                    temp[j++] = list[i];
                }
            }

            list = temp;
            Console.WriteLine($"Елементи з {indexBegin} по {indexEnd} видалено.");
            return true;
        }

        public void Clear()
        {
            list = new object[0];
            Console.WriteLine("Список очищено.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MyGeneric myList = new MyGeneric();

            myList.Add("Apple");
            myList.Add("Banana");
            myList.Add("Orange");
            myList.Add("Grapes");
            myList.Add("Peach");

            myList.ViewItems();
            Console.WriteLine();

            Console.WriteLine("Пошук 'Orange': " + myList.Search("Orange"));
            Console.WriteLine("Пошук 'Kiwi': " + myList.Search("Kiwi"));
            Console.WriteLine();

            myList.Delete("Banana");
            myList.ViewItems();
            Console.WriteLine();

            myList.RemoveRange(1, 2);
            myList.ViewItems();
            Console.WriteLine();

            myList.Clear();
            myList.ViewItems();
        }
    }
}