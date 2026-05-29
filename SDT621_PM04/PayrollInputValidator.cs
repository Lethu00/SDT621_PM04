using System.Globalization;

namespace SDT621_PM04;

public static class PayrollInputValidator
{
    public const int MaximumDependents = 10;

    public static bool TryValidate(
        string contractorName, 
        string hoursWorkedText, 
        string dependentsText, 
        out decimal hoursWorked, 
        out int numberOfDependents, 
        out string errorMessage)
    {
        var errors = new List<string>();
        hoursWorked = 0m;
        numberOfDependents = 0;

        if (string.IsNullOrWhiteSpace(contractorName))
        {
            errors.Add("Contractor name is required.");
        }

        if (string.IsNullOrWhiteSpace(hoursWorkedText))
        {
            errors.Add("Hours worked is required.");
        }
        else if (!decimal.TryParse(hoursWorkedText, NumberStyles.Number, CultureInfo.CurrentCulture, out hoursWorked))
        {
            errors.Add("Hours worked must be a numeric value.");
        }
        else if (hoursWorked < 0m)
        {
            errors.Add("Hours worked cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(dependentsText))
        {
            errors.Add("Number of dependents is required.");
        }
        else if (!int.TryParse(dependentsText, NumberStyles.Integer, CultureInfo.CurrentCulture, out numberOfDependents))
        {
            errors.Add("Number of dependents must be a whole number.");
        }
        else if (numberOfDependents < 0)
        {
            errors.Add("Number of dependents cannot be negative.");
        }
        else if (numberOfDependents > MaximumDependents)
        {
            errors.Add($"Number of dependents cannot be greater than {MaximumDependents}.");
        }

        errorMessage = string.Join(Environment.NewLine, errors);
        return errors.Count == 0;
    }
}
