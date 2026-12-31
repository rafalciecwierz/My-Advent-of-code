// 2026/day07/PART 1
// FIND THE SHOVEL THANKS TO ELVES
string[] instructionLines = File.ReadAllLines("task7.input.txt");

Dictionary<string, List<Instruction>> instructionTree = new Dictionary<string, List<Instruction>>();

void ParseInstructionLines(string[] input, Dictionary<string, List<Instruction>> instructionTree)
{
  foreach (string line in input)
  {
    string node = line.Split(" ").First();
    Instruction newInstruction;

    if (line.Contains("is between"))
    {
      var children = line.Split("is between")[1].Split("and");
      newInstruction = new Instruction(children[0].Trim(), children[1].Trim(), null);
    }
    else if (line.Contains("from"))
    {
      var children = line.Split(" ");
      var numbers = children[2].Split(",");
      newInstruction = new Instruction(children.Last(), null, (int.Parse(numbers[0]), int.Parse(numbers[1])));
    }
    else if (line.Contains("is at"))
    {
      var numbers = line.Split(" ").Last().Split(",");
      newInstruction = new Instruction(null, null, (int.Parse(numbers[0]), int.Parse(numbers[1])));
    }
    else
    {
      throw new FormatException($"Wronk bonk at line: {line}");
    }

    if (!instructionTree.ContainsKey(node))
    {
      instructionTree.Add(node, [newInstruction]);
    }
    else
    {
      instructionTree[node].Add(newInstruction);
    }
  }

}

(int, int)? CalculatePathToNode(string node, Dictionary<string, List<Instruction>> instructionTree)
{
  (int, int)? coords = null;

  if (!instructionTree.ContainsKey(node))
  {
    return null;
  }

  var nodeData = instructionTree[node];

  foreach (var instruction in nodeData)
  {
    if (instruction.ChildOne != null && instruction.ChildTwo != null)
    {
      (int, int)? childOne = CalculatePathToNode(instruction.ChildOne, instructionTree);
      (int, int)? childTwo = CalculatePathToNode(instruction.ChildTwo, instructionTree);

      if (childOne != null && childTwo != null)
      {
        coords = ((childOne.Value.Item1 + childTwo.Value.Item1) / 2, (childOne.Value.Item2 + childTwo.Value.Item2) / 2);
      }
    }
    else if (instruction.ChildOne != null && instruction.ChildTwo == null)
    {
      (int, int)? childOne = CalculatePathToNode(instruction.ChildOne, instructionTree);

      if (childOne != null)
      {
        coords = (childOne.Value.Item1 + instruction.Vector.Value.Item1, childOne.Value.Item2 + instruction.Vector.Value.Item2);
      }
    }
    else if (instruction.Vector != null)
    {

      int x = instruction.Vector.Value.Item1;
      int y = instruction.Vector.Value.Item2;
      coords = (x, y);
    }
  }

  return coords;
}

ParseInstructionLines(instructionLines, instructionTree);
Console.WriteLine($"COORDS OF SHOVEL: {CalculatePathToNode("SHOVEL", instructionTree)}");

// For part 2 - now working now
Console.WriteLine($"COORDS OF X: {CalculatePathToNode("X", instructionTree)}");

record Instruction(string? ChildOne, string? ChildTwo, (int, int)? Vector);
