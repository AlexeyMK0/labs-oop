namespace Lab5.Infrastructure.Persistence.Config;

public class PersistenceOptions
{
    public PersistenceOptions(string systemPassword)
    {
        SystemPassword = systemPassword;
    }

    public string SystemPassword { get; set; } = string.Empty;
}