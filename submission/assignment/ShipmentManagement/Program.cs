using System;
using System.Text;
using System.Globalization;
string Plural(int value, string unit) => value == 1 ? $"{value} {unit}" : $"{value} {unit}s";

StringBuilder list = new StringBuilder();
int count = 0, scheduled = 0, inTransit = 0, overdue = 0, onTime = 0, late = 0;
TimeSpan totalTrip = TimeSpan.Zero;
bool again = true;

while (again)
{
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

// Task 03
string origin;
while (true)
{
    Console.Write("Origin: ");
    origin = (Console.ReadLine() ?? "").Trim().ToLower() switch
    {
        "berlin" => "Berlin",
        "cairo" => "Cairo",
        "dubai" => "Dubai",
        _ => ""
    };

    if (origin != "") break;
    Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
}
string destination;
while (true)
{
    Console.Write("Destination: ");
    destination = (Console.ReadLine() ?? "").Trim().ToLower() switch
    {
        "berlin" => "Berlin",
        "cairo" => "Cairo",
        "dubai" => "Dubai",
        _ => ""
    };
    if (destination == "")
        Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
    else if (destination == origin)
        Console.WriteLine("Destination must be different from origin.");
    else break;
}
string category;
while (true)
{
    Console.Write("Category (Express / Standard / Heavy Cargo): ");
    category = (Console.ReadLine() ?? "").Trim().ToLower() switch
    {
        "express" => "Express",
        "standard" => "Standard",
        "heavy cargo" => "Heavy Cargo",
        _ => ""
    };
    if (category != "") break;
    Console.WriteLine("Unknown category.");
}

// Task 04
string originZoneId = origin == "Berlin" ? "Europe/Berlin"
    : origin == "Cairo" ? "Africa/Cairo"
    : "Asia/Dubai";
TimeZoneInfo originZone = TimeZoneInfo.FindSystemTimeZoneById(originZoneId);

DateTime registered;
while (true)
{
    Console.Write("Registration date (yyyy-MM-dd): ");
    string date = (Console.ReadLine() ?? "").Trim();
    Console.Write("Registration time (HH:mm): ");
    string time = (Console.ReadLine() ?? "").Trim();
    if (!DateTime.TryParseExact(date + " " + time, "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out registered))
        Console.WriteLine("Invalid date or time.");
    else if (originZone.IsInvalidTime(registered))
        Console.WriteLine("This time does not exist. Enter another time.");
    else if (originZone.IsAmbiguousTime(registered))
        Console.WriteLine("This time happens twice. Enter another time.");
    else break;
}

// Task 05
bool IsWorkingDay(string city, DateTime day)
{
    DayOfWeek d = day.DayOfWeek;
    if (city == "Berlin") return d != DayOfWeek.Saturday && d != DayOfWeek.Sunday;
    if (city == "Cairo") return d != DayOfWeek.Friday && d != DayOfWeek.Saturday;
    return d != DayOfWeek.Sunday;
}
TimeSpan opening = TimeSpan.FromHours(origin == "Cairo" ? 9 : 8);
TimeSpan cutoff = TimeSpan.FromHours(origin == "Berlin" ? 15 : origin == "Cairo" ? 14 : 16);
DateTime dispatch;
if (IsWorkingDay(origin, registered) && registered.TimeOfDay < opening)
    dispatch = registered.Date + opening;
else if (IsWorkingDay(origin, registered) && registered.TimeOfDay <= cutoff)
    dispatch = registered;
else
{
    DateTime next = registered.Date.AddDays(1);
    while (!IsWorkingDay(origin, next))
        next = next.AddDays(1);
    dispatch = next + opening;
}
string destinationZoneId = destination == "Berlin" ? "Europe/Berlin"
    : destination == "Cairo" ? "Africa/Cairo"
    : "Asia/Dubai";
TimeZoneInfo destinationZone = TimeZoneInfo.FindSystemTimeZoneById(destinationZoneId);
DateTime dispatchUtc = TimeZoneInfo.ConvertTimeToUtc(dispatch, originZone);
DateTime dispatchAtDestination = TimeZoneInfo.ConvertTimeFromUtc(dispatchUtc, destinationZone);

// Task 06
int deliveryDays = category == "Express" ? 1 : category == "Standard" ? 3 : 5;
TimeSpan closing = TimeSpan.FromHours(destination == "Berlin" ? 17 : destination == "Cairo" ? 16 : 18);

DateTime deadline = dispatchAtDestination.Date;
int counted = 0;
while (counted < deliveryDays)
{
    deadline = deadline.AddDays(1);
    if (IsWorkingDay(destination, deadline))
        counted++;
}
deadline += closing;
DateTime deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(deadline, destinationZone);

// Task 07
DateTime now = new DateTime(2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);
bool isDelivered = false;
DateTime delivered = default;
DateTime deliveredUtc = default;
while (true)
{
    Console.Write("Delivered? (Y/N): ");
    string answer = (Console.ReadLine() ?? "").Trim().ToUpper();
    if (answer == "N") break;
    if (answer != "Y") continue;
    if (dispatchUtc > now)
    {
        Console.WriteLine("Delivery time is not possible.");
        continue;
    }
    while (!isDelivered)
    {
        Console.Write("Actual delivery (yyyy-MM-dd HH:mm): ");
        string input = (Console.ReadLine() ?? "").Trim();
        if (!DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out delivered))
            Console.WriteLine("Invalid date or time.");
        else if (destinationZone.IsInvalidTime(delivered))
            Console.WriteLine("This time does not exist. Enter another time.");
        else if (destinationZone.IsAmbiguousTime(delivered))
            Console.WriteLine("This time happens twice. Enter another time.");
        else
        {
            deliveredUtc = TimeZoneInfo.ConvertTimeToUtc(delivered, destinationZone);
            if (deliveredUtc < dispatchUtc || deliveredUtc > now)
                Console.WriteLine("Delivery time is not possible.");
            else
                isDelivered = true;
        }
    }
    break;
}
string status;
if (isDelivered)
    status = deliveredUtc <= deadlineUtc ? "Delivered on Time" : "Delivered Late";
else if (dispatchUtc > now)
    status = "Scheduled";
else
    status = now <= deadlineUtc ? "In Transit" : "Overdue";

TimeSpan trip = isDelivered ? deliveredUtc - dispatchUtc : TimeSpan.Zero;

// Task 08
string Line(string label, string value) => $"{label.PadRight(16)} : {value}";
const string format = "yyyy-MM-dd HH:mm";
string bar = new string('=', 40);
StringBuilder report = new StringBuilder();
report.AppendLine(bar);
report.AppendLine(" SHIPMENT REPORT");
report.AppendLine(bar);
report.AppendLine(Line("Reference", reference));
report.AppendLine(Line("Customer", customer));
report.AppendLine(Line("Route", $"{origin} to {destination}"));
report.AppendLine(Line("Category", category));
report.AppendLine(Line("Registered", $"{registered.ToString(format)} ({origin})"));
report.AppendLine(Line("Dispatch", $"{dispatch.ToString(format)} ({origin})"));
report.AppendLine(Line("Dispatch UTC", $"{dispatchUtc.ToString(format)} UTC"));
report.AppendLine(Line("Destination Time", $"{dispatchAtDestination.ToString(format)} ({destination})"));
report.AppendLine(Line("Deadline", $"{deadline.ToString(format)} ({destination})"));
report.AppendLine(Line("Delivered", isDelivered
    ? $"{delivered.ToString(format)} ({destination})"
    : "not delivered yet"));

if (isDelivered)
    report.AppendLine(Line("Trip Time",
        $"{Plural(trip.Days, "day")}, {Plural(trip.Hours, "hour")}, {Plural(trip.Minutes, "minute")}"));

report.AppendLine(Line("Status", status));
report.AppendLine(bar);
Console.WriteLine(report.ToString());

// Task 09
count++;
list.AppendLine($"{count}. {reference} | {customer} | {origin} to {destination} | {status}");

if (status == "Scheduled") scheduled++;
else if (status == "In Transit") inTransit++;
else if (status == "Overdue") overdue++;
else if (status == "Delivered on Time") onTime++;
else late++;

totalTrip += trip;

while (true)
{
    Console.Write("Process another shipment? (Y/N): ");
    string more = (Console.ReadLine() ?? "").Trim().ToUpper();
    if (more == "Y") break;
    if (more == "N") { again = false; break; }
}
}

list.Insert(0, $"SHIPMENTS TODAY: {count}{Environment.NewLine}");

string average = "N/A";
if (onTime + late > 0)
{
    TimeSpan a = TimeSpan.FromTicks(totalTrip.Ticks / (onTime + late));
    average = $"{Plural(a.Days, "day")}, {Plural(a.Hours, "hour")}, {Plural(a.Minutes, "minute")}";
}

list.AppendLine($"{"Scheduled",-17} : {scheduled}");
list.AppendLine($"{"In Transit",-17} : {inTransit}");
list.AppendLine($"{"Overdue",-17} : {overdue}");
list.AppendLine($"{"Delivered on Time",-17} : {onTime}");
list.AppendLine($"{"Delivered Late",-17} : {late}");
list.AppendLine($"{"Average trip time",-17} : {average}");

Console.WriteLine(list.ToString());