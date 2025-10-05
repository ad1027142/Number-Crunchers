// make an array of base numbers to change
using System.Net.Mime;
int sum = 0;
int j = 0;
int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
Random rand = new Random();
//For value 1-10
for (int i = 0; i < 10; i++)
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
    int mode = numbers.Max();
    Console.WriteLine($"Mode: {mode}");