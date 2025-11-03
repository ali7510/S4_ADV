using System.Collections;
using System.Linq;
using System.Transactions;

namespace S4_ADV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem 1
            //int[] arr = { 1, 2, 3, 2,5,4,3,1};
            //Hashtable hash = new Hashtable();
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (hash.ContainsKey(arr[i]))
            //    {
            //        hash[arr[i]] = (int)hash[arr[i]] + 1;
            //    }
            //    else
            //    {
            //        hash.Add(arr[i], 1);
            //    }
            //}
            //foreach(DictionaryEntry i in hash)
            //{
            //    Console.WriteLine($"number {i.Key}: {i.Value} times");
            //}
            #endregion

            #region Problem 2
            //Hashtable hash = new Hashtable();
            //hash.Add("Ali", 2500);
            //hash.Add("Amr", 2000);
            //hash.Add("Yosef", 600);
            //hash.Add("Mohammed", 30070);
            //hash.Add("Mariam", 4600);
            //int max = hash.Values.Cast<int>().Max();
            //foreach(DictionaryEntry i in hash)
            //{
            //    if ((int)i.Value == (max))
            //    {
            //        Console.WriteLine(i.Key);
            //        return;
            //    }
            //}
            #endregion

            #region Problem 3
            //Hashtable hash = new Hashtable();
            //for(int i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine($"Element number {i} :-");
            //    Console.Write("Enter the key: ");
            //    string key = Console.ReadLine();
            //    Console.Write("Enter the value: ");
            //    string val = Console.ReadLine();
            //    hash.Add(key, val);
            //}
            //Console.Write("Enter the Target value: ");
            //string target = Console.ReadLine();
            //List<string> list = new List<string>();
            //foreach(DictionaryEntry item in hash)
            //{
            //    if (item.Value.Equals(target))
            //    {
            //        list.Add((string)item.Key);
            //    }
            //}
            //if (list.Count >= 1)
            //{
            //    Console.WriteLine("All keys that have the target value :-");
            //    foreach (string key in list)
            //    {
            //        Console.WriteLine(key);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Key not found");
            //}
            #endregion

            #region Problem 4
            //string[] arr = { "tea", "nat", "eat", "tan", "ate" };
            //Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>();
            //foreach (string str in arr)
            //{
            //    char[] temp = str.ToCharArray();
            //    Array.Sort(temp);
            //    string key = new string(temp);

            //    if (!dic.ContainsKey(key))
            //    {
            //        dic[key] = new List<string>();

            //    }
            //    dic[key].Add(str);
            //}
            //foreach (KeyValuePair<string, List<string>> item in dic)
            //{
            //    if (item.Value.Count > 1)
            //    {
            //        Console.WriteLine("Grouped Anagrams");
            //        foreach(string str in item.Value)
            //        {
            //            Console.WriteLine(str);
            //        }
            //    }
            //}
            #endregion

            #region Problem 5
            //int[] arr = { 1, 2, 3, 4,5,6,7,3,9};
            //if(arr.Distinct().Count() == arr.Length)
            //{
            //    Console.WriteLine("All elements are unique");
            //}
            //else
            //{
            //    Console.WriteLine("There are duplicate elements");
            //}
            #endregion

            #region Problem 6
            //SortedDictionary<int, string> studs = new SortedDictionary<int, string>();
            //studs.Add(102, "Ali");
            //studs.Add(101, "Amr");
            //studs.Add(104, "Yosef");
            //studs.Add(103, "Mohammed");
            //Console.WriteLine(studs[101]);
            //Console.WriteLine(studs[102]);
            //Console.WriteLine(studs[103]);
            //studs.Remove(101);
            //Console.WriteLine("After removing student with ID 101:");
            //foreach (var stud in studs)
            //{
            //    Console.WriteLine($"ID: {stud.Key}, Name: {stud.Value}");
            //}
            #endregion

            #region Problem 7
            //Dictionary<int, string> emps = new Dictionary<int, string>();
            //emps.Add(7, "Ali");
            //emps.Add(3, "Amr");
            //emps.Add(4, "Ahmed");
            //emps.Add(1, "Yosef");
            //emps.Add(2, "Rashed");
            //SortedList<int, string> sortedEmps = new SortedList<int, string>(emps); // this allows automatically management for the dictionary using SortedList
            //foreach (KeyValuePair<int, string> emp in sortedEmps)
            //{
            //    Console.WriteLine($"ID: {emp.Key}, Name: {emp.Value}");
            //}
            #endregion

            #region Problem 8
            //int[] num = { 1, 2, 4, 5, 6, 7, 9 };
            //List<int> missing = new List<int>();
            //int j = 1;
            //for(int i = 0; i < num.Length; i++)
            //{
            //    if (num[i] != j)
            //    {
            //        missing.Add(j);
            //        j++;
            //    }
            //    j++;
            //}
            //Console.WriteLine("Missing numbers are:");
            //foreach (int miss in missing)
            //{
            //    Console.WriteLine(miss);
            //}
            #endregion

            #region Problem 9
            //List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 1, 2, 3, 4, 5, 6, 7 };
            //HashSet<int> unique = new HashSet<int>(list);
            //foreach(int i in unique)
            //{
            //    Console.WriteLine(i);
            //}
            //// HashSet only consider one instance of the duplicate elements
            #endregion

            #region Problem 10
            //Hashtable stud = new Hashtable();
            //stud.Add(1, "Ahmed");
            //stud.Add(2, "Amr");
            //stud.Add(3, "Yosef");
            //stud.Add(4, "Rami");
            //stud.Add(5, "Maged");
            //Hashtable swapped = new Hashtable();
            //foreach(DictionaryEntry item in stud)
            //{
            //    swapped.Add(item.Value, item.Key);
            //}
            //foreach(DictionaryEntry item in swapped)
            //{
            //    Console.WriteLine($"{item.Key}: {item.Value}");
            //}
            #endregion

            #region Problem 11
            //HashSet<int> set1 = new HashSet<int>() { 1, 2, 3, 4, 5, 6 };
            //HashSet<int> set2 = new HashSet<int>() { 1, 2, 7, 8, 9, 5, 3, 4 };
            //List<int> unique = new List<int>();
            //unique = set1.Union(set2).ToList();
            //foreach(int i in unique)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Problem 12
            //Dictionary<string, int> dic = new Dictionary<string, int>();
            //for(int i  = 1; i <= 5; i++)
            //{
            //    Console.WriteLine($"Element number {i} :-");
            //    Console.Write("Enter the key: ");
            //    string key = Console.ReadLine();
            //    Console.Write("Enter the value: ");
            //    int.TryParse(Console.ReadLine(), out int val);
            //    dic.Add(key, val);
            //}
            //Console.Write("Enter the target char: ");
            //char.TryParse(Console.ReadLine(), out char target);
            //int count = 0;
            //foreach(string item in dic.Keys)
            //{
            //    if (char.ToLower(item[0]) == char.ToLower(target))
            //    {
            //        count++;
            //    }
            //}
            //Console.WriteLine($"number of keys started with the target char: {count}");
            #endregion

            #region Problem 13
            //SortedSet<int> ints = new SortedSet<int>();
            //Console.WriteLine("Enter 10 integers :-");
            //for(int i = 0; i < 10; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int val);
            //    ints.Add(val);
            //}
            //Console.Write("Enter the target integer: ");
            //int.TryParse(Console.ReadLine(), out int target);
            //List<int> greaterThanTarget = new List<int>();
            //foreach (int i in ints) 
            //{
            //    if(i > target)
            //    {
            //        greaterThanTarget.Add(i);
            //    }
            //}
            //Console.WriteLine("All integers that are greater than the target");
            //foreach(int i in greaterThanTarget)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Problem 14
            //SortedList<string, int> list = new SortedList<string, int>();
            //list.Add("key1", 1);
            //list.Add("key2", 2);
            //list.Add("key3", 3);
            //list.Add("key4", 4);
            //list.Add("key5", 5);
            //list.Add("key6", 6);
            //list.Add("key7", 7);
            //list.Add("key8", 8);
            //list.Add("key9", 9);
            //List<string> list2 = new List<string>();
            //foreach(KeyValuePair<string, int> kvp in list)
            //{
            //    if (kvp.Value % 2 == 0)
            //    {
            //        list2.Add(kvp.Key);
            //    }
            //}
            //foreach(string item in list2)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
        }
    }
}
