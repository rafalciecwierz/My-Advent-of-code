// 2026/day04/PART 1
// scan the barcode and calculate minimal pattern for it
var barcodeLines = File.ReadAllLines("task4.input.txt");

bool IsGroupClean(string text)
{
  string uniqueText = string.Concat(text.Distinct());

  if (uniqueText.Length == 1)
  {
    return true;
  }
  else if (uniqueText.Length == 2)
  {
    return uniqueText.Contains('?');
  }
  else
  {
    return false;
  }
}

int GetMinimalBarcodeSize(string code)
{
  for (int keySize = 1; keySize <= code.Length; keySize++)
  {
    int keySizeCleanGroups = 0;

    for (int groupIndex = 0; groupIndex < keySize; groupIndex++)
    {
      string groupKey = "";

      for (int i = groupIndex; i < code.Length; i += keySize)
      {
        groupKey += code[i];
      }

      if (!IsGroupClean(groupKey)) break;
      keySizeCleanGroups++;
    }

    if (keySizeCleanGroups == keySize) return keySize;
  }
  return 0;
}

int BarcodeKeySummary(string[] barcodeLines)
{
  int summary = 0;

  foreach (var barcode in barcodeLines)
  {
    summary += GetMinimalBarcodeSize(barcode);
  }

  return summary;
}

// PART 1
Console.WriteLine($"Count bar code sizes: {BarcodeKeySummary(barcodeLines)}");

// PART 2
Console.WriteLine($"HUGE BARCODE KEY SIZE: {GetMinimalBarcodeSize(string.Concat(barcodeLines))}");