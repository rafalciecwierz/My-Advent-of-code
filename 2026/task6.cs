// 2026/day06/PART 1
// untangle the cables and find the one in the middle
string[] cableConnections = File.ReadAllLines("task6.input.txt");

// We make Map with key ID and HashSet<ID> of siblings
// Then we pill the Onion by removing all the ID from the farthest layer
// We do it until we have just one element or 3x3 net cause there will be one ID with 4 siblings

SortedDictionary<int, HashSet<int>> cableMap = new SortedDictionary<int, HashSet<int>>();

void PopulateTheDictionary(string[] input, SortedDictionary<int, HashSet<int>> map)
{
  foreach (string connectionInfo in input)
  {
    string[] parts = connectionInfo.Split("-");
    int leftNode = int.Parse(parts[0]);
    string[] rightNodes = parts[1].Split(",");
    map.TryAdd(leftNode, new HashSet<int>());

    foreach (string rightNode in rightNodes)
    {
      int newNode = int.Parse(rightNode);
      map[leftNode].Add(newNode);

      if (!map.ContainsKey(newNode))
      {
        map.Add(newNode, new HashSet<int>());
      }

      map[newNode].Add(leftNode);
    }
  }

}

int PeelTheOnion(SortedDictionary<int, HashSet<int>> map)
{
  while (map.Count > 1)
  {
    List<int> idsToErase = [];

    // Get all id which should be deleted
    foreach (var pair in map)
    {
      if (pair.Value.Count < 4)
      {
        idsToErase.Add(pair.Key);
      }
    }

    // Remove all the nodes from keys and hashSet values
    foreach (var id in idsToErase)
    {

      foreach (var neighborId in map[id])
      {
        map[neighborId].Remove(id);
      }

      map.Remove(id);
    }
  }

  return map.First().Key;
}

PopulateTheDictionary(cableConnections, cableMap);
Console.WriteLine(PeelTheOnion(cableMap));
