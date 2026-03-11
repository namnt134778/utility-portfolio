namespace PortfolioBuilder.Domain.Enums;

public static class BlockType
{
    public const string Hero = "hero";
    public const string About = "about";
    public const string Skills = "skills";
    public const string Projects = "projects";
    public const string Experience = "experience";
    public const string Education = "education";
    public const string Contact = "contact";
    public const string Custom = "custom";

    public static readonly string[] All = { Hero, About, Skills, Projects, Experience, Education, Contact, Custom };
}
