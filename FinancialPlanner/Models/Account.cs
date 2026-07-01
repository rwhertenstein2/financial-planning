using SQLite;

namespace FinancialPlanner.Models;

[Table("Accounts")]
public class Account
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Name { get; set; } = string.Empty;

    public double CurrentBalance { get; set; }

    public double AnnualGrowthRate { get; set; }
}
