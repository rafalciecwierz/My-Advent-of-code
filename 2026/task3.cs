// 2026/day03/PART 1
// calculate squares in 2D space
var map = File.ReadAllLines("task3.input.txt");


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
      if (map[row][col] == '#')
      {
        for (int size = 1; size + col < columnSize && size + row < rowSize; size++)
        {
          if (
            map[row][col + size] == '#'
            && map[row + size][col] == '#'
            && map[row + size][col + size] == '#'
          )
          {
            count++;
          }
        }
      }
    }
  }

  Console.WriteLine($"# count: {count}");
  return count;
}

// CalculateSquares([".##..", ".##.#", ".....", "#.##.", "..##."]);
CalculateSquares(map);