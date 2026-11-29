using System.Diagnostics;
using System.Globalization;
using Sunmeat.Guard;
using Sunmeat.Guard.Documents;

var culture = CultureInfo.GetCultureInfo(args.Contains("--uk") ? "uk-UA" : "en-US");
var options = new GuardOptions { Culture = culture };
var reusable = Guard.For<Registration>()
    .Rule(x => x.Email).Email()
    .Rule(x => x.Name).NotWhiteSpace().MinLength(2)
    .Rule(x => x.Age).Between(18, 120)
    .Build();

if (args.Length > 0 && args[0] == "--report")
{
    var result = reusable.Validate(new Registration("example", "", 16), options);
    Console.WriteLine(result.ToText());
    var path = args.Skip(1).FirstOrDefault(argument => argument != "--uk");
    if (path is not null)
        await File.WriteAllTextAsync(path, result.ToHtml());
    return;
}

Console.WriteLine("Sunmeat.Guard Playground");
Console.WriteLine("Validate everything. Complicate nothing.");
while (true)
{
    Console.WriteLine("""
        1. Null, empty and whitespace     8. File or image signature
        2. Unicode text and length        9. JSON, XML, YAML or TOML
        3. Number in range               10. Collection uniqueness
        4. Minimum age                   11. Reusable fluent validator
        5. Email, phone or URL           12. Custom rule
        6. Password policy               13. Async rule
        7. Identifiers                   14. Example report and elapsed time
        0. Exit
        """);
    var selection = Ask("Select");
    if (selection is null or "0")
        break;

    var value = selection switch
    {
        "11" => null,
        "14" => null,
        "6" => ReadMasked(),
        _ => Ask("Value")
    };
    switch (selection)
    {
        case "1": Show(Guard.IsNotWhiteSpace(value)); break;
        case "2": Show(Guard.IsUnicode(value) && Guard.IsLengthBetween(value, 2, 40)); break;
        case "3": Show(decimal.TryParse(value, CultureInfo.InvariantCulture, out var n) && Guard.IsInRange(n, 0m, 100m)); break;
        case "4": Show(DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) && Guard.IsMinimumAge(date, 18)); break;
        case "5": Show(Guard.IsEmail(value) || Guard.IsPhone(value) || Guard.IsUrl(value)); break;
        case "6": Show(Guard.IsStrongPassword(value)); break;
        case "7": Show(Guard.IsGuid(value) || Guard.IsIban(value) || Guard.IsIsbn13(value)); break;
        case "8":
            try { Console.WriteLine(await Guard.DetectFileContentAsync(value)); }
            catch (IOException) { Console.WriteLine("Unable to read this file."); }
            catch (UnauthorizedAccessException) { Console.WriteLine("Unable to read this file."); }
            break;
        case "9":
            var valid = Ask("Format (json, xml, yaml, toml)") switch
            {
                "json" => Guard.IsJson(value),
                "xml" => Guard.IsXml(value),
                "yaml" => GuardDocuments.IsYaml(value),
                "toml" => GuardDocuments.IsToml(value),
                _ => false
            };
            Show(valid);
            break;
        case "10": Show(value is not null && Guard.IsUnique(value.Split(',', StringSplitOptions.TrimEntries))); break;
        case "11":
            var email = Ask("Email");
            var name = Ask("Name");
            int.TryParse(Ask("Age"), out var age);
            Console.WriteLine(reusable.Validate(new Registration(email, name, age), options).ToText());
            break;
        case "12":
            Console.WriteLine(Guard.Check(new Sample(value)).Rule(x => x.Value).Use(new ProjectPrefix()).Validate(options).ToText());
            break;
        case "13":
            var result = await Guard.Check(new Sample(value)).Rule(x => x.Value).MustAsync(async (input, token) =>
            {
                await Task.Delay(25, token);
                return Guard.IsEmail(input);
            }).ValidateAsync(options: options);
            Console.WriteLine(result.ToText());
            break;
        case "14":
            var timer = Stopwatch.StartNew();
            Console.WriteLine(reusable.Validate(new Registration("example", "", 16), options).ToText());
            Console.WriteLine($"Report and validation: {timer.Elapsed.TotalMilliseconds:F2} ms");
            break;
        default: Console.WriteLine("Choose an option from the menu."); break;
    }
}

string? Ask(string prompt)
{
    Console.Write($"{prompt}: ");
    return Console.ReadLine();
}

void Show(bool success) => Console.WriteLine(culture.TwoLetterISOLanguageName == "uk"
    ? success ? "Коректне значення." : "Некоректне значення."
    : success ? "Valid." : "Invalid.");

static string? ReadMasked()
{
    if (Console.IsInputRedirected)
    {
        Console.WriteLine("Password entry requires an interactive terminal.");
        return null;
    }

    Console.Write("Password: ");
    var characters = new List<char>();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter)
            break;
        if (key.Key == ConsoleKey.Backspace && characters.Count > 0)
            characters.RemoveAt(characters.Count - 1);
        else if (!char.IsControl(key.KeyChar) && characters.Count < 4096)
            characters.Add(key.KeyChar);
    }
    Console.WriteLine();
    return new string([.. characters]);
}

record Sample(string? Value);
record Registration(string? Email, string? Name, int Age);

sealed class ProjectPrefix : IGuardRule<string?>
{
    public ValidationError? Validate(string? value, ValidationContext context)
    {
        if (value?.StartsWith("PRJ-", StringComparison.Ordinal) == true)
            return null;
        var message = context.Culture.TwoLetterISOLanguageName == "uk" ?
            "Почніть код проєкту з PRJ-." : "Start the project code with PRJ-.";
        return new(context.PropertyPath, "PROJECT_PREFIX", message, nameof(ProjectPrefix), ValidationSeverity.Error);
    }
}
