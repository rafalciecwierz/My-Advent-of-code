// 2026/day03/PART 1
// calculate squares in 2D space
var map = File.ReadAllLines("task3.input.txt");


bool IsTree(string[] map, int row, int col)
{
  return (
    row >= 0 && row < map.Length
    && col >= 0 && col < map[0].Length
    && map[row][col] == '#'
  );
}

bool IsSquare(string[] map, int row, int col, int dx, int dy)
{
  return (
    IsTree(map, row + dy, col + dx)
    && IsTree(map, row + dx + dy, col + dx - dy)
    && IsTree(map, row + dx, col - dy)
  );
}

// go line by line from left to right
// on every step create square and asses its correctness for every square size.
int CalculateSquares(string[] map)
{
  int rowSize = map.Length;
  int columnSize = map[0].Length;
  int count = 0;

  for (int row = 0; row < rowSize; row++)
  {
    for (int col = 0; col < columnSize; col++)
    {
      if (IsTree(map, row, col))
      {
        for (int size = 1; size + col < columnSize && size + row < rowSize; size++)
        {
          if (IsSquare(map, row, col, size, 0))
          {
            count++;
          }
        }
      }
    }
  }
  return count;
}

// CalculateSquares([".##..", ".##.#", ".....", "#.##.", "..##."]);
Console.WriteLine($"# CalculateSquares count: {CalculateSquares(map)}");


int CalculateKickedSquares(string[] map)
{
  int rowSize = map.Length;
  int columnSize = map[0].Length;
  int count = 0;

  for (int row = 0; row < rowSize; row++)
  {
    for (int col = 0; col < columnSize; col++)
    {
      if (IsTree(map, row, col))
      {
        for (int dx = 1; col + dx < columnSize; dx++)
        {
          for (int dy = 1; row + dy + dx < rowSize; dy++)
          {
            if (IsSquare(map, row, col, dx, dy))
            {
              count++;
            }
          }
        }
      }
    }
  }
  return count;
}

Console.WriteLine($"# CalculateKickedSquares count: {CalculateKickedSquares(map)}");

Console.WriteLine($"# All squares count: {CalculateSquares(map) + CalculateKickedSquares(map)}");