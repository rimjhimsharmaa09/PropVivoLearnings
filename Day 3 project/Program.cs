using System.Security.Cryptography;

Console.WriteLine("    Society Visitor's Management System   ");

string firstname = "";
while (string.IsNullOrEmpty(firstname))
{
    Console.WriteLine("First Name: ");
    firstname = Console.ReadLine();
}
string lastname = "";
while (string.IsNullOrEmpty(lastname))
{
    Console.WriteLine("Last Name: ");
    lastname = Console.ReadLine();
}
int age = 0;
while (age <= 0)
{
    Console.WriteLine("Enter Your age :");
    bool validage= int.TryParse(Console.ReadLine(), out age);
}
string Purpose = "";
while (string.IsNullOrEmpty(Purpose))
{
    Console.WriteLine("Purpose Of Your Visit ");
    Purpose = Console.ReadLine();
}
int nperson = 0;
while (nperson <= 0)
{
    Console.WriteLine("Enter number of visitors :");
    bool validnperson= int.TryParse(Console.ReadLine(), out nperson);
}

string indatetime=DateTime.Now.ToString();

string status= "In";
string outdatetime = "";
while (status == "In")
{
    Console.WriteLine("Is Visitor in?");
    string answer = Console.ReadLine();
    if (answer == "no" || answer == "No" || answer == "NO")
    {
        status="out";
        outdatetime=DateTime.Now.ToString();
    }
    
}

Console.WriteLine($"Firstname: {firstname} ");
Console.WriteLine($"Lastname: {lastname} ");
Console.WriteLine($"Age: {age} ");
Console.WriteLine($"Purpose: {Purpose} ");
Console.WriteLine($"Number of Person: {nperson} ");
Console.WriteLine($"Entry Time: {indatetime} ");
Console.WriteLine($"Exit Time: {outdatetime} ");
