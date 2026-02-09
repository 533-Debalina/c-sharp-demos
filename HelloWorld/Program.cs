// See https://aka.ms/new-console-template for more information
int a,b, sum;

a = 10;
b = 20;
sum = a+b;
Console.WriteLine("sum is: "+sum);
Console.WriteLine($"sum is:{sum}");

Employee ob = new Employee
{
    Id = 2479533, MyProperty = "Debalina"
};

Console.WriteLine($"Id :{ob.Id} Name: {ob.MyProperty}");