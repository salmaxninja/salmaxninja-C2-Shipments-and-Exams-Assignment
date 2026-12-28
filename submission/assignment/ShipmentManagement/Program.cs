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