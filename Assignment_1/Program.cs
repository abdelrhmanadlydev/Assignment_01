// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

#region Question1

// Write a program that allows the user to enter a number then print it.

using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Enter a number:");
string? input = Console.ReadLine();
Console.WriteLine($"You entered: {input}");

#endregion

#region Question2

// Write C# program that converts a string to an integer, but the string contains non-numeric characters. And mention what will happen 

string str = "123abc";

try
{
    int number = int.Parse(str);
    Console.WriteLine($"Converted number: {number}");
}
catch (FormatException)
{
    Console.WriteLine("Error: The string contains non-numeric characters and cannot be converted to an integer.");
}
#endregion

#region Question3
// Write C# program that Perform a simple arithmetic operation with floating-point numbers And mention what will happen

float num1 = 5.5f;
float num2 = 2.2f;
float result = num1 + num2;
Console.WriteLine($"The result of adding {num1} and {num2} is: {result}");

#endregion

#region Question4

// Write C# program that Extract a substring from a given string.

string origString = "Hello, welcome to C# programming!";
string substring = origString.Substring(7, 7); 
// Extract "welcome"
Console.WriteLine($"Extracted substring: {substring}");

#endregion

#region Question5

// Write C# program that Assigning one value type variable to another and modifying the value of one variable and mention what will happen

int a = 10;
int b = a; // Assigning value of 'a' to 'b'
b = 20; // Modifying 'b'
Console.WriteLine($"Value of a: {a}"); // Output: 10
Console.WriteLine($"Value of b: {b}"); // Output: 20

// Explanation: In C#, value types are stored in stack memory. When we assign one value type variable to another,
// a copy of the value is made. Therefore, modifying one variable does not affect the other.
#endregion

#region Question6

// Write C# program that Assigning one reference type variable to another
// and modifying the object through one variable and mention what will happen

#endregion

#region Question7

// Write C# program that take two string variables and print them as one variable 

Console.WriteLine("Enter a first Name:");
string? firstName = Console.ReadLine();

Console.WriteLine("Enter a last Name:");
string? lastName = Console.ReadLine();

string fullName = firstName + " " + lastName;
Console.WriteLine($"Full Name: {fullName}");

#endregion

#region Question8

// Write a program that calculates the simple interest given the principal amount,
// rate of interest, and time. The formula for simple interest is Interest = (principal * rate * time) / 100.

Console.WriteLine("Enter the principal amount:");
string? principalInput = Console.ReadLine();
Console.WriteLine("Enter the rate of interest:");
string? rateInput = Console.ReadLine();
Console.WriteLine("Enter the time (in years):");
string? timeInput = Console.ReadLine();

if (float.TryParse(principalInput, out float principal) &&
    float.TryParse(rateInput, out float rate) &&
    float.TryParse(timeInput, out float time))
{
    float interest = (principal * rate * time) / 100;
    Console.WriteLine($"The simple interest is: {interest}");
}
else
{
    Console.WriteLine("Invalid input. Please enter numeric values.");
}

#endregion

#region Question9

// Write a program that calculates the Body Mass Index (BMI) given a person's weight in kilograms and height in meters.
// The formula for BMI is BMI = (Weight) / (Height * Height)

Console.WriteLine("Enter weight in kilograms:");
string? weightInput = Console.ReadLine();
Console.WriteLine("Enter height in meters:");
string? heightInput = Console.ReadLine();

if (float.TryParse(weightInput, out float weight) &&
    float.TryParse(heightInput, out float height) && height != 0)
{
    float bmi = weight / (height * height);
    Console.WriteLine($"The Body Mass Index (BMI) is: {bmi}");
}
else
{
    Console.WriteLine("Invalid input. Please enter numeric values and ensure height is not zero.");
}

#endregion

#region Question10

// Write a program that uses the ternary operator to check if the temperature is too hot, too cold, or just good.
// Assign the result in a variable then display the result. Assume that below 10 degrees is "Just Cold",
// above 30 degrees is "Just Hot", and anything else is "Just Good".

Console.WriteLine("Enter the temperature in degrees Celsius:");
string? tempInput = Console.ReadLine();

if (float.TryParse(tempInput, out float temperature))
{
    string resultStr = temperature < 10 ? "Just Cold" : temperature > 30 ? "Just Hot" : "Just Good";

    //if(temperature < 10)
    //    resultStr = "Just Cold";
    //else if(temperature > 30)
    //    resultStr = "Just Hot";
    //else
    //    resultStr = "Just Good";

    Console.WriteLine($"The temperature is: {resultStr}");
}
else
{
    Console.WriteLine("Invalid input. Please enter a numeric value for temperature.");
}

#endregion

#region Question11

// Write a program that takes the date from the user and displays it in various formats using string interpolation.

Console.WriteLine("Enter day:");
string? dayInput = Console.ReadLine();

Console.WriteLine("Enter month:");    
string? monthInput = Console.ReadLine();

Console.WriteLine("Enter year:");
string? yearInput = Console.ReadLine();

if (int.TryParse(dayInput, out int day) &&
    int.TryParse(monthInput, out int month) &&
    int.TryParse(yearInput, out int year))
{
    Console.WriteLine($"Today's date : {day} , {month} , {year}");
    Console.WriteLine($"Today's date : {day} / {month} / {year}");
    Console.WriteLine($"Today's date : {day} - {month} - {year}");
}
else
{
    Console.WriteLine("Invalid input. Please enter numeric values for day, month, and year.");
}

#endregion

#region Question12

//  What is the output of the following C# code?

DateTime date = new DateTime(2024, 6, 14); Console.WriteLine($"The event is on {date:MM/dd/yyyy}");

// The output of the code will be: The event is on 06/14/2024

#endregion

#region Question13

// Which of the following statements is correct about the C#.NET code snippet given below?

int d;
d = Convert.ToInt32(!(30 < 20));

// A value 0 will be assigned to d

#endregion

#region Question14

// Which of the following is the correct output for the C# code given below?

Console.WriteLine(13 / 2 + " " + 13 % 2);

// The correct output will be: 6 1

#endregion

#region Question15

// What will be the output of the C# code given below?

int num = 1, z = 5;


if (!(num <= 0))
    Console.WriteLine(++num + z++ + " " + ++z);
else
    Console.WriteLine(--num + z-- + " " + --z);

// The output will be: 7 7

#endregion









