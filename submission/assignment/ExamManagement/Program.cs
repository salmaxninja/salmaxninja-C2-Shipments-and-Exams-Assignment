using System;
using System.Text;
using System.Globalization;

// Task 10
const string format = "yyyy-MM-dd HH:mm";
TimeZoneInfo germany = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
string title;
while (true)
{
    Console.Write("Exam title: ");
    title = (Console.ReadLine() ?? "").Trim();
    if (title != "") break;
    Console.WriteLine("Title cannot be empty.");
}
DateTime start;
while (true)
{
    Console.Write("Exam date in Germany (yyyy-MM-dd): ");
    string date = (Console.ReadLine() ?? "").Trim();
    Console.Write("Exam time in Germany (HH:mm): ");
    string time = (Console.ReadLine() ?? "").Trim();

    if (!DateTime.TryParseExact(date + " " + time, format,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out start))
        Console.WriteLine("Invalid date or time.");
    else if (germany.IsInvalidTime(start))
        Console.WriteLine("This time does not exist. Enter another time.");
    else if (germany.IsAmbiguousTime(start))
        Console.WriteLine("This time happens twice. Enter another time.");
    else break;
}
int duration;
while (true)
{
    Console.Write("Duration in minutes (1-480): ");
    if (int.TryParse((Console.ReadLine() ?? "").Trim(), out duration)
        && duration >= 1 && duration <= 480) break;
    Console.WriteLine("Invalid duration.");
}

DateTime startUtc = TimeZoneInfo.ConvertTimeToUtc(start, germany);
DateTime endUtc = startUtc.AddMinutes(duration);
DateTime loginOpens = startUtc.AddMinutes(-30);
DateTime loginCloses = startUtc.AddMinutes(15);
DateTime end = TimeZoneInfo.ConvertTimeFromUtc(endUtc, germany);

Console.WriteLine($"{"Exam",-12} : {title}");
Console.WriteLine($"{"Germany",-12} : {start.ToString(format)} to {end.ToString(format)}");
Console.WriteLine($"{"UTC",-12} : {startUtc.ToString(format)} to {endUtc.ToString(format)}");
Console.WriteLine($"{"Login opens",-12} : {loginOpens.ToString(format)} UTC");
Console.WriteLine($"{"Login closes",-12} : {loginCloses.ToString(format)} UTC");

// Task 11
string key;
while (true)
{
    Console.Write("Answer key: ");
    key = (Console.ReadLine() ?? "").Replace(" ", "").Trim().ToUpper();
    bool valid = key.Length > 0;
    foreach (char c in key)
    {
        if (c < 'A' || c > 'D')
            valid = false;
    }
    if (valid) break;
    Console.WriteLine("Invalid answer key. Use the letters A to D only.");
}
StringBuilder list = new StringBuilder();
int certificateCounter = 0;
int count = 0, acceptedCount = 0, rejectedCount = 0, passed = 0, failed = 0, invalidCount = 0;
double totalScore = 0, highest = 0;
bool again = true;

while (again)
{

// Task 12
string candidate;
while (true)
{
    Console.Write("Candidate full name: ");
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
    candidate = name.ToString();
    if (valid && candidate.Contains(' ')) break;
    Console.WriteLine("Invalid name. Enter first and last name, letters only.");
}
string location, zoneId;
while (true)
{
    Console.Write("Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ");
    string choice = (Console.ReadLine() ?? "").Trim();
    (location, zoneId) = choice switch
    {
        "1" => ("Germany", "Europe/Berlin"),
        "2" => ("Egypt", "Africa/Cairo"),
        "3" => ("UAE", "Asia/Dubai"),
        "4" => ("New York", "America/New_York"),
        _ => ("", "")
    };
    if (location != "") break;
    Console.WriteLine("Invalid location. Enter a number from 1 to 4.");
}
TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
DateTimeOffset localStart = TimeZoneInfo.ConvertTime(new DateTimeOffset(startUtc, TimeSpan.Zero), zone);
DateTimeOffset localEnd = TimeZoneInfo.ConvertTime(new DateTimeOffset(endUtc, TimeSpan.Zero), zone);
Console.WriteLine($"Local exam start: {localStart.ToString("yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Local exam end  : {localEnd.ToString("yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture)}");

// Task 13
DateTime login;
while (true)
{
    Console.Write("Local login time (yyyy-MM-dd HH:mm): ");
    string input = (Console.ReadLine() ?? "").Trim();

    if (!DateTime.TryParseExact(input, format,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out login))
        Console.WriteLine("Invalid date or time.");
    else if (zone.IsInvalidTime(login))
        Console.WriteLine("This time does not exist. Enter another time.");
    else if (zone.IsAmbiguousTime(login))
        Console.WriteLine("This time happens twice. Enter another time.");
    else break;
}
DateTime loginUtc = TimeZoneInfo.ConvertTimeToUtc(login, zone);
DateTime candidateStartUtc = loginUtc < startUtc ? startUtc : loginUtc;
bool accepted = false;
string decision;
if (loginUtc < loginOpens)
    decision = "Rejected: too early";
else if (loginUtc > loginCloses || loginUtc > endUtc)
    decision = "Rejected: too late";
else
{
    accepted = true;
    if (loginUtc < startUtc)
        decision = $"Accepted, wait {(int)(startUtc - loginUtc).TotalMinutes} minutes";
    else if (loginUtc == startUtc)
        decision = "Accepted on time";
    else
        decision = $"Accepted late by {(int)(loginUtc - startUtc).TotalMinutes} minutes";
}
Console.WriteLine(decision);
if (accepted)
    Console.WriteLine($"Available exam time: {(int)(endUtc - candidateStartUtc).TotalMinutes} minutes");

// Task 14
DateTime submission = default;
DateTime submissionUtc = default;
string answers = "";
bool validSubmission = false;
if (accepted)
{
    while (true)
    {
        Console.Write("Local submission time (yyyy-MM-dd HH:mm): ");
        string input = (Console.ReadLine() ?? "").Trim();
        if (!DateTime.TryParseExact(input, format,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out submission))
            Console.WriteLine("Invalid date or time.");
        else if (zone.IsInvalidTime(submission))
            Console.WriteLine("This time does not exist. Enter another time.");
        else if (zone.IsAmbiguousTime(submission))
            Console.WriteLine("This time happens twice. Enter another time.");
        else break;
    }
    submissionUtc = TimeZoneInfo.ConvertTimeToUtc(submission, zone);
    if (submissionUtc < candidateStartUtc || submissionUtc > endUtc)
        Console.WriteLine("Submission rejected: outside the allowed time");
    else
    {
        validSubmission = true;
        while (true)
        {
            Console.Write("Answers (A-D, - for blank): ");
            answers = (Console.ReadLine() ?? "").Replace(" ", "").Trim().ToUpper();
            bool valid = answers.Length == key.Length;
            foreach (char c in answers)
            {
                if ((c < 'A' || c > 'D') && c != '-')
                    valid = false;
            }
            if (valid) break;
            Console.WriteLine("Invalid answers. Use A to D, or - for a blank.");
        }
    }
}

// Task 15
StringBuilder marking = new StringBuilder();
int correct = 0;
double score = 0;
string grade = "";
if (validSubmission)
{
    for (int i = 0; i < key.Length; i++)
    {
        if (answers[i] == '-')
            marking.Append('-');
        else if (answers[i] == key[i])
        {
            marking.Append('+');
            correct++;
        }
        else
            marking.Append('x');
    }
    score = correct * 100.0 / key.Length;
    grade = score >= 90 ? "Excellent"
        : score >= 80 ? "Very Good"
        : score >= 70 ? "Good"
        : score >= 60 ? "Pass"
        : "Fail";
}

// Task 16
if (validSubmission)
{
    string Line(string label, string value) => $"{label.PadRight(12)} : {value}";
    string bar = new string('=', 40);
    string scoreText = score.ToString("F2", CultureInfo.InvariantCulture);
    StringBuilder result = new StringBuilder();
    result.AppendLine(bar);
    result.AppendLine(" EXAM RESULT");
    result.AppendLine(bar);
    result.AppendLine(Line("Candidate", candidate));
    result.AppendLine(Line("Exam", title));
    result.AppendLine(Line("Location", location));
    result.AppendLine(Line("Used time", $"{(int)(submissionUtc - candidateStartUtc).TotalMinutes} minutes"));
    result.AppendLine(Line("Answer key", key));
    result.AppendLine(Line("Your answers", answers));
    result.AppendLine(Line("Marking", marking.ToString()));
    result.AppendLine(Line("Correct", $"{correct} of {key.Length}"));
    result.AppendLine(Line("Score", $"{scoreText}%"));
    result.AppendLine(Line("Grade", grade));
    result.AppendLine(bar);
    Console.WriteLine(result.ToString());
}

// Task 17
if (validSubmission && score >= 60)
{
    certificateCounter++;
    DateTime issued = TimeZoneInfo.ConvertTimeFromUtc(submissionUtc, germany);
    string initials = $"{candidate[0]}{candidate[candidate.LastIndexOf(' ') + 1]}";
    string number = $"CERT-{issued.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{initials}-{certificateCounter:D4}";
    StringBuilder certificate = new StringBuilder();
    certificate.AppendLine("Certificate {NUMBER}");
    certificate.AppendLine("This certifies that {NAME} passed {EXAM}");
    certificate.AppendLine("with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");
    certificate.Replace("{NUMBER}", number);
    certificate.Replace("{NAME}", candidate);
    certificate.Replace("{EXAM}", title);
    certificate.Replace("{GRADE}", grade);
    certificate.Replace("{DATE}", issued.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    certificate.Replace("{EXPIRY}", issued.AddYears(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    Console.WriteLine(certificate.ToString());
}

// Task 18
count++;
string outcome;
if (!accepted)
{
    rejectedCount++;
    outcome = decision;
}
else
{
    acceptedCount++;
    if (!validSubmission)
    {
        invalidCount++;
        outcome = "Invalid submission";
    }
    else
    {
        if (score >= 60) passed++;
        else failed++;
        totalScore += score;
        if (score > highest) highest = score;
        outcome = $"{grade} {score.ToString("F2", CultureInfo.InvariantCulture)}%";
    }
}

list.AppendLine($"{count}. {candidate} | {location} | {outcome}");
while (true)
{
    Console.Write("Process another candidate? (Y/N): ");
    string more = (Console.ReadLine() ?? "").Trim().ToUpper();
    if (more == "Y") break;
    if (more == "N") { again = false; break; }
}
}
list.Insert(0, $"CANDIDATES TODAY: {count}{Environment.NewLine}");
int scored = passed + failed;
string averageText = scored > 0 ? (totalScore / scored).ToString("F2", CultureInfo.InvariantCulture) + "%" : "N/A";
string highestText = scored > 0 ? highest.ToString("F2", CultureInfo.InvariantCulture) + "%" : "N/A";
list.AppendLine($"{"Accepted",-18} : {acceptedCount}");
list.AppendLine($"{"Rejected",-18} : {rejectedCount}");
list.AppendLine($"{"Passed",-18} : {passed}");
list.AppendLine($"{"Failed",-18} : {failed}");
list.AppendLine($"{"Invalid submission",-18} : {invalidCount}");
list.AppendLine($"{"Average score",-18} : {averageText}");
list.AppendLine($"{"Highest score",-18} : {highestText}");
Console.WriteLine(list.ToString());
