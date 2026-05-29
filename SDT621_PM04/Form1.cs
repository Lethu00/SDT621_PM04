using System.Globalization;

namespace SDT621_PM04;

public partial class Form1 : Form
{
    private readonly CultureInfo currencyCulture = CultureInfo.GetCultureInfo("en-ZA");

    public Form1()
    {
        InitializeComponent();
        ClearOutputFields();
    }

    private void CalculateButton_Click(object sender, EventArgs e)
    {
        if (!PayrollInputValidator.TryValidate(contractorNameTextBox.Text, hoursWorkedTextBox.Text, dependentsTextBox.Text, out var hoursWorked, out var numberOfDependents, out var errorMessage))
        {
            MessageBox.Show(errorMessage, "Invalid payroll details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = PayrollCalculator.Calculate(contractorNameTextBox.Text, hoursWorked, numberOfDependents);
        DisplayPayrollResult(result);
    }

    private void ResetButton_Click(object sender, EventArgs e)
    {
        contractorNameTextBox.Clear();
        hoursWorkedTextBox.Clear();
        dependentsTextBox.Clear();
        ClearOutputFields();
        contractorNameTextBox.Focus();
    }

    private void ExitButton_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void DisplayPayrollResult(PayrollResult result)
    {
        grossPayTextBox.Text = FormatCurrency(result.GrossPay);
        payeDeductionTextBox.Text = FormatCurrency(result.PayeDeduction);
        uifDeductionTextBox.Text = FormatCurrency(result.UifDeduction);
        membershipFeeTextBox.Text = FormatCurrency(result.MembershipFee);
        totalDeductionsTextBox.Text = FormatCurrency(result.TotalDeductions);
        netPayTextBox.Text = FormatCurrency(result.NetPay);
    }

    private void ClearOutputFields()
    {
        grossPayTextBox.Clear();
        payeDeductionTextBox.Clear();
        uifDeductionTextBox.Clear();
        membershipFeeTextBox.Clear();
        totalDeductionsTextBox.Clear();
        netPayTextBox.Clear();
    }

    private string FormatCurrency(decimal value) => value.ToString("C2", currencyCulture);
}
