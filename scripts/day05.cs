#!/usr/bin/env -S dotnet --
#:include helpers/startup.cs
#:include helpers/input.cs

using System.Threading.Tasks.Dataflow;

var input = Helpers.Startup.Run("""
[9] [*9] [/2] [1->9] [oct] [bksp]
""");

List<Button> buttons = ParseButtons(input[0]);

int sum = RunMicrowave(buttons);

System.Console.WriteLine($"The sum of every number reachable in at most three button presses is {sum}\n");

sum = RunMicrowave2(buttons);

System.Console.WriteLine($"The sum of every number reachable in any number of button presses is {sum}\n");

int RunMicrowave(List<Button> buttons)
{
	HashSet<int> results = new();

	void RecurseButtons(int current, int depth)
	{
		results.Add(current);

		if (depth == 3)
			return;
		
		foreach (var btn in buttons)
		{
			int r = PressButton(current, btn);

			RecurseButtons(r, depth + 1);
		}
	}

	RecurseButtons(0, 0);

	return results.Sum();
}

int RunMicrowave2(List<Button> buttons)
{
	HashSet<int> results = new();
	Queue<int> q = new();

	q.Enqueue(0);

	while (q.Count > 0)
	{
		int current = q.Dequeue();

		foreach (Button btn in buttons)
		{
			int r = PressButton(current, btn);

			if (r > 9999)
				continue;

			if (results.Add(r))
				q.Enqueue(r);
		}
	}

	return results.Sum();
}

int PressButton(int current, Button btn)
{
	return btn.Operation switch
	{
		Operation.Append => current * 10 + btn.A!.Value,
		Operation.Multiply => current * btn.A!.Value,
		Operation.Divide => current / btn.A!.Value,
		Operation.Octal => int.Parse(Convert.ToString(current, 8)),
		Operation.Backspace => current / 10,
		_ => int.Parse(
			current.ToString().Replace((char)('0' + btn.A!.Value), (char)('0' + btn.B!.Value))
		)
	};
}


List<Button> ParseButtons(string input)
{
	var result = new List<Button>();

	var btns = input.Split().Select(btn => btn[1..^1]).ToList();

	foreach (string btn in btns)
	{
		if (btn.Length == 1 && char.IsDigit(btn[0]))
			result.Add(new Button(Operation.Append, int.Parse(btn), null));
		else if (btn[0] == '*')
			result.Add(new Button(Operation.Multiply, int.Parse(btn[1].ToString()), null));
		else if (btn[0] == '/')
			result.Add(new Button(Operation.Divide, int.Parse(btn[1].ToString()), null));
		else if (btn == "oct")
			result.Add(new Button(Operation.Octal, null, null));
		else if (btn == "bksp")
			result.Add(new Button(Operation.Backspace, null, null));
		else
			result.Add(new Button(Operation.Replace, int.Parse(btn[0].ToString()), int.Parse(btn[3].ToString())));
	}

	return result;
}

record Button(Operation Operation, int? A, int? B);

enum Operation
{
	Append,
	Multiply,
	Divide,
	Replace,
	Octal,
	Backspace
}

