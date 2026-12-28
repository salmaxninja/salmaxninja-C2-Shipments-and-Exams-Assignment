using System;
using System.Text;

// Task 01
string reference;
while (true)
{
    Console.Write("Shipment reference: ");
    reference = (Console.ReadLine() ?? "").Trim().ToUpper();

    bool valid = reference.Length == 7 && reference.StartsWith("SH-");
    for (int i = 3; valid && i < 7; i++)
    {
        if (reference[i] < '0' || reference[i] > '9')
            valid = false;
    }
    if (valid) break;
    Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
}

// Task 02
string customer;
while (true)
{
    Console.Write("Customer name: ");
    string input = (Console.ReadLine() ?? "").Trim().ToLower();
    StringBuilder name = new StringBuilder();
    bool valid = input.Length > 0;
    foreach (char c in input)
    {
        if (c == ' ')
        {
            if (name.Length > 0 && name[name.Length - 1] != ' ') name.Append(' ');
        }
        else if (char.IsLetter(c))
        {
            bool first = name.Length == 0 || name[name.Length - 1] == ' ';
            name.Append(first ? char.ToUpper(c) : c);
        }
        else valid = false;
    }
    customer = name.ToString();
    if (valid) break;
    Console.WriteLine("Invalid name. Use letters and spaces only.");
}