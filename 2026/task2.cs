// 2026/day02/PART 1
// calculate steps on colors
var robotProgram = File.ReadAllText("task2.input.txt");

long CalculateSteps(string program)
{
  string colorWheel = "roygbv";
  int counter = 0;

  foreach (char letter in program)
  {
    do
    {
      ++counter;
    } while (colorWheel[counter % 6] != letter);
  }

  return counter;
}


// CalculateSteps("obbvb"); // 16
// CalculateSteps("roygbv"); // 11
Console.WriteLine(CalculateSteps(robotProgram));



// 2026/day02/PART 1
// sort the program for the longest route (greedy algorithm)

string SortRobotProgram(string program)
{
  string sortedWheel = "rvbgyo";
  return string.Concat(program.OrderBy(sortedWheel.IndexOf));
}


Console.WriteLine(CalculateSteps(SortRobotProgram(robotProgram)));
