// 2026/day05/PART 1
// scan the button and calculate all possible numbers from 3 presses
var buttonsLine = File.ReadAllText("task5.input.txt");


int Append(int input, int digit)
{
  if (input == 0) return digit;

  return int.Parse(input.ToString() + digit.ToString());
}

int Multiply(int input, int factor)
{
  return input * factor;
}


int Division(int input, int divider)
{
  return input / divider;
}

int Replace(int input, int from, int to)
{
  return int.Parse(input.ToString().Replace(from.ToString(), to.ToString()));
}

int ToOctal(int input)
{
  return int.Parse(Convert.ToString(input, 8));
}

int Backspace(int input)
{
  string inputAsText = input.ToString();

  if (inputAsText.Length == 1) return 0;

  return int.Parse(inputAsText.Substring(0, inputAsText.Length - 1));
}

// We remove [ ] brackets before inserting the button
int ParseButton(string button, int input)
{
  if (button.Contains("bksp")) return Backspace(input);
  if (button.Contains("oct")) return ToOctal(input);
  if (button.Contains("->")) return Replace(
    input,
    int.Parse(button[0].ToString()),
    int.Parse(button[button.Length - 1].ToString())
    );
  if (button.Contains("*")) return Multiply(input, int.Parse(button.Substring(1, button.Length - 1)));
  if (button.Contains("/")) return Division(input, int.Parse(button.Substring(1, button.Length - 1)));
  return Append(input, int.Parse(button));
}

string RemoveBrackets(string button)
{
  return button.Substring(1, button.Length - 2);
}

int CountThreeButtonPossibilities(string buttonLine)
{
  string[] buttons = buttonLine.Split(" ").Select(RemoveBrackets).ToArray();
  HashSet<int> numbersCollection = new HashSet<int>();

  foreach (string button in buttons)
  {
    foreach (string secondButton in buttons)
    {
      foreach (string thirdButton in buttons)
      {
        int newOutput = 0;
        newOutput = ParseButton(button, newOutput);
        numbersCollection.Add(newOutput);
        newOutput = ParseButton(secondButton, newOutput);
        numbersCollection.Add(newOutput);
        newOutput = ParseButton(thirdButton, newOutput);
        numbersCollection.Add(newOutput);
      }
    }
  }

  return numbersCollection.Sum();
}

// Console.Write(Division(18, 7));
// Console.Write(Multiply(0, 7));
// Console.WriteLine(Replace(808, 8, 6));
// Console.WriteLine(ToOctal(123));
// Console.WriteLine(ParseButton("/3", 133));
// Console.WriteLine(CountThreeButtonPossibilities(buttonsLine));


int CountAllButtonPossibilities(string buttonLine)
{
  string[] buttons = buttonLine.Split(" ").Select(RemoveBrackets).ToArray();
  HashSet<int> numbersCollection = new HashSet<int>();
  var numbersQueue = new Queue<int>();
  numbersQueue.Enqueue(0);

  while (numbersQueue.Count() != 0)
  {
    int input = numbersQueue.Dequeue();

    foreach (string button in buttons)
    {
      int newOutput = ParseButton(button, input);

      if (newOutput < 10000 && numbersCollection.Add(newOutput))
      {
        numbersQueue.Enqueue(newOutput);
      }
    }
  }

  return numbersCollection.Sum();
}

Console.WriteLine(CountAllButtonPossibilities(buttonsLine));