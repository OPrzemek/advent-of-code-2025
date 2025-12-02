// Part One

// int dial = 50; // initial dial position
// int password = 0;

// StreamReader sr = new StreamReader("C:\\Users\\emdem\\OneDrive\\Pulpit\\advent-of-code-2025\\day1\\input.txt");
// string line = sr.ReadLine();

// while (line != null)
// {

//     bool turnLeft = line[0] == 'L' ? true : false;
//     int degrees = int.Parse(line.Substring(1));
//     dial = turnLeft ? (dial - degrees + 100) % 100 : (dial + degrees) % 100;
//     if (dial == 0) password++;
//     line = sr.ReadLine();
// }

// Console.WriteLine("Wynik: {0}", password);

// Part Two
int dial = 50; // initial dial position
int password = 0;

StreamReader sr = new StreamReader("C:\\Users\\emdem\\OneDrive\\Pulpit\\advent-of-code-2025\\day1\\input.txt");
string line = sr.ReadLine();

while (line != null)
{

    bool turnLeft = line[0] == 'L' ? true : false;
    int degrees = int.Parse(line.Substring(1));
    for (int i = 0; i < degrees; i++)
    {
        dial += turnLeft ? -1 : 1;
        if (dial == -1 && turnLeft)
        {
            dial = 99;
            password++;
        }
        if (dial == 100 && !turnLeft)
        {
            dial = 0;
            password++;
        }
    }
    if (turnLeft && dial == 0 && degrees < 100) password++;
    Console.WriteLine(dial);
    line = sr.ReadLine();
}

Console.WriteLine("Wynik: {0}", password);