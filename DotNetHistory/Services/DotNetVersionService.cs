using DotNetHistory.Models;

namespace DotNetHistory.Services;

public class DotNetVersionService
{
    public List<DotNetVersion> GetAllVersions()
    {
        return new List<DotNetVersion>
        {
            new DotNetVersion
            {
                VersionNumber = "1.0",
                Name = ".NET Framework 1.0",
                NamePersian = "دات نت فریم‌ورک ۱.۰",
                ReleaseDate = new DateTime(2002, 2, 13),
                Description = "The first version of the .NET Framework, introducing a revolutionary platform for building Windows applications with managed code execution and automatic memory management.",
                DescriptionPersian = "اولین نسخه از دات نت فریم‌ورک، که یک پلتفرم انقلابی برای ساخت برنامه‌های ویندوزی با اجرای کد مدیریت‌شده و مدیریت خودکار حافظه را معرفی کرد.",
                IconColor = "#0078D4",
                KeyFeatures = new List<string>
                {
                    "Common Language Runtime (CLR)",
                    "Base Class Library (BCL)",
                    "ASP.NET for web development",
                    "Windows Forms for desktop applications",
                    "ADO.NET for data access",
                    "Garbage collection",
                    "Just-In-Time (JIT) compilation"
                },
                KeyFeaturesPersian = new List<string>
                {
                    "محیط اجرای مشترک زبان (CLR)",
                    "کتابخانه کلاس پایه (BCL)",
                    "ASP.NET برای توسعه وب",
                    "Windows Forms برای برنامه‌های دسکتاپ",
                    "ADO.NET برای دسترسی به داده",
                    "جمع‌آوری خودکار زباله",
                    "کامپایل به‌موقع (JIT)"
                },
                Advantages = new List<string>
                {
                    "Automatic memory management through garbage collection",
                    "Type safety and security",
                    "Language interoperability (multiple languages can work together)",
                    "Rich class library",
                    "Simplified deployment with assemblies"
                },
                AdvantagesPersian = new List<string>
                {
                    "مدیریت خودکار حافظه از طریق جمع‌آوری زباله",
                    "امنیت و ایمنی نوع داده",
                    "قابلیت همکاری بین زبان‌ها",
                    "کتابخانه کلاس غنی",
                    "استقرار ساده با اسمبلی‌ها"
                },
                Disadvantages = new List<string>
                {
                    "Windows-only platform",
                    "Limited tooling compared to later versions",
                    "Performance overhead compared to native code",
                    "Large framework installation size"
                },
                DisadvantagesPersian = new List<string>
                {
                    "پلتفرم فقط ویندوز",
                    "ابزارهای محدود نسبت به نسخه‌های بعدی",
                    "سربار عملکرد نسبت به کد بومی",
                    "حجم نصب بزرگ فریم‌ورک"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "Hello World Console Application",
                        TitlePersian = "برنامه کنسول Hello World",
                        Description = "Basic console application demonstrating the simplicity of .NET Framework 1.0",
                        DescriptionPersian = "برنامه کنسول ساده که سادگی دات نت فریم‌ورک ۱.۰ را نشان می‌دهد",
                        Code = @"using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(""Hello, .NET Framework 1.0!"");
            Console.ReadLine();
        }
    }
}"
                    },
                    new CodeExample
                    {
                        Title = "Simple Windows Form",
                        TitlePersian = "فرم ساده ویندوز",
                        Description = "Creating a basic Windows Forms application",
                        DescriptionPersian = "ایجاد یک برنامه ساده Windows Forms",
                        Code = @"using System;
using System.Windows.Forms;

public class MyForm : Form
{
    public MyForm()
    {
        Text = ""My First .NET Form"";
        Button btn = new Button();
        btn.Text = ""Click Me"";
        btn.Click += new EventHandler(btn_Click);
        Controls.Add(btn);
    }

    void btn_Click(object sender, EventArgs e)
    {
        MessageBox.Show(""Welcome to .NET 1.0!"");
    }
}"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "1.1",
                Name = ".NET Framework 1.1",
                ReleaseDate = new DateTime(2003, 4, 24),
                Description = "First major update to .NET Framework, bringing improved performance, security enhancements, and better mobile device support.",
                IconColor = "#0086D6",
                KeyFeatures = new List<string>
                {
                    "ASP.NET Mobile Controls",
                    "Improved ADO.NET with ODBC and Oracle support",
                    "IPv6 support",
                    "Side-by-side execution improvements",
                    "ClickOnce deployment",
                    "Code Access Security enhancements"
                },
                Advantages = new List<string>
                {
                    "Better mobile device support",
                    "Enhanced security features",
                    "Improved performance and stability",
                    "Native support for ODBC and Oracle databases"
                },
                Disadvantages = new List<string>
                {
                    "Still Windows-only",
                    "Limited modern language features",
                    "No 64-bit support initially"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "Using ADO.NET with ODBC",
                        Description = "New ODBC support in .NET Framework 1.1",
                        Code = @"using System.Data.Odbc;

string connectionString = ""DSN=myDataSource"";
using (OdbcConnection conn = new OdbcConnection(connectionString))
{
    conn.Open();
    OdbcCommand cmd = new OdbcCommand(""SELECT * FROM Users"", conn);
    OdbcDataReader reader = cmd.ExecuteReader();
    
    while (reader.Read())
    {
        Console.WriteLine(reader[""Name""]);
    }
}"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "2.0",
                Name = ".NET Framework 2.0",
                ReleaseDate = new DateTime(2005, 11, 7),
                Description = "Major release introducing generics, a game-changing feature that revolutionized type-safe programming in .NET. This version also included significant improvements to ASP.NET and Windows Forms.",
                IconColor = "#00A4EF",
                KeyFeatures = new List<string>
                {
                    "Generics - type-safe collections and methods",
                    "Nullable types",
                    "Anonymous methods",
                    "Partial classes",
                    "Master Pages in ASP.NET",
                    "New controls in ASP.NET 2.0",
                    "64-bit support",
                    "ClickOnce deployment"
                },
                Advantages = new List<string>
                {
                    "Generics provide type safety and better performance",
                    "Reduced need for boxing/unboxing",
                    "Improved ASP.NET with master pages and themes",
                    "Better tooling with Visual Studio 2005",
                    "Native 64-bit support"
                },
                Disadvantages = new List<string>
                {
                    "Still Windows-only",
                    "Generic syntax can be complex for beginners",
                    "Large framework size"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "Using Generics",
                        Description = "Type-safe generic collections introduced in .NET 2.0",
                        Code = @"using System.Collections.Generic;

// Generic List - type-safe
List<string> names = new List<string>();
names.Add(""Alice"");
names.Add(""Bob"");

// Generic Dictionary
Dictionary<int, string> users = new Dictionary<int, string>();
users.Add(1, ""Alice"");
users.Add(2, ""Bob"");

// Generic Method
T FindMax<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) > 0 ? a : b;
}"
                    },
                    new CodeExample
                    {
                        Title = "Nullable Types",
                        Description = "Nullable value types for database scenarios",
                        Code = @"// Nullable types
int? nullableInt = null;
if (nullableInt.HasValue)
{
    Console.WriteLine(nullableInt.Value);
}
else
{
    Console.WriteLine(""No value"");
}

// Null-coalescing operator
int result = nullableInt ?? 0;"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "3.5",
                Name = ".NET Framework 3.5",
                ReleaseDate = new DateTime(2007, 11, 19),
                Description = "Revolutionary release introducing LINQ (Language Integrated Query), lambda expressions, and extension methods. This version fundamentally changed how developers write .NET code.",
                IconColor = "#00BCF2",
                KeyFeatures = new List<string>
                {
                    "LINQ (Language Integrated Query)",
                    "Lambda expressions",
                    "Extension methods",
                    "Anonymous types",
                    "Expression trees",
                    "Automatic properties",
                    "Object initializers",
                    "AJAX support in ASP.NET",
                    "Entity Framework (first version)",
                    "WCF (Windows Communication Foundation) improvements"
                },
                Advantages = new List<string>
                {
                    "LINQ revolutionized data querying in .NET",
                    "More concise and expressive code with lambda expressions",
                    "Better separation of concerns with extension methods",
                    "Improved productivity with automatic properties",
                    "Powerful ORM with Entity Framework"
                },
                Disadvantages = new List<string>
                {
                    "Still Windows-only",
                    "Learning curve for LINQ and lambda expressions",
                    "Early Entity Framework had performance issues"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "LINQ Query Syntax",
                        Description = "Querying collections with LINQ",
                        Code = @"using System.Linq;

var numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// Query syntax
var evenNumbers = from n in numbers
                  where n % 2 == 0
                  select n;

// Method syntax with lambda
var evenNumbers2 = numbers.Where(n => n % 2 == 0);

foreach (var num in evenNumbers)
{
    Console.WriteLine(num);
}"
                    },
                    new CodeExample
                    {
                        Title = "Extension Methods",
                        Description = "Adding methods to existing types",
                        Code = @"public static class StringExtensions
{
    public static bool IsValidEmail(this string str)
    {
        return str.Contains(""@"") && str.Contains(""."");
    }
}

// Usage
string email = ""user@example.com"";
if (email.IsValidEmail())
{
    Console.WriteLine(""Valid email"");
}"
                    },
                    new CodeExample
                    {
                        Title = "Automatic Properties & Object Initializers",
                        Description = "Simplified property syntax",
                        Code = @"public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}

// Object initializer
var person = new Person 
{ 
    Name = ""Alice"", 
    Age = 30 
};"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "4.0",
                Name = ".NET Framework 4.0",
                ReleaseDate = new DateTime(2010, 4, 12),
                Description = "Introduced parallel programming capabilities and dynamic language runtime, making .NET ready for multi-core processors and dynamic languages.",
                IconColor = "#7FBA00",
                KeyFeatures = new List<string>
                {
                    "Task Parallel Library (TPL)",
                    "Parallel LINQ (PLINQ)",
                    "Dynamic Language Runtime (DLR)",
                    "Covariance and Contravariance",
                    "Named and optional parameters",
                    "Code Contracts",
                    "MEF (Managed Extensibility Framework)",
                    "Improved garbage collection"
                },
                Advantages = new List<string>
                {
                    "Easy parallel programming with TPL",
                    "Better multi-core processor utilization",
                    "Support for dynamic languages like IronPython",
                    "Improved code flexibility with covariance/contravariance",
                    "Better performance with concurrent collections"
                },
                Disadvantages = new List<string>
                {
                    "Windows-only platform",
                    "Complexity in parallel programming",
                    "Dynamic typing can reduce type safety"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "Task Parallel Library",
                        Description = "Parallel processing with TPL",
                        Code = @"using System.Threading.Tasks;

// Parallel For loop
Parallel.For(0, 100, i =>
{
    Console.WriteLine($""Processing {i} on thread {Task.CurrentId}"");
});

// Tasks
Task task1 = Task.Run(() => DoWork1());
Task task2 = Task.Run(() => DoWork2());
Task.WaitAll(task1, task2);"
                    },
                    new CodeExample
                    {
                        Title = "Dynamic Type",
                        Description = "Using the dynamic keyword",
                        Code = @"dynamic obj = ""Hello"";
Console.WriteLine(obj.Length); // Works with string

obj = 42;
Console.WriteLine(obj + 10); // Works with int

// Dynamic with COM objects
dynamic excel = Activator.CreateInstance(
    Type.GetTypeFromProgID(""Excel.Application""));"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "4.5",
                Name = ".NET Framework 4.5",
                ReleaseDate = new DateTime(2012, 8, 15),
                Description = "Major update introducing async/await pattern for asynchronous programming, making it much easier to write responsive applications.",
                IconColor = "#8CBD18",
                KeyFeatures = new List<string>
                {
                    "Async/await keywords",
                    "Improved ASP.NET (Web API, WebSockets)",
                    "WPF improvements",
                    "Windows Store app support",
                    "Portable Class Libraries",
                    "New zip compression",
                    "Performance improvements to garbage collection"
                },
                Advantages = new List<string>
                {
                    "Simplified asynchronous programming",
                    "Better application responsiveness",
                    "Improved web development with Web API",
                    "Code sharing across platforms with PCL",
                    "Better performance"
                },
                Disadvantages = new List<string>
                {
                    "In-place update (replaces 4.0)",
                    "Async/await learning curve",
                    "Still primarily Windows-focused"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "Async/Await Pattern",
                        Description = "Asynchronous programming made easy",
                        Code = @"using System.Net.Http;

public async Task<string> GetWebPageAsync(string url)
{
    using (HttpClient client = new HttpClient())
    {
        // Non-blocking HTTP request
        string content = await client.GetStringAsync(url);
        return content;
    }
}

// Usage
string html = await GetWebPageAsync(""https://example.com"");"
                    },
                    new CodeExample
                    {
                        Title = "ASP.NET Web API",
                        Description = "Creating RESTful APIs",
                        Code = @"public class UsersController : ApiController
{
    public async Task<IEnumerable<User>> Get()
    {
        return await _repository.GetAllUsersAsync();
    }

    public async Task<User> Get(int id)
    {
        return await _repository.GetUserByIdAsync(id);
    }

    public async Task<IHttpActionResult> Post(User user)
    {
        await _repository.AddUserAsync(user);
        return CreatedAtRoute(""DefaultApi"", new { id = user.Id }, user);
    }
}"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "4.6",
                Name = ".NET Framework 4.6",
                ReleaseDate = new DateTime(2015, 7, 20),
                Description = "Enhanced framework with improvements to ASP.NET, WPF, and cryptography, along with better debugging and profiling capabilities.",
                IconColor = "#A4C639",
                KeyFeatures = new List<string>
                {
                    "RyuJIT 64-bit JIT compiler",
                    "High DPI support for WPF",
                    "HTTP/2 support",
                    "ASP.NET improvements",
                    "Cryptography enhancements",
                    "Event Tracing for Windows (ETW) improvements",
                    "Support for TLS 1.2"
                },
                Advantages = new List<string>
                {
                    "Significant performance improvements with RyuJIT",
                    "Better high-DPI display support",
                    "Enhanced security with modern cryptography",
                    "Improved networking with HTTP/2"
                },
                Disadvantages = new List<string>
                {
                    "In-place update",
                    "Windows-only",
                    "Large framework size"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "HTTP/2 Support",
                        Description = "Leveraging HTTP/2 for better performance",
                        Code = @"using System.Net.Http;

var handler = new HttpClientHandler()
{
    ServerCertificateCustomValidationCallback = 
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
};

using (var client = new HttpClient(handler))
{
    // Automatically uses HTTP/2 if server supports it
    var response = await client.GetAsync(""https://example.com"");
    Console.WriteLine($""Protocol: {response.Version}"");
}"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "Core 1.0",
                Name = ".NET Core 1.0",
                NamePersian = "دات نت کور ۱.۰",
                ReleaseDate = new DateTime(2016, 6, 27),
                Description = "Revolutionary cross-platform, open-source reimplementation of .NET. This marked the beginning of modern .NET, enabling development on Windows, Linux, and macOS.",
                DescriptionPersian = "پیاده‌سازی مجدد انقلابی چند پلتفرمی و متن‌باز دات نت. این آغاز دات نت مدرن بود که توسعه روی ویندوز، لینوکس و مک را امکان‌پذیر کرد.",
                IconColor = "#512BD4",
                KeyFeatures = new List<string>
                {
                    "Cross-platform (Windows, Linux, macOS)",
                    "Open source",
                    "Modular architecture with NuGet packages",
                    "Side-by-side versioning",
                    "ASP.NET Core (lightweight and fast)",
                    "Command-line tools",
                    "Docker support",
                    "Cloud-optimized"
                },
                KeyFeaturesPersian = new List<string>
                {
                    "چند پلتفرمی (ویندوز، لینوکس، مک)",
                    "متن‌باز",
                    "معماری ماژولار با بسته‌های NuGet",
                    "نسخه‌گذاری جنبه‌به‌جنبه",
                    "ASP.NET Core (سبک و سریع)",
                    "ابزارهای خط فرمان",
                    "پشتیبانی Docker",
                    "بهینه‌شده برای کلود"
                },
                Advantages = new List<string>
                {
                    "True cross-platform development",
                    "Open source with community contributions",
                    "Lightweight and modular",
                    "Better performance than .NET Framework",
                    "Side-by-side deployment",
                    "Container-friendly"
                },
                AdvantagesPersian = new List<string>
                {
                    "توسعه واقعاً چند پلتفرمی",
                    "متن‌باز با مشارکت جامعه",
                    "سبک و ماژولار",
                    "عملکرد بهتر از دات نت فریم‌ورک",
                    "استقرار جنبه‌به‌جنبه",
                    "سازگار با کانتینر"
                },
                Disadvantages = new List<string>
                {
                    "Limited API surface compared to .NET Framework",
                    "No Windows Forms or WPF support",
                    "Breaking changes from .NET Framework",
                    "Smaller ecosystem initially"
                },
                DisadvantagesPersian = new List<string>
                {
                    "سطح API محدود نسبت به دات نت فریم‌ورک",
                    "عدم پشتیبانی از Windows Forms یا WPF",
                    "تغییرات ناسازگار از دات نت فریم‌ورک",
                    "اکوسیستم کوچک‌تر در ابتدا"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "ASP.NET Core Startup",
                        TitlePersian = "راه‌اندازی ASP.NET Core",
                        Description = "Configuring an ASP.NET Core application",
                        DescriptionPersian = "پیکربندی برنامه ASP.NET Core",
                        Code = @"public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddMvc();
    }

    public void Configure(IApplicationBuilder app)
    {
        app.UseMvc(routes =>
        {
            routes.MapRoute(
                name: ""default"",
                template: ""{controller=Home}/{action=Index}/{id?}"");
        });
    }
}"
                    },
                    new CodeExample
                    {
                        Title = "Dependency Injection",
                        TitlePersian = "تزریق وابستگی",
                        Description = "Built-in DI container",
                        DescriptionPersian = "کانتینر DI داخلی",
                        Code = @"// In ConfigureServices
services.AddScoped<IUserService, UserService>();

// In controller
public class HomeController : Controller
{
    private readonly IUserService _userService;

    public HomeController(IUserService userService)
    {
        _userService = userService;
    }
}"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "Core 2.0",
                Name = ".NET Core 2.0",
                ReleaseDate = new DateTime(2017, 8, 14),
                Description = "Major expansion of .NET Core with significantly more APIs, bringing it closer to .NET Framework parity while maintaining cross-platform capabilities.",
                IconColor = "#6B4FBB",
                KeyFeatures = new List<string>
                {
                    ".NET Standard 2.0 support",
                    "Razor Pages",
                    "Live unit testing",
                    "Simplified package references",
                    "Performance improvements",
                    "New templates and tooling",
                    "More APIs (doubled from 1.0)"
                },
                Advantages = new List<string>
                {
                    "Much larger API surface (added ~20,000 APIs)",
                    ".NET Standard 2.0 enables better code sharing",
                    "Razor Pages simplify web development",
                    "Better performance",
                    "Improved tooling"
                },
                Disadvantages = new List<string>
                {
                    "Still no Windows Forms/WPF",
                    "Some .NET Framework APIs still missing",
                    "Breaking changes from 1.x"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "Razor Pages",
                        Description = "Page-based programming model",
                        Code = @"// Index.cshtml.cs
public class IndexModel : PageModel
{
    [BindProperty]
    public string Name { get; set; }

    public void OnGet()
    {
        Name = ""Guest"";
    }

    public IActionResult OnPost()
    {
        return RedirectToPage(""Welcome"", new { name = Name });
    }
}"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "Core 3.0",
                Name = ".NET Core 3.0",
                ReleaseDate = new DateTime(2019, 9, 23),
                Description = "Game-changing release bringing Windows desktop development (Windows Forms and WPF) to .NET Core, along with C# 8.0 features and performance improvements.",
                IconColor = "#8B5CF6",
                KeyFeatures = new List<string>
                {
                    "Windows Forms support",
                    "WPF support",
                    "C# 8.0 features",
                    "Blazor server-side",
                    "gRPC support",
                    "JSON APIs",
                    "EF Core 3.0",
                    "Executable by default",
                    "Performance improvements"
                },
                Advantages = new List<string>
                {
                    "Desktop development on .NET Core",
                    "Modern language features (C# 8.0)",
                    "Excellent performance improvements",
                    "Support for modern communication protocols (gRPC)",
                    "Blazor for web assembly"
                },
                Disadvantages = new List<string>
                {
                    "Breaking changes from 2.x",
                    "Desktop apps still Windows-only",
                    "Some third-party libraries not compatible"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "C# 8.0 Nullable Reference Types",
                        Description = "Preventing null reference exceptions",
                        Code = @"#nullable enable

public class User
{
    public string Name { get; set; } // Warning: non-nullable
    public string? NickName { get; set; } // Nullable
    
    public User(string name)
    {
        Name = name;
    }
}

string? GetNickName(User user)
{
    return user.NickName?.ToUpper();
}"
                    },
                    new CodeExample
                    {
                        Title = "Using gRPC",
                        Description = "High-performance RPC framework",
                        Code = @"// Service definition
public class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(
        HelloRequest request, 
        ServerCallContext context)
    {
        return Task.FromResult(new HelloReply
        {
            Message = ""Hello "" + request.Name
        });
    }
}"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "5.0",
                Name = ".NET 5.0",
                ReleaseDate = new DateTime(2020, 11, 10),
                Description = "Unification of .NET Core and .NET Framework into a single platform. This is the first version of the unified .NET platform (skipping version 4 to avoid confusion with .NET Framework 4.x).",
                IconColor = "#A855F7",
                KeyFeatures = new List<string>
                {
                    "Single .NET platform",
                    "C# 9.0 features (records, init-only properties)",
                    "Performance improvements",
                    "ARM64 support",
                    "Single file applications",
                    "Improved JSON serialization",
                    "Windows ARM64 support",
                    "SourceGenerators"
                },
                Advantages = new List<string>
                {
                    "Unified platform simplifies development",
                    "Significant performance improvements",
                    "Modern language features (C# 9.0)",
                    "Better ARM support",
                    "Improved deployment options"
                },
                Disadvantages = new List<string>
                {
                    "Not an LTS release",
                    "No .NET Framework features (still separate)",
                    "Some migration challenges from Framework"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "C# 9.0 Records",
                        Description = "Immutable reference types",
                        Code = @"// Record type
public record Person(string FirstName, string LastName)
{
    public string FullName => $""{FirstName} {LastName}"";
}

// Usage
var person1 = new Person(""John"", ""Doe"");
var person2 = person1 with { LastName = ""Smith"" };

// Value-based equality
Console.WriteLine(person1 == new Person(""John"", ""Doe"")); // True"
                    },
                    new CodeExample
                    {
                        Title = "Top-level Statements",
                        Description = "Simplified program structure",
                        Code = @"// No need for Main method or class
using System;

Console.WriteLine(""Hello, .NET 5!"");

var numbers = new[] { 1, 2, 3, 4, 5 };
foreach (var num in numbers)
{
    Console.WriteLine(num);
}"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "6.0",
                Name = ".NET 6.0 (LTS)",
                ReleaseDate = new DateTime(2021, 11, 8),
                Description = "Long-Term Support release with minimal APIs, improved performance, C# 10, and enhanced developer productivity. This version represents a mature, production-ready unified .NET platform.",
                IconColor = "#C084FC",
                KeyFeatures = new List<string>
                {
                    "C# 10.0 features",
                    "Minimal APIs",
                    "Hot Reload",
                    "MAUI for cross-platform apps",
                    "Performance improvements",
                    "HTTP/3 support",
                    "Improved startup time",
                    "DateOnly and TimeOnly types",
                    "Long-Term Support (3 years)"
                },
                Advantages = new List<string>
                {
                    "Long-Term Support (3 years)",
                    "Minimal APIs reduce boilerplate",
                    "Excellent performance improvements",
                    "Hot Reload improves productivity",
                    "MAUI for mobile and desktop",
                    "Modern language features"
                },
                Disadvantages = new List<string>
                {
                    "MAUI had initial stability issues",
                    "Breaking changes from .NET 5",
                    "Learning curve for new features"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "Minimal APIs",
                        Description = "Creating web APIs with minimal code",
                        Code = @"var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet(""/users"", () => new[] 
{ 
    new { Id = 1, Name = ""Alice"" },
    new { Id = 2, Name = ""Bob"" }
});

app.MapGet(""/users/{id}"", (int id) => 
    new { Id = id, Name = $""User {id}"" });

app.MapPost(""/users"", (User user) => 
    Results.Created($""/users/{user.Id}"", user));

app.Run();"
                    },
                    new CodeExample
                    {
                        Title = "Global Using Directives",
                        Description = "C# 10 feature to reduce repetitive usings",
                        Code = @"// GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading.Tasks;

// Now these are available in all files without explicit using statements"
                    },
                    new CodeExample
                    {
                        Title = "DateOnly and TimeOnly",
                        Description = "New types for date and time",
                        Code = @"// Date without time
DateOnly birthday = new DateOnly(1990, 5, 15);
DateOnly today = DateOnly.FromDateTime(DateTime.Now);

// Time without date
TimeOnly meetingTime = new TimeOnly(14, 30);
TimeOnly now = TimeOnly.FromDateTime(DateTime.Now);"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "7.0",
                Name = ".NET 7.0",
                ReleaseDate = new DateTime(2022, 11, 8),
                Description = "Performance-focused release with continued improvements to minimal APIs, MAUI enhancements, and new C# 11 features.",
                IconColor = "#E879F9",
                KeyFeatures = new List<string>
                {
                    "C# 11.0 features",
                    "Performance improvements",
                    "Observability enhancements",
                    "Minimal API improvements",
                    "Regular expression improvements",
                    "Native AOT preview",
                    "Rate limiting middleware",
                    "Output caching middleware"
                },
                Advantages = new List<string>
                {
                    "Significant performance gains",
                    "Better observability and diagnostics",
                    "Native AOT for smaller, faster apps",
                    "Improved minimal APIs",
                    "Enhanced MAUI stability"
                },
                Disadvantages = new List<string>
                {
                    "Not an LTS release (18 months support)",
                    "Native AOT has limitations",
                    "Some breaking changes"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "C# 11 Raw String Literals",
                        Description = "Simplified string handling",
                        Code = @"// Raw string literals
var json = """"""
{
    ""name"": ""John"",
    ""age"": 30,
    ""email"": ""john@example.com""
}
"""""";

// String interpolation in raw literals
var name = ""Alice"";
var message = $""""""
Hello {name},
Welcome to .NET 7!
"""""";"
                    },
                    new CodeExample
                    {
                        Title = "Rate Limiting Middleware",
                        Description = "Built-in rate limiting support",
                        Code = @"builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
        httpContext => RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 10,
                QueueLimit = 0,
                Window = TimeSpan.FromMinutes(1)
            }));
});

app.UseRateLimiter();"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "8.0",
                Name = ".NET 8.0 (LTS)",
                ReleaseDate = new DateTime(2023, 11, 14),
                Description = "Latest Long-Term Support release with blazing performance, cloud-native features, and enhanced AI capabilities. Represents the most mature and feature-rich version of modern .NET.",
                IconColor = "#F0ABFC",
                KeyFeatures = new List<string>
                {
                    "C# 12.0 features",
                    "Native AOT improvements",
                    "Blazor enhancements (SSR, streaming rendering)",
                    "Performance improvements (up to 20% faster)",
                    "AI and machine learning improvements",
                    "Improved JSON serialization",
                    "Enhanced authentication and authorization",
                    "TimeProvider for testing time",
                    "Long-Term Support (3 years)"
                },
                Advantages = new List<string>
                {
                    "Long-Term Support (3 years)",
                    "Best-in-class performance",
                    "Excellent cloud-native features",
                    "Mature Native AOT",
                    "Enhanced Blazor for modern web apps",
                    "Built-in AI/ML support",
                    "Production-ready for all scenarios"
                },
                Disadvantages = new List<string>
                {
                    "Requires newer runtime for deployment",
                    "Some older libraries may need updates",
                    "Native AOT still has some limitations"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "C# 12 Primary Constructors",
                        Description = "Simplified constructor syntax for classes",
                        Code = @"// Primary constructor for classes
public class Person(string firstName, string lastName)
{
    public string FullName => $""{firstName} {lastName}"";
    
    public void Introduce()
    {
        Console.WriteLine($""Hi, I'm {firstName} {lastName}"");
    }
}

// Usage
var person = new Person(""John"", ""Doe"");
person.Introduce();"
                    },
                    new CodeExample
                    {
                        Title = "Blazor Static Server Rendering",
                        Description = "Server-side rendering for better performance",
                        Code = @"@page ""/weather""
@rendermode InteractiveServer

<h1>Weather Forecast</h1>

@if (forecasts == null)
{
    <p>Loading...</p>
}
else
{
    <table>
        @foreach (var forecast in forecasts)
        {
            <tr>
                <td>@forecast.Date</td>
                <td>@forecast.Temperature</td>
            </tr>
        }
    </table>
}

@code {
    private WeatherForecast[]? forecasts;

    protected override async Task OnInitializedAsync()
    {
        forecasts = await GetForecastAsync();
    }
}"
                    },
                    new CodeExample
                    {
                        Title = "TimeProvider for Testable Code",
                        Description = "Abstract time for better testing",
                        Code = @"public class OrderService
{
    private readonly TimeProvider _timeProvider;

    public OrderService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public Order CreateOrder()
    {
        return new Order
        {
            CreatedAt = _timeProvider.GetUtcNow()
        };
    }
}

// In production
services.AddSingleton(TimeProvider.System);

// In tests
var fakeTime = new FakeTimeProvider();
var service = new OrderService(fakeTime);"
                    }
                }
            },
            new DotNetVersion
            {
                VersionNumber = "9.0",
                Name = ".NET 9.0",
                ReleaseDate = new DateTime(2024, 11, 12),
                Description = "The latest version of .NET with cutting-edge features, performance enhancements, and improved developer experience. Focus on cloud-native development and AI integration.",
                IconColor = "#FCD34D",
                KeyFeatures = new List<string>
                {
                    "C# 13.0 features",
                    "Performance optimizations",
                    "Enhanced Aspire for cloud-native apps",
                    "Improved AI/ML capabilities",
                    "Better container support",
                    "Enhanced Blazor features",
                    "Improved diagnostics and observability",
                    "New LINQ methods",
                    "SearchValues improvements"
                },
                Advantages = new List<string>
                {
                    "Latest language features",
                    "Best performance yet",
                    "Excellent cloud-native tooling",
                    "Enhanced AI/ML integration",
                    "Improved developer productivity",
                    "Better container and Kubernetes support"
                },
                Disadvantages = new List<string>
                {
                    "Not an LTS release (18 months support)",
                    "Requires migration from earlier versions",
                    "Some features still in preview",
                    "Newer ecosystem, fewer proven patterns"
                },
                CodeExamples = new List<CodeExample>
                {
                    new CodeExample
                    {
                        Title = "C# 13 Features",
                        Description = "Latest C# language improvements",
                        Code = @"// Params collections with any collection type
public void PrintItems(params IEnumerable<string> items)
{
    foreach (var item in items)
    {
        Console.WriteLine(item);
    }
}

// New LINQ methods
var numbers = new[] { 1, 2, 3, 4, 5 };
var result = numbers.CountBy(x => x % 2 == 0 ? ""even"" : ""odd"");
// Returns: { (""odd"", 3), (""even"", 2) }"
                    },
                    new CodeExample
                    {
                        Title = ".NET Aspire",
                        Description = "Cloud-native development stack",
                        Code = @"// AppHost project
var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis(""cache"");
var db = builder.AddPostgres(""postgres"")
    .AddDatabase(""mydb"");

var api = builder.AddProject<Projects.MyApi>(""api"")
    .WithReference(cache)
    .WithReference(db);

builder.AddProject<Projects.MyWeb>(""web"")
    .WithReference(api);

builder.Build().Run();"
                    }
                }
            }
        };
    }
}
