namespace SDT621_PM04;

public sealed class PayrollResult
{
    public PayrollResult(
        string contractorName, 
        decimal hoursWorked, 
        int numberOfDependents, 
        decimal grossPay, 
        decimal uifDeduction, 
        decimal payeDeduction, 
        decimal membershipFee, 
        decimal totalDeductions, 
        decimal netPay
        )
    {
        ContractorName = contractorName;
        HoursWorked = hoursWorked;
        NumberOfDependents = numberOfDependents;
        GrossPay = grossPay;
        UifDeduction = uifDeduction;
        PayeDeduction = payeDeduction;
        MembershipFee = membershipFee;
        TotalDeductions = totalDeductions;
        NetPay = netPay;
    }

    public string ContractorName { get; }
    public decimal HoursWorked { get; }
    public int NumberOfDependents { get; }
    public decimal GrossPay { get; }
    public decimal UifDeduction { get; }
    public decimal PayeDeduction { get; }
    public decimal MembershipFee { get; }
    public decimal TotalDeductions { get; }
    public decimal NetPay { get; }
}
