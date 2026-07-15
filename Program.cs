// Task 1: Variable declaration and printing
Console.WriteLine("=== Task 1 ===");
string name = "John Doe";
int age = 25;
bool isAdmin = true;

Console.WriteLine("Name: " + name);
Console.WriteLine("Age: " + age);
Console.WriteLine("Is Admin: " + isAdmin);

// Task 2: Even or Odd
Console.WriteLine("\n=== Task 2 ===");
Console.Write("Enter an integer: ");
int number = int.Parse(Console.ReadLine());

if (number % 2 == 0)
{
    Console.WriteLine("Even");
}
else
{
    Console.WriteLine("Odd");
}

// Task 3: Numbers 1 to 10 using for loop
Console.WriteLine("\n=== Task 3 ===");
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}

// Task 4: Integer array, sum, and foreach
Console.WriteLine("\n=== Task 4 ===");
int[] numbers = { 2, 4, 6, 8, 10 };

int sum = 0;
foreach (int num in numbers)
{
    sum += num;
    Console.WriteLine(num);
}
Console.WriteLine("Sum: " + sum);

// Task 5: Greet method
Console.WriteLine("\n=== Task 5 ===");
Greet("Alice");

static void Greet(string name)
{
    Console.WriteLine("Hello, " + name + "!");
}
