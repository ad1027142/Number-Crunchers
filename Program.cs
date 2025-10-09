// make an array of base numbers to change
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using System.Reflection;
int sum = 0;
int j = 0;
int l = 0;
//int maxcount = 0;
int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
Random rand = new Random();
//For value 1-10
for (int i = 0; i < 9; i++)
{
    // Make the random number and assign it to each of the array values
    numbers[i] = rand.Next(1, 100);
    Array.Sort(numbers);
    Console.WriteLine(numbers[i]);
}
foreach (int number in numbers)
{
    sum = numbers[j] + sum;
    j++;
}
Console.WriteLine($"Sum: {sum}");
//Finds the mean using the sum
int mean = sum / 10;
Console.WriteLine($"Mean: {mean}");
//Finds the median
int median = (numbers[5] + numbers[6]) / 2;
Console.WriteLine($"Median: {median}");
//Finds mode
Console.Write("Modes: ");
for (int k = 0; k < 9; k++)
{
    if (numbers[l] == numbers[l + 1])
    {
        Console.WriteLine(numbers[l+1]);
    }
    l++;
}

