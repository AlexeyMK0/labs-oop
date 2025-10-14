namespace Itmo.ObjectOrientedProgramming.Lab2.MessageModel;

public readonly record struct ImportanceLevel
{
    private readonly int _importancePoints;

    public static ImportanceLevel EverydayMessage { get; } = new ImportanceLevel(0);

    public static ImportanceLevel Low { get; } = new ImportanceLevel(100);

    public static ImportanceLevel Medium { get; } = new ImportanceLevel(200);

    public static ImportanceLevel High { get; } = new ImportanceLevel(300);

    private ImportanceLevel(int importancePoints)
    {
        _importancePoints = importancePoints;
    }

    public static bool operator <(ImportanceLevel x, ImportanceLevel y)
        => x._importancePoints < y._importancePoints;

    public static bool operator >(ImportanceLevel x, ImportanceLevel y)
        => x._importancePoints > y._importancePoints;

    public static bool operator <=(ImportanceLevel x, ImportanceLevel y)
        => x._importancePoints <= y._importancePoints;

    public static bool operator >=(ImportanceLevel x, ImportanceLevel y)
        => x._importancePoints >= y._importancePoints;
}