// List<string> names = ["Elis", "Teo"];


// names.Add("Karim");
// Console.WriteLine("Skriv namnet på en lärare");
// string svarLärare = Console.ReadLine() ?? string.Empty;
// names.Add(svarLärare);

// Console.Clear();


// foreach (string name in names)
// {
//     Console.WriteLine(name);
// }

// // for (int i = 0; i < names.Count; i++)
// // {
// //       Console.WriteLine(names[i]);
// // }



//  Console.ReadLine();







List<string> namesPoints = ["Elis: 10000", "Anton: 5000", "Teo: 2500", "Oscar: 15000"];
// List<int> points = [10000, 5000, 2500, 15000];

Console.WriteLine("Hur många namn och points vill du Skriva in?");
int NumberOfPoints = 0;
string svarNumb = Console.ReadLine() ?? string.Empty;
int.TryParse(svarNumb, out NumberOfPoints);


for (int i = 0; i < NumberOfPoints; i++)
{
    Console.WriteLine("Skriv en person");
    string svarName = Console.ReadLine() ?? string.Empty;

    while (svarName.Length == 0 || int.TryParse(svarName, out int notRight))
    {
        Console.WriteLine("Fel svar, Försök igen");
        svarName = Console.ReadLine() ?? string.Empty;
        
    }


    Console.WriteLine("Skriv antalet points denna person har");
    string svarPoints = Console.ReadLine() ?? string.Empty; 

    while (svarPoints.Length == 0 || !int.TryParse(svarPoints, out int notRight))
    {
        Console.WriteLine("Fel svar, Försök igen");
        svarPoints = Console.ReadLine() ?? string.Empty;

    }
    

    namesPoints.Add($"{svarName}: {svarPoints}");

}

foreach (string namepoint in namesPoints)
{
    Console.WriteLine(namepoint);
}


Console.ReadLine();
