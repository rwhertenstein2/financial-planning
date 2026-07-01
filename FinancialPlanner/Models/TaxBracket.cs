using SQLite;

namespace FinancialPlanner.Models;

[Table("TaxBrackets")]
public class TaxBracket
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int Year { get; set; }

    public bool IsState { get; set; }

    public double IncomeMin { get; set; }

    public double IncomeMax { get; set; }

    public double TaxRate { get; set; }
}
