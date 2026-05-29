namespace SDT621_PM04;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        contractorNameLabel = new Label();
        hoursWorkedLabel = new Label();
        dependentsLabel = new Label();

        contractorNameTextBox = new TextBox();
        hoursWorkedTextBox = new TextBox();
        dependentsTextBox = new TextBox();

        calculateButton = new Button();
        resetButton = new Button();
        exitButton = new Button();

        grossPayLabel = new Label();
        payeDeductionLabel = new Label();
        uifDeductionLabel = new Label();
        membershipFeeLabel = new Label();
        totalDeductionsLabel = new Label();
        netPayLabel = new Label();

        grossPayTextBox = new TextBox();
        payeDeductionTextBox = new TextBox();
        uifDeductionTextBox = new TextBox();
        membershipFeeTextBox = new TextBox();
        totalDeductionsTextBox = new TextBox();
        netPayTextBox = new TextBox();

        SuspendLayout();

        // =========================
        // FORM TITLE
        // =========================
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(180, 55);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(478, 45);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Mzansi Tech Contractors";

        // =========================
        // LEFT SIDE LABELS
        // =========================

        // Contractor Name label
        contractorNameLabel.AutoSize = true;
        contractorNameLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        contractorNameLabel.ForeColor = Color.White;
        contractorNameLabel.Location = new Point(60, 170);
        contractorNameLabel.Name = "contractorNameLabel";
        contractorNameLabel.Size = new Size(171, 25);
        contractorNameLabel.TabIndex = 1;
        contractorNameLabel.Text = "Contractor Name";

        // Hours Worked label
        hoursWorkedLabel.AutoSize = true;
        hoursWorkedLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        hoursWorkedLabel.ForeColor = Color.White;
        hoursWorkedLabel.Location = new Point(60, 235);
        hoursWorkedLabel.Name = "hoursWorkedLabel";
        hoursWorkedLabel.Size = new Size(142, 25);
        hoursWorkedLabel.TabIndex = 2;
        hoursWorkedLabel.Text = "Hours Worked";

        // Dependents label
        dependentsLabel.AutoSize = true;
        dependentsLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        dependentsLabel.ForeColor = Color.White;
        dependentsLabel.Location = new Point(60, 300);
        dependentsLabel.Name = "dependentsLabel";
        dependentsLabel.Size = new Size(221, 25);
        dependentsLabel.TabIndex = 3;
        dependentsLabel.Text = "Number of Dependents";

        // =========================
        // INPUT TEXTBOXES
        // Added more horizontal spacing
        // =========================

        contractorNameTextBox.Font = new Font("Segoe UI", 12F);
        contractorNameTextBox.Location = new Point(320, 167);
        contractorNameTextBox.Name = "contractorNameTextBox";
        contractorNameTextBox.Size = new Size(240, 29);
        contractorNameTextBox.TabIndex = 4;

        hoursWorkedTextBox.Font = new Font("Segoe UI", 12F);
        hoursWorkedTextBox.Location = new Point(320, 232);
        hoursWorkedTextBox.Name = "hoursWorkedTextBox";
        hoursWorkedTextBox.Size = new Size(240, 29);
        hoursWorkedTextBox.TabIndex = 5;

        dependentsTextBox.Font = new Font("Segoe UI", 12F);
        dependentsTextBox.Location = new Point(320, 297);
        dependentsTextBox.Name = "dependentsTextBox";
        dependentsTextBox.Size = new Size(240, 29);
        dependentsTextBox.TabIndex = 6;

        // =========================
        // BUTTONS
        // =========================

        calculateButton.BackColor = SystemColors.ControlLightLight;
        calculateButton.Font = new Font("Segoe UI", 11F);
        calculateButton.Location = new Point(120, 370);
        calculateButton.Name = "calculateButton";
        calculateButton.Size = new Size(153, 45);
        calculateButton.TabIndex = 7;
        calculateButton.Text = "Calculate Net Pay";
        calculateButton.UseVisualStyleBackColor = false;
        calculateButton.Click += CalculateButton_Click;

        resetButton.BackColor = SystemColors.ControlLightLight;
        resetButton.Font = new Font("Segoe UI", 11F);
        resetButton.Location = new Point(300, 370);
        resetButton.Name = "resetButton";
        resetButton.Size = new Size(88, 45);
        resetButton.TabIndex = 8;
        resetButton.Text = "Reset";
        resetButton.UseVisualStyleBackColor = false;
        resetButton.Click += ResetButton_Click;

        exitButton.BackColor = SystemColors.ControlLightLight;
        exitButton.Font = new Font("Segoe UI", 11F);
        exitButton.Location = new Point(420, 370);
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(88, 45);
        exitButton.TabIndex = 9;
        exitButton.Text = "Exit";
        exitButton.UseVisualStyleBackColor = false;
        exitButton.Click += ExitButton_Click;

        // =========================
        // RIGHT SIDE LABELS
        // =========================

        grossPayLabel.AutoSize = true;
        grossPayLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        grossPayLabel.ForeColor = Color.White;
        grossPayLabel.Location = new Point(650, 170);
        grossPayLabel.Name = "grossPayLabel";
        grossPayLabel.Size = new Size(105, 25);
        grossPayLabel.TabIndex = 10;
        grossPayLabel.Text = "Gross Pay:";

        payeDeductionLabel.AutoSize = true;
        payeDeductionLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        payeDeductionLabel.ForeColor = Color.White;
        payeDeductionLabel.Location = new Point(590, 220);
        payeDeductionLabel.Name = "payeDeductionLabel";
        payeDeductionLabel.Size = new Size(162, 25);
        payeDeductionLabel.TabIndex = 11;
        payeDeductionLabel.Text = "PAYE Deduction:";

        uifDeductionLabel.AutoSize = true;
        uifDeductionLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        uifDeductionLabel.ForeColor = Color.White;
        uifDeductionLabel.Location = new Point(605, 270);
        uifDeductionLabel.Name = "uifDeductionLabel";
        uifDeductionLabel.Size = new Size(147, 25);
        uifDeductionLabel.TabIndex = 12;
        uifDeductionLabel.Text = "UIF Deduction:";

        membershipFeeLabel.AutoSize = true;
        membershipFeeLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        membershipFeeLabel.ForeColor = Color.White;
        membershipFeeLabel.Location = new Point(585, 320);
        membershipFeeLabel.Name = "membershipFeeLabel";
        membershipFeeLabel.Size = new Size(167, 25);
        membershipFeeLabel.TabIndex = 13;
        membershipFeeLabel.Text = "Membership Fee:";

        totalDeductionsLabel.AutoSize = true;
        totalDeductionsLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        totalDeductionsLabel.ForeColor = Color.White;
        totalDeductionsLabel.Location = new Point(580, 370);
        totalDeductionsLabel.Name = "totalDeductionsLabel";
        totalDeductionsLabel.Size = new Size(173, 25);
        totalDeductionsLabel.TabIndex = 14;
        totalDeductionsLabel.Text = "Total Deductions:";

        netPayLabel.AutoSize = true;
        netPayLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        netPayLabel.ForeColor = Color.White;
        netPayLabel.Location = new Point(670, 420);
        netPayLabel.Name = "netPayLabel";
        netPayLabel.Size = new Size(82, 25);
        netPayLabel.TabIndex = 15;
        netPayLabel.Text = "Net Pay:";

        // =========================
        // OUTPUT TEXTBOXES
        // Added spacing so labels do not overlap
        // =========================

        grossPayTextBox.BackColor = SystemColors.ControlLight;
        grossPayTextBox.Font = new Font("Segoe UI", 12F);
        grossPayTextBox.Location = new Point(790, 167);
        grossPayTextBox.Name = "grossPayTextBox";
        grossPayTextBox.ReadOnly = true;
        grossPayTextBox.Size = new Size(150, 29);
        grossPayTextBox.TabIndex = 16;

        payeDeductionTextBox.BackColor = SystemColors.ControlLight;
        payeDeductionTextBox.Font = new Font("Segoe UI", 12F);
        payeDeductionTextBox.Location = new Point(790, 217);
        payeDeductionTextBox.Name = "payeDeductionTextBox";
        payeDeductionTextBox.ReadOnly = true;
        payeDeductionTextBox.Size = new Size(150, 29);
        payeDeductionTextBox.TabIndex = 17;

        uifDeductionTextBox.BackColor = SystemColors.ControlLight;
        uifDeductionTextBox.Font = new Font("Segoe UI", 12F);
        uifDeductionTextBox.Location = new Point(790, 267);
        uifDeductionTextBox.Name = "uifDeductionTextBox";
        uifDeductionTextBox.ReadOnly = true;
        uifDeductionTextBox.Size = new Size(150, 29);
        uifDeductionTextBox.TabIndex = 18;

        membershipFeeTextBox.BackColor = SystemColors.ControlLight;
        membershipFeeTextBox.Font = new Font("Segoe UI", 12F);
        membershipFeeTextBox.Location = new Point(790, 317);
        membershipFeeTextBox.Name = "membershipFeeTextBox";
        membershipFeeTextBox.ReadOnly = true;
        membershipFeeTextBox.Size = new Size(150, 29);
        membershipFeeTextBox.TabIndex = 19;

        totalDeductionsTextBox.BackColor = SystemColors.ControlLight;
        totalDeductionsTextBox.Font = new Font("Segoe UI", 12F);
        totalDeductionsTextBox.Location = new Point(790, 367);
        totalDeductionsTextBox.Name = "totalDeductionsTextBox";
        totalDeductionsTextBox.ReadOnly = true;
        totalDeductionsTextBox.Size = new Size(150, 29);
        totalDeductionsTextBox.TabIndex = 20;

        netPayTextBox.BackColor = SystemColors.ControlLight;
        netPayTextBox.Font = new Font("Segoe UI", 12F);
        netPayTextBox.Location = new Point(790, 417);
        netPayTextBox.Name = "netPayTextBox";
        netPayTextBox.ReadOnly = true;
        netPayTextBox.Size = new Size(150, 29);
        netPayTextBox.TabIndex = 21;

        // =========================
        // FORM SETTINGS
        // =========================

        AcceptButton = calculateButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Navy;

        // Reset button works when ESC is pressed
        CancelButton = resetButton;

        ClientSize = new Size(1020, 500);

        // Add controls to form
        Controls.Add(netPayTextBox);
        Controls.Add(totalDeductionsTextBox);
        Controls.Add(membershipFeeTextBox);
        Controls.Add(uifDeductionTextBox);
        Controls.Add(payeDeductionTextBox);
        Controls.Add(grossPayTextBox);

        Controls.Add(netPayLabel);
        Controls.Add(totalDeductionsLabel);
        Controls.Add(membershipFeeLabel);
        Controls.Add(uifDeductionLabel);
        Controls.Add(payeDeductionLabel);
        Controls.Add(grossPayLabel);

        Controls.Add(exitButton);
        Controls.Add(resetButton);
        Controls.Add(calculateButton);

        Controls.Add(dependentsTextBox);
        Controls.Add(hoursWorkedTextBox);
        Controls.Add(contractorNameTextBox);

        Controls.Add(dependentsLabel);
        Controls.Add(hoursWorkedLabel);
        Controls.Add(contractorNameLabel);

        Controls.Add(titleLabel);

        // Prevent resizing
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Mzansi Tech Contractors Payroll System";

        ResumeLayout(false);
        PerformLayout();
    }

    private Label titleLabel;
    private Label contractorNameLabel;
    private Label hoursWorkedLabel;
    private Label dependentsLabel;

    private TextBox contractorNameTextBox;
    private TextBox hoursWorkedTextBox;
    private TextBox dependentsTextBox;

    private Button calculateButton;
    private Button resetButton;
    private Button exitButton;

    private Label grossPayLabel;
    private Label payeDeductionLabel;
    private Label uifDeductionLabel;
    private Label membershipFeeLabel;
    private Label totalDeductionsLabel;
    private Label netPayLabel;

    private TextBox grossPayTextBox;
    private TextBox payeDeductionTextBox;
    private TextBox uifDeductionTextBox;
    private TextBox membershipFeeTextBox;
    private TextBox totalDeductionsTextBox;
    private TextBox netPayTextBox;
}