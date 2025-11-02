//assignment 2
/**
  Write a program that calculates the average of all elements in an array,
then prints only the numbers greater than the average.*/


int[] arr1 = { };
int sum = 0;
for(int i=0; arr1.Length > 0; i++)
{
    sum = sum + i;
}
var avg = sum / arr1.Length;



for (int i = 0; i < 5; i++)
{
    if (i > avg)
    {
        Console.WriteLine($"the numbers that are bigger than the avarage{i}");
    }
}

/**
Write a program that asks the user to enter several numbers (an array),
then prints the numbers in reverse order.*/

Console.WriteLine("How many numbers do you want to enter?");
int t = Convert.ToInt32(Console.ReadLine());

int[] numbers = new int[t];

for ( int i = 0;i < numbers.Length;i++)
{
    Console.WriteLine("Please enter several numbers ");
    numbers[i]=Convert.ToInt32(Console.ReadLine());
}

var count = numbers.Length;
for (int j =count-1 ; j >=0; j--)
{
    Console.WriteLine($"The numbers in revers order :{numbers[j]} ");
   
}





/*Write a program that finds the first character in a text (string) that
 * does not repeat anywhere else in the string.*/


Console.WriteLine(" please enter a string ");
string text = Console.ReadLine();

for (int i = 0; i < text.Length; i++)
{
    char h = text[i];
    int count2 = 0;
    for (int j = 0; j < text.Length; j++)
    {
        if (h == text[j])
        {
            count2++;
        }

    }
    if (count2 == 1)
    {
        Console.WriteLine($" The char is does not repeat anywhere else in the string :{h}");
        break;
    }

    if (i == text.Length)
    {
        Console.WriteLine("There is no unique character in the string.");
    }

}

