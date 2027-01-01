// 2026/day07/PART 1
// FIND THE SHOVEL THANKS TO ELVES
using System.Text;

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

// The problem is tha we are looking in one direction at once in the tree.
// We need to change the approach and look at every line at once.
// First we gonna make an equation for every line in the input.
// We will treat the problem like solving the equations with the Gauss elimination algorithm
// After the elimination we will try to reach to the desired node

Dictionary<string, int> columnOf = new Dictionary<string, int>();

void PopulateTheMatrixColumns(
  Dictionary<string, int> columnOf,
  Dictionary<string, List<Instruction>> instructionTree
  )
{
  foreach (var item in instructionTree)
  {
    columnOf.TryAdd(item.Key, columnOf.Count);

    foreach (var instruction in item.Value)
    {
      if (instruction.ChildOne != null)
      {
        columnOf.TryAdd(instruction.ChildOne, columnOf.Count);
      }
      if (instruction.ChildTwo != null)
      {
        columnOf.TryAdd(instruction.ChildTwo, columnOf.Count);
      }
    }
  }
}

void PopulateTheMatrixRows(
  Dictionary<string, int> columnOf,
  Dictionary<string, List<Instruction>> instructionTree,
  double[,] equationMatrix,
  double[] rhsX,
  double[] rhsY
  )
{
  int row = 0;
  foreach (var item in instructionTree)
  {
    int columnToInsert = columnOf[item.Key];

    foreach (var instruction in item.Value)
    {
      if (instruction.ChildOne != null && instruction.ChildTwo != null)
      {
        // Between
        equationMatrix[row, columnToInsert] = 2;
        equationMatrix[row, columnOf[instruction.ChildOne]] = -1;
        equationMatrix[row, columnOf[instruction.ChildTwo]] = -1;
      }
      else if (instruction.ChildOne != null && instruction.ChildTwo == null)
      {
        // From
        equationMatrix[row, columnToInsert] = 1;
        equationMatrix[row, columnOf[instruction.ChildOne]] = -1;
        rhsX[row] = instruction.Vector.Value.Item1;
        rhsY[row] = instruction.Vector.Value.Item2;
      }
      else if (instruction.ChildOne == null && instruction.ChildTwo == null)
      {
        // AT
        equationMatrix[row, columnToInsert] = 1;
        rhsX[row] = instruction.Vector.Value.Item1;
        rhsY[row] = instruction.Vector.Value.Item2;
      }
      row++;
    }
  }

}

void PrintRow(
  int row,
  double[,] equationMatrix,
  Dictionary<string, int> columnOf,
  double[] rhsX,
  double[] rhsY
  )
{
  var sb = new StringBuilder();
  sb.Append($"Row: {row} - ");

  for (int i = 0; i < equationMatrix.GetLength(1); i++)
  {
    if (equationMatrix[row, i] != 0)
    {
      sb.Append($"{columnOf.First(item => item.Value == i).Key}: {equationMatrix[row, i]}, ");
    }
  }

  sb.Append($"| {rhsX[row]}, {rhsY[row]}");
  Console.WriteLine(sb.ToString());
}

void GaussJordan(double[,] matrix, double[] rhsX, double[] rhsY)
{
  int rows = matrix.GetLength(0);
  int cols = matrix.GetLength(1);
  const double eps = 1e-9;
  int pivotRow = 0;

  for (int col = 0; col < cols && pivotRow < rows; col++)
  {
    int bestRow = pivotRow;
    for (int r = pivotRow + 1; r < rows; r++)
    {
      if (Math.Abs(matrix[r, col]) > Math.Abs(matrix[bestRow, col]))
      {
        bestRow = r;
      }
    }

    if (Math.Abs(matrix[bestRow, col]) < eps)
    {
      continue;
    }

    for (int c = 0; c < cols; c++)
    {
      (matrix[bestRow, c], matrix[pivotRow, c]) = (matrix[pivotRow, c], matrix[bestRow, c]);
    }
    (rhsX[bestRow], rhsX[pivotRow]) = (rhsX[pivotRow], rhsX[bestRow]);
    (rhsY[bestRow], rhsY[pivotRow]) = (rhsY[pivotRow], rhsY[bestRow]);

    double pivot = matrix[pivotRow, col];
    for (int c = 0; c < cols; c++)
    {
      matrix[pivotRow, c] /= pivot;
    }
    rhsX[pivotRow] /= pivot;
    rhsY[pivotRow] /= pivot;

    for (int r = 0; r < rows; r++)
    {
      if (r == pivotRow) continue;

      double factor = matrix[r, col];
      if (Math.Abs(factor) < eps) continue;

      for (int c = 0; c < cols; c++)
      {
        matrix[r, c] -= factor * matrix[pivotRow, c];
      }
      rhsX[r] -= factor * rhsX[pivotRow];
      rhsY[r] -= factor * rhsY[pivotRow];
    }

    pivotRow++;
  }
}

void FindAndPrintXRow(
  double[,] matrix,
  Dictionary<string, int> columnOf,
  double[] rhsX,
  double[] rhsY
  )
{
  int columnOfX = columnOf["X"];
  int finalRow = 0;

  for (int i = 0; i < matrix.GetLength(0); i++)
  {
    if (matrix[i, columnOfX] == 1)
    {
      finalRow = i;
      Console.WriteLine($"FOUND: {i}");
    }
  }

  PrintRow(finalRow, matrix, columnOf, rhsX, rhsY);
}


// Calling the solution
PopulateTheMatrixColumns(columnOf, instructionTree);
int equationsCount = instructionTree.Sum(item => item.Value.Count);
double[,] equationMatrix = new double[equationsCount, columnOf.Count];
double[] rhsX = new double[equationsCount];
double[] rhsY = new double[equationsCount];

PopulateTheMatrixRows(
  columnOf,
  instructionTree,
  equationMatrix,
  rhsX,
  rhsY
  );

// Reduce the matrix
GaussJordan(equationMatrix, rhsX, rhsY);
FindAndPrintXRow(equationMatrix, columnOf, rhsX, rhsY);


record Instruction(string? ChildOne, string? ChildTwo, (int, int)? Vector);
