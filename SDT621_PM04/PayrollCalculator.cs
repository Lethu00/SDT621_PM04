namespace SDT621_PM04;

public static class PayrollCalculator
{
    public const decimal HourlyRate = 950.00m;
    public const decimal UifRate = 0.01m;
    public const decimal MembershipRate = 0.13m;
    public const decimal DependentRebateRate = 0.0575m;
    public const decimal PayeRate = 0.25m;

    public static decimal CalculateGrossPay(decimal hoursWorked) => Money(hoursWorked * HourlyRate);

    public static decimal CalculateUif(decimal grossPay) => Money(grossPay * UifRate);

    public static decimal CalculateMembershipFee(decimal grossPay) => Money(grossPay * MembershipRate);

    public static decimal CalculatePaye(decimal grossPay, int numberOfDependents)
    {
        var dependentRelief = grossPay * DependentRebateRate * numberOfDependents;
        var taxableAmount = Math.Max(0m, grossPay - dependentRelief);

        return Money(taxableAmount * PayeRate);
    }

    public static decimal CalculateTotalDeductions(decimal uifDeduction, decimal payeDeduction, decimal membershipFee)
    {
        return Money(uifDeduction + payeDeduction + membershipFee);
    }

    public static decimal CalculateNetPay(decimal grossPay, decimal totalDeductions)
    {
        return Money(grossPay - totalDeductions);
    }

    public static PayrollResult Calculate(string contractorName, decimal hoursWorked, int numberOfDependents)
    {
        var grossPay = CalculateGrossPay(hoursWorked);
        var uifDeduction = CalculateUif(grossPay);
        var payeDeduction = CalculatePaye(grossPay, numberOfDependents);
        var membershipFee = CalculateMembershipFee(grossPay);
        var totalDeductions = CalculateTotalDeductions(uifDeduction, payeDeduction, membershipFee);
        var netPay = CalculateNetPay(grossPay, totalDeductions);

        return new PayrollResult(
            contractorName.Trim(), 
            hoursWorked, 
            numberOfDependents, 
            grossPay, 
            uifDeduction, 
            payeDeduction, 
            membershipFee, 
            totalDeductions, 
            netPay);
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
