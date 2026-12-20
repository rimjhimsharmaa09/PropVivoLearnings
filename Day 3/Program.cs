//   int attendance=80;
//  if (attendance >= 75)
// {
//     Console.WriteLine("can give exam");
//  }
//  else
//  {
//  Console.WriteLine("cannot give exam");
//  }


// int age = 20 ;
// Console.WriteLine($"Age is {age}");


// for(int i = 1; i<=3 ;i++)
// {
//   Console.WriteLine($"learning {i}");
// }

// var battery = 10 ;
// while (battery > 0)
// {
//   Console.WriteLine($"Your battery percentage is {battery}");
//   battery--;
// }

// var battery = 0;
// while(battery <= 10)
// {
//   Console.WriteLine($"Your battery percentage {battery}");
//   battery++;
// }

// string[] squads = {"quantum compilers","stark stack","binary marvels","vibranium core"};
// foreach(string squad in squads)
// {
//   Console.WriteLine(squad);
// }

// int[] count = {1,2,3,4,5,6,7,8,9,10};
// foreach(int i in count)
// {
//   Console.WriteLine($"{i} x 4 = {i*4}");
// }

// string[] Animals ={"genda","kabootar","neelgaay","lakadbaggha","daryayighoda"};
// foreach(string Animal in Animals)
// {if (Animal=="neelgaay")
//  {Console.WriteLine(Animal);}
// }


// Console.WriteLine("Enter Your Name");
// string? name = Console.ReadLine();  //string? can accept null values ,normal string will show error if user keeps it null
// Console.WriteLine("Enter Your birthyear");
// bool isvalid = int.TryParse(Console.ReadLine(),out int birthyear);


// Console.WriteLine(name);
// Console.WriteLine(birthyear);
// Console.WriteLine(isvalid);

// using System.Runtime.InteropServices;
// using Microsoft.VisualBasic;

var attempt = 3;

start:
Console.WriteLine("enter your name");
string? name = Console.ReadLine();
if (string.IsNullOrEmpty(name))
{
  attempt--;
  if (attempt == 0)
  {
    goto attemptcompleted;
  }
  else
  {
    Console.WriteLine($"{attempt}left");
  }
    goto start;
}
year:
Console.WriteLine("Enter Your Birthyear");
bool ifvalid= int.TryParse(Console.ReadLine(), out int birthyear);

Print:
Console.WriteLine(name);
Console.WriteLine(birthyear);
goto End;

attemptcompleted: 
    Console.WriteLine("OO Stree Kal AANA");

    End:
    Console.WriteLine("THANK YOU");


