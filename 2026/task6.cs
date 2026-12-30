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

// Solution
// PopulateTheDictionary(cableConnections, cableMap);
// Console.WriteLine(PeelTheOnion(cableMap));


// PART 2

// Now we populate the dictionary once again to know the connections
// Then we find any corner of the square and it will be ours (0,0)
// Then we go in one direction at the edge of the square so we fill the row
// Then we create the rest of the rows one by one by picking the unused neighbor from the first row

SortedDictionary<int, (int, int)> idCoordinatesMap = new SortedDictionary<int, (int, int)>();

void FillCoordinatesMap(SortedDictionary<int, (int, int)> coordMap, SortedDictionary<int, HashSet<int>> cableMap)
{
  // Fill the first row
  List<int> lastRow = [];
  int lastId = cableMap.First(item => item.Value.Count == 2).Key;
  coordMap.Add(lastId, (0, 0));
  lastRow.Add(lastId);
  int nextId = cableMap[lastId].First();
  coordMap.Add(nextId, (0, 1));
  lastRow.Add(nextId);
  int column = 2;
  bool reachedCorner = false;

  while (!reachedCorner)
  {
    foreach (var item in cableMap[nextId])
    {
      if (cableMap[item].Count == 2 && item != lastId)
      {
        coordMap.Add(item, (0, column));
        lastRow.Add(item);
        reachedCorner = true;
        break;
      }
      else if (cableMap[item].Count < 4 && item != lastId)
      {
        lastId = nextId;
        nextId = item;
        coordMap.Add(nextId, (0, column));
        lastRow.Add(nextId);
        column++;
        break;
      }
    }
  }

  int rowCount = cableMap.Count / coordMap.Count;

  //  FILL THE REST OF THE ROWS
  for (int row = 1; row < rowCount; row++)
  {
    List<int> upcomingLastRow = [];
    int tempColumn = 0;

    foreach (var lastRowID in lastRow)
    {
      foreach (var id in cableMap[lastRowID])
      {
        if (!coordMap.ContainsKey(id))
        {
          coordMap.Add(id, (row, tempColumn));
          upcomingLastRow.Add(id);
          tempColumn++;
          break;
        }
      }
    }

    lastRow = upcomingLastRow;
  }

  // foreach (var item in coordMap)
  // {
  //   Console.WriteLine($"Key:{item.Key} Value: {item.Value}");
  // }

  Console.WriteLine(coordMap.Count == cableMap.Count);
}

PopulateTheDictionary(cableConnections, cableMap);
FillCoordinatesMap(idCoordinatesMap, cableMap);
Console.WriteLine($"ID: 2026{idCoordinatesMap[2026]}");
Console.WriteLine($"New X is X + 20: {idCoordinatesMap[2026].Item1 + 20}");
Console.WriteLine($"New Y is 41 - col + 25 so 66 - col: {66 - idCoordinatesMap[2026].Item2}");
