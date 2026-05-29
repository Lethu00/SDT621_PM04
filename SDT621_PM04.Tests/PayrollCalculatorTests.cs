using System.Globalization;
using System.Reflection;

namespace SDT621_PM04.Tests;

[TestClass]
public sealed class PayrollCalculatorTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    [TestCategory("Unit")]
    public void CalculateGrossPay_WithValidHours_ReturnsHoursMultipliedByHourlyRate()
    {
        var actual = PayrollCalculator.CalculateGrossPay(170m);

        TestContext.WriteLine($"Expected gross pay: 161500.00; Actual gross pay: {actual}");
        Assert.AreEqual(161500.00m, actual);
    }

    [TestMethod]
    [TestCategory("Unit")]
    public void CalculateUif_WithGrossPay_ReturnsOnePercent()
    {
        var actual = PayrollCalculator.CalculateUif(161500.00m);

        TestContext.WriteLine($"Expected UIF: 1615.00; Actual UIF: {actual}");
        Assert.AreEqual(1615.00m, actual);
    }

    [TestMethod]
    [TestCategory("Unit")]
    public void CalculateMembershipFee_WithGrossPay_ReturnsThirteenPercent()
    {
        var actual = PayrollCalculator.CalculateMembershipFee(161500.00m);

        TestContext.WriteLine($"Expected membership fee: 20995.00; Actual membership fee: {actual}");
        Assert.AreEqual(20995.00m, actual);
    }

    [TestMethod]
    [TestCategory("Unit")]
    public void CalculatePaye_WithDependents_AppliesSimplifiedSarsFormula()
    {
        var actual = PayrollCalculator.CalculatePaye(161500.00m, 3);

        TestContext.WriteLine($"Expected PAYE: 33410.31; Actual PAYE: {actual}");
        Assert.AreEqual(33410.31m, actual);
    }

    [TestMethod]
    [TestCategory("Unit")]
    public void CalculateNetPay_WithTotalDeductions_ReturnsGrossLessDeductions()
    {
        var actual = PayrollCalculator.CalculateNetPay(161500.00m, 56020.31m);

        TestContext.WriteLine($"Expected net pay: 105479.69; Actual net pay: {actual}");
        Assert.AreEqual(105479.69m, actual);
    }

    [TestMethod]
    [TestCategory("Integration")]
    public void Calculate_WithValidInput_PassesGrossPayIntoAllDeductionCalculations()
    {
        var result = PayrollCalculator.Calculate("Amina Rizik Selemani", 170m, 3);

        TestContext.WriteLine(
            $"Gross={result.GrossPay}; UIF={result.UifDeduction}; PAYE={result.PayeDeduction}; " +
            $"Membership={result.MembershipFee}; Total={result.TotalDeductions}; Net={result.NetPay}");

        Assert.AreEqual(161500.00m, result.GrossPay);
        Assert.AreEqual(1615.00m, result.UifDeduction);
        Assert.AreEqual(33410.31m, result.PayeDeduction);
        Assert.AreEqual(20995.00m, result.MembershipFee);
        Assert.AreEqual(56020.31m, result.TotalDeductions);
        Assert.AreEqual(105479.69m, result.NetPay);
    }

    [TestMethod]
    [TestCategory("Validation")]
    public void TryValidate_WithInvalidValues_ReturnsUserFriendlyValidationErrors()
    {
        var isValid = PayrollInputValidator.TryValidate("", "-1", "11", out _, out _, out var errorMessage);

        TestContext.WriteLine(errorMessage);
        Assert.IsFalse(isValid);
        StringAssert.Contains(errorMessage, "Contractor name is required.");
        StringAssert.Contains(errorMessage, "Hours worked cannot be negative.");
        StringAssert.Contains(errorMessage, "Number of dependents cannot be greater than 10.");
    }

    [TestMethod]
    [TestCategory("Validation")]
    public void TryValidate_WithNonNumericValues_ReturnsNumericInputErrors()
    {
        var isValid = PayrollInputValidator.TryValidate("Amina Rizik Selemani", "abc", "two", out _, out _, out var errorMessage);

        TestContext.WriteLine(errorMessage);
        Assert.IsFalse(isValid);
        StringAssert.Contains(errorMessage, "Hours worked must be a numeric value.");
        StringAssert.Contains(errorMessage, "Number of dependents must be a whole number.");
    }

    [TestMethod]
    [TestCategory("Regression")]
    [TestCategory("Retest")]
    public void CalculatePaye_WithTenDependents_DoesNotProduceNegativeTax()
    {
        var actual = PayrollCalculator.CalculatePaye(950.00m, 10);

        TestContext.WriteLine($"Expected PAYE to stay non-negative after defect fix; Actual PAYE: {actual}");
        Assert.AreEqual(100.94m, actual);
    }

    [STATestMethod]
    [TestCategory("System")]
    public void FormWorkflow_WithValidInput_DisplaysCalculatedPayrollOutputs()
    {
        using var form = new Form1();

        SetText(form, "contractorNameTextBox", "Amina Rizik Selemani");
        SetText(form, "hoursWorkedTextBox", "170");
        SetText(form, "dependentsTextBox", "3");
        ClickButton(form, "calculateButton");

        var culture = CultureInfo.GetCultureInfo("en-ZA");
        Assert.AreEqual(161500.00m.ToString("C2", culture), GetText(form, "grossPayTextBox"));
        Assert.AreEqual(33410.31m.ToString("C2", culture), GetText(form, "payeDeductionTextBox"));
        Assert.AreEqual(1615.00m.ToString("C2", culture), GetText(form, "uifDeductionTextBox"));
        Assert.AreEqual(20995.00m.ToString("C2", culture), GetText(form, "membershipFeeTextBox"));
        Assert.AreEqual(56020.31m.ToString("C2", culture), GetText(form, "totalDeductionsTextBox"));
        Assert.AreEqual(105479.69m.ToString("C2", culture), GetText(form, "netPayTextBox"));

        TestContext.WriteLine("System workflow completed: input -> button click -> calculation -> output fields.");
    }

    [STATestMethod]
    [TestCategory("System")]
    public void ResetButton_AfterCalculation_ClearsInputsAndOutputs()
    {
        using var form = new Form1();

        SetText(form, "contractorNameTextBox", "Amina Rizik Selemani");
        SetText(form, "hoursWorkedTextBox", "170");
        SetText(form, "dependentsTextBox", "3");
        ClickButton(form, "calculateButton");
        ClickButton(form, "resetButton");

        Assert.AreEqual(string.Empty, GetText(form, "contractorNameTextBox"));
        Assert.AreEqual(string.Empty, GetText(form, "hoursWorkedTextBox"));
        Assert.AreEqual(string.Empty, GetText(form, "dependentsTextBox"));
        Assert.AreEqual(string.Empty, GetText(form, "netPayTextBox"));
    }

    [STATestMethod]
    [TestCategory("System")]
    public void ExitButton_WhenClicked_ClosesTheForm()
    {
        using var form = new Form1();

        ClickButton(form, "exitButton");

        Assert.IsTrue(form.IsDisposed);
        TestContext.WriteLine("Exit workflow completed: exit button closes the form.");
    }

    private static T Find<T>(Form form, string name)
        where T : Control
    {
        return form.Controls.Find(name, true).OfType<T>().Single();
    }

    private static void SetText(Form form, string controlName, string value)
    {
        Find<TextBox>(form, controlName).Text = value;
    }

    private static void ClickButton(Form form, string controlName)
    {
        var button = Find<Button>(form, controlName);
        typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(button, [EventArgs.Empty]);
    }

    private static string GetText(Form form, string controlName)
    {
        return Find<TextBox>(form, controlName).Text;
    }
}
