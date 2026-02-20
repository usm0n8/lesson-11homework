// 1
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// int sum = 0;
// numbers.ForEach(n => sum = sum + n);
// Console.WriteLine("The sum of all the elements in the list is: " + sum);

// 2
// List<string> words = new List<string>{ "hello", "world", "!" };
// string concat = string.Join(" ",words);
// Console.WriteLine("The concatenated string is: " + concat);

// 3
// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2020, 10, 1),
//     new DateTime(2022, 8, 15),
//     new DateTime(2021, 4, 28)
// };
// dates.Sort();
// Console.WriteLine("The sorted dates are:");
// foreach(DateTime date in dates)
// {
//  Console.WriteLine(date.ToShortDateString());
// }

// 4
// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
// int a = numbers.Count();
// double avarage = numbers.Average();
// Console.WriteLine("The average value of all the elements in the list is: " + avarage);

// 5
// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// Console.WriteLine("The filtered numbers are:");
// List<int> even = numbers.FindAll(even => even % 2 == 0);
// foreach(int number in even)
// {
//  Console.WriteLine(number);
// }

// 6
// List<bool> values = new List<bool>{ true, true, true };
// bool AllTrue = values.All(n => n == true);
// Console.WriteLine("Are all the values in the list true? " + AllTrue);

// 7
// List<int> nums = new List<int>{1, 10, 101, 8, 9, 12};
// nums.Remove(10);
// nums.ForEach(n => System.Console.WriteLine(n));

// 8
// List<string> Names = new List<string>{"umar", "usmon", "akbar", "ardasher", "abdulloh"};
// System.Console.WriteLine(Names.Contains("xurwed"));

// 9
// List<int> nums = new List<int>{1, 10, 29, 23, 10};
// nums.Add(10);
// nums.ForEach(n => System.Console.WriteLine(n));
// nums.Insert(2, 10);
// nums.ForEach(n => System.Console.WriteLine(n));

// 10
// List<int> nums = [];
// nums.Add(10);
// nums.Add(25);
// nums.Add(20);
// nums.Add(13);
// nums.Add(19);
// nums.ForEach(n => System.Console.WriteLine(n));