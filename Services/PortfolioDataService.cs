using TajMuhammadPortfolio.Models;

namespace TajMuhammadPortfolio.Services;

public sealed class PortfolioDataService
{
    public string Name => "Taj Muhammad";
    public string Role => ".NET Developer";
    public string Location => "Islamabad, Pakistan";
    public string Email => "mktajmuhammad@gmail.com";
    public string PhoneWhatsApp => "923485041390";
    public string GitHubUserName => "iamtajmk";
    public string PortfolioUrl => "https://iamtajmk.github.io";
    public string ResumePath => "resume/Taj_Muhammad_Resume.pdf";

    public IReadOnlyList<SocialLink> SocialLinks { get; } = new List<SocialLink>
    {
        new("GitHub", "https://github.com/iamtajmk", "github", "github.com/iamtajmk", true),
        new("LinkedIn", "https://www.linkedin.com/in/taj-khan-388648265", "linkedin", "linkedin.com/in/taj-khan-388648265", true),
        new("WhatsApp", "https://wa.me/923485041390", "whatsapp", "Message on WhatsApp", true),
        new("Email", "mailto:mktajmuhammad@gmail.com", "email", "mktajmuhammad@gmail.com", true),
        new("Facebook", "#", "facebook", "Add Facebook URL", false),
        new("Instagram", "#", "instagram", "Add Instagram URL", false),
        new("Twitter/X", "#", "x", "Add X URL", false),
        new("Discord", "#", "discord", "Add Discord URL", false)
    };

    public IReadOnlyList<StatItem> SnapshotStats { get; } = new List<StatItem>
    {
        new("3+", "Years", "Professional .NET development experience"),
        new("HRMS", "Domain", "Enterprise HR and business applications"),
        new("SQL", "Focus", "Reports, stored procedures, and optimization"),
        new("CI/CD", "Delivery", "Azure DevOps and Git-based workflows")
    };

    public IReadOnlyList<SkillCategory> SkillCategories { get; } = new List<SkillCategory>
    {
        new("Programming Languages", "</>", "Core programming and query languages used across enterprise applications.", new List<SkillItem>
        {
            new("C#", 88, "indigo"),
            new("JavaScript", 72, "amber"),
            new("SQL", 86, "teal")
        }),

        new("Frameworks", "▣", "Microsoft web frameworks and productivity APIs used in production modules.", new List<SkillItem>
        {
            new("ASP.NET Core", 84, "indigo"),
            new("ASP.NET MVC", 88, "teal"),
            new("Blazor", 78, "coral"),
            new("LINQ", 82, "amber"),
            new("ADO.NET", 76, "slate")
        }),

        new("Frontend", "◫", "Responsive UI implementation and browser-side integration for business workflows.", new List<SkillItem>
        {
            new("HTML5", 86, "coral"),
            new("CSS3", 80, "indigo"),
            new("Bootstrap", 84, "teal"),
            new("Ajax", 75, "amber"),
            new("SignalR", 72, "slate")
        }),

        new("Backend", "⧉", "API development, business logic, service integration, and maintainable backend structure.", new List<SkillItem>
        {
            new("REST APIs", 86, "teal"),
            new("Business Modules", 86, "indigo"),
            new("Repository Pattern", 80, "amber"),
            new("OOP", 84, "coral")
        }),

        new("Databases", "◉", "Database-backed application development with reporting and stored procedure optimization.", new List<SkillItem>
        {
            new("SQL Server", 88, "teal"),
            new("Stored Procedures", 86, "amber"),
            new("MySQL", 68, "slate"),
            new("PostgreSQL", 64, "indigo")
        }),

        new("Cloud & DevOps", "☁", "Version control, CI/CD, deployment flow, and team delivery practices.", new List<SkillItem>
        {
            new("Azure", 70, "indigo"),
            new("Azure DevOps", 80, "teal"),
            new("Git", 84, "coral"),
            new("GitHub", 82, "slate")
        }),

        new("Architecture", "◇", "Clean structure for enterprise codebases and long-running business systems.", new List<SkillItem>
        {
            new("MVC", 86, "indigo"),
            new("Agile", 78, "teal"),
            new("Performance Optimization", 82, "amber"),
            new("Legacy Modernization", 78, "coral")
        }),

        new("Tools", "⚙", "Practical development tools used for implementation, debugging, and delivery.", new List<SkillItem>
        {
            new("Visual Studio", 88, "indigo"),
            new("SQL Server Management Studio", 86, "teal"),
            new("GitHub", 82, "slate"),
            new("Azure DevOps Boards", 78, "amber")
        })
    };

    public IReadOnlyList<ExperienceItem> Experiences { get; } = new List<ExperienceItem>
    {
        new(
            ".NET Developer",
            "FBM Solutions",
            "2023 - Present",
            "Islamabad, Pakistan",
            "Developing and maintaining enterprise web applications, HRMS workflows, business modules, REST APIs, SQL reports, and legacy application features using the Microsoft technology stack.",
            new List<string>
            {
                "Built and enhanced Attendance, Employee Profile, and Company Structure modules for enterprise HRMS platforms.",
                "Developed backend logic, UI workflows, REST API integrations, and database-backed business features.",
                "Optimized SQL Server reports, stored procedures, and queries to improve reliability and performance.",
                "Supported Azure DevOps CI/CD workflows, Git-based collaboration, bug fixing, and production issue resolution.",
                "Maintained legacy USA business applications while improving existing modules and preserving compatibility."
            },
            new List<string> { "C#", "ASP.NET MVC", "ASP.NET Core", "Blazor", "SQL Server", "REST APIs", "Azure DevOps", "Git" })
    };

    public IReadOnlyList<ProjectItem> Projects { get; } = new List<ProjectItem>
    {
        new(
            "IMARAT HRMS",
            "Company Project - Private Source Code",
            "images/projects/imarat.png",
            "Enterprise HRMS platform supporting HR operations, employee management, attendance workflows, recruitment processes, and business reporting modules.",
            new List<string> { "ASP.NET MVC", "ASP.NET Core", "C#", "SQL Server", "Bootstrap", "Azure DevOps" },
            new List<string> { "Recruitment workflows", "Attendance features", "Employee profile workflows", "SQL reports", "Business module enhancements" },
            "#",
            "#",
            "#"),

        new(
            "Trackk HRMIS",
            "Company Project - Private Source Code",
            "images/projects/trackk.png",
            "HRMIS solution focused on automating HR operations, managing workforce data, and streamlining attendance, employee profile, and company structure processes.",
            new List<string> { "ASP.NET Core", "Blazor", "C#", "SQL Server", "SignalR", "REST APIs" },
            new List<string> { "Attendance module", "Employee profile module", "Company structure module", "Real-time interactions", "Business workflow support" },
            "#",
            "#",
            "#"),

        new(
            "USA Legacy Applications",
            "Company Project - Private Source Code",
            "images/projects/legacy.png",
            "Maintenance and enhancement of legacy business applications with focus on stability, bug fixing, stored procedure optimization, and modernization support.",
new List<string> { "ASP.NET MVC", "ASP.NET Web Forms", "C#", "ADO.NET", "SQL Server", "Stored Procedures", "JavaScript" },
new List<string> { "Legacy maintenance", "Report optimization", "Stored procedure improvements", "Bug fixing", "Business workflow enhancements" },
            "#",
            "#",
            "#")
    };

    public IReadOnlyList<CertificateItem> Certificates { get; } = new List<CertificateItem>
    {
        new("Add Certificate", "Issuer Name", "Placeholder", "images/certificates/certificate-1.png", "#"),
        new("Add Certificate", "Issuer Name", "Placeholder", "images/certificates/certificate-2.png", "#"),
        new("Add Certificate", "Issuer Name", "Placeholder", "images/certificates/certificate-3.png", "#")
    };

    public IReadOnlyList<GalleryItem> GalleryItems { get; } = new List<GalleryItem>
{
    new("IMARAT HRMS Dashboard", "Enterprise HRMS dashboard preview with attendance, leaves, and employee information.", "images/projects/imarat.png"),
    new("Trackk HRMS Dashboard", "Modern HRMS interface showing employee management, attendance tracking, and real-time HR insights.", "images/projects/trackk.png"),
    new("Legacy Apps Modernization", "Legacy MVC and Web Forms application modernization for course, student, instructor, and calendar workflows.", "images/projects/legacy.png")
};

    public IReadOnlyList<TestimonialItem> Testimonials { get; } = new List<TestimonialItem>
{
    new(
        "Anees Ur Rehman",
        "Senior Software Engineer / Team Lead",
        "Taj worked on enterprise HRMS modules with strong problem-solving skills in .NET, SQL Server, and business workflow development. He consistently handled bugs and improvements with attention to detail.",
        "images/profile/anees.JPEG"
    ),

    new(
        "Nisar Ahmad Khan",
        "Senior Dot Net Engineer",
        "Taj contributed to HRMS modules including Attendance, Employee Profile, and Company Structure. His work supported reliable business workflows and improved application maintainability.",
        "images/profile/nisar.JPEG"
    )
};

    public IReadOnlyList<BlogPost> BlogPosts { get; } = new List<BlogPost>
{
    new(
        "Designing Maintainable .NET Business Modules",
        ".NET Architecture",
        "Practical notes on structuring enterprise modules, services, and database access cleanly.",
        "5 min read",
        "/articles/maintainable-dotnet-business-modules"
    ),

    new(
        "SQL Stored Procedure Optimization Notes",
        "Database",
        "Practical SQL Server notes for improving stored procedure performance and maintainability.",
        "4 min read",
        "/articles/sql-stored-procedure-optimization-notes"
    ),

    new(
        "Blazor Components for Business Applications",
        "Blazor",
        "A practical guide to creating reusable Razor components for enterprise business applications.",
        "6 min read",
        "/articles/blazor-components-for-business-applications"
    )
};
}
