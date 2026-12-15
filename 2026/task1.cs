// 2026/day01/PART 1
//most common id
var lines = File.ReadAllLines("task1.input.txt");

long MultiplyKeys(IEnumerable<KeyValuePair<int, int>> pairs)
{
  long result = 1;
  foreach (var newPair in pairs)
  {
    result *= newPair.Key;
  }

  return result;
}

// Creating a dictionary
Dictionary<int, int> dict = new Dictionary<int, int>();

foreach (var line in lines)
{
  int boxId = int.Parse(line);
  var hasKeyWithBoxId = dict.ContainsKey(boxId);
  if (hasKeyWithBoxId)
  {
    ++dict[boxId];
  }
  else
  {
    dict.Add(boxId, 1);
  }
}

var sortedPairs = dict.OrderByDescending(item => item.Value).Take(3);
long part1Result = MultiplyKeys(sortedPairs);

Console.WriteLine($"Part 1 result: {part1Result}");


// 2026/day01/PART 2
// least common id
var ascendingSortedPairs = dict.OrderBy(item => item.Value).Take(3);
long part2Result = MultiplyKeys(ascendingSortedPairs);

Console.WriteLine($"Part 2 result: {part2Result}");