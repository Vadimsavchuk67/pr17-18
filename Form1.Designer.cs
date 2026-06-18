namespace PR17_18_MultipleFormsCalculator;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlDisplay = new Panel();
        lblDisplay = new Label();
        pnlPower = new Panel();
        radioOn = new RadioButton();
        radioOff = new RadioButton();
        tlpButtonsPanel = new TableLayoutPanel();
        btnClearEntry = new Button();
        btnBackspace = new Button();
        btnPercent = new Button();
        btnDivide = new Button();
        btn7 = new Button();
        btn8 = new Button();
        btn9 = new Button();
        btnMultiply = new Button();
        btn4 = new Button();
        btn5 = new Button();
        btn6 = new Button();
        btnMinus = new Button();
        btn1 = new Button();
        btn2 = new Button();
        btn3 = new Button();
        btnPlus = new Button();
        btn0 = new Button();
        btnDecimal = new Button();
        btnEquals = new Button();
        pnlDisplay.SuspendLayout();
        pnlPower.SuspendLayout();
        tlpButtonsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // pnlDisplay
        // 
        pnlDisplay.BackColor = SystemColors.Control;
        pnlDisplay.Controls.Add(lblDisplay);
        pnlDisplay.Dock = DockStyle.Top;
        pnlDisplay.Location = new Point(0, 0);
        pnlDisplay.Name = "pnlDisplay";
        pnlDisplay.Padding = new Padding(5);
        pnlDisplay.Size = new Size(384, 80);
        pnlDisplay.TabIndex = 0;
        // 
        // lblDisplay
        // 
        lblDisplay.AutoSize = false;
        lblDisplay.BackColor = Color.White;
        lblDisplay.BorderStyle = BorderStyle.FixedSingle;
        lblDisplay.Dock = DockStyle.Fill;
        lblDisplay.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
        lblDisplay.ForeColor = Color.Black;
        lblDisplay.Location = new Point(5, 5);
        lblDisplay.Name = "lblDisplay";
        lblDisplay.Padding = new Padding(8, 0, 8, 0);
        lblDisplay.Size = new Size(374, 70);
        lblDisplay.TabIndex = 0;
        lblDisplay.Text = "0";
        lblDisplay.TextAlign = ContentAlignment.MiddleRight;
        lblDisplay.TextChanged += lblDisplay_TextChanged;
        // 
        // pnlPower
        // 
        pnlPower.Controls.Add(radioOff);
        pnlPower.Controls.Add(radioOn);
        pnlPower.Dock = DockStyle.Top;
        pnlPower.Location = new Point(0, 80);
        pnlPower.Name = "pnlPower";
        pnlPower.Padding = new Padding(12, 6, 12, 6);
        pnlPower.Size = new Size(384, 44);
        pnlPower.TabIndex = 1;
        // 
        // radioOn
        // 
        radioOn.AutoSize = true;
        radioOn.Checked = true;
        radioOn.ForeColor = Color.DarkGreen;
        radioOn.Location = new Point(16, 10);
        radioOn.Name = "radioOn";
        radioOn.Size = new Size(52, 24);
        radioOn.TabIndex = 0;
        radioOn.TabStop = true;
        radioOn.Text = "ON";
        radioOn.UseVisualStyleBackColor = true;
        radioOn.CheckedChanged += radioOn_CheckedChanged;
        // 
        // radioOff
        // 
        radioOff.AutoSize = true;
        radioOff.ForeColor = Color.Red;
        radioOff.Location = new Point(92, 10);
        radioOff.Name = "radioOff";
        radioOff.Size = new Size(57, 24);
        radioOff.TabIndex = 1;
        radioOff.Text = "OFF";
        radioOff.UseVisualStyleBackColor = true;
        radioOff.CheckedChanged += radioOff_CheckedChanged;
        // 
        // tlpButtonsPanel
        // 
        tlpButtonsPanel.ColumnCount = 4;
        tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpButtonsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpButtonsPanel.Controls.Add(btnClearEntry, 0, 0);
        tlpButtonsPanel.Controls.Add(btnBackspace, 1, 0);
        tlpButtonsPanel.Controls.Add(btnPercent, 2, 0);
        tlpButtonsPanel.Controls.Add(btnDivide, 3, 0);
        tlpButtonsPanel.Controls.Add(btn7, 0, 1);
        tlpButtonsPanel.Controls.Add(btn8, 1, 1);
        tlpButtonsPanel.Controls.Add(btn9, 2, 1);
        tlpButtonsPanel.Controls.Add(btnMultiply, 3, 1);
        tlpButtonsPanel.Controls.Add(btn4, 0, 2);
        tlpButtonsPanel.Controls.Add(btn5, 1, 2);
        tlpButtonsPanel.Controls.Add(btn6, 2, 2);
        tlpButtonsPanel.Controls.Add(btnMinus, 3, 2);
        tlpButtonsPanel.Controls.Add(btn1, 0, 3);
        tlpButtonsPanel.Controls.Add(btn2, 1, 3);
        tlpButtonsPanel.Controls.Add(btn3, 2, 3);
        tlpButtonsPanel.Controls.Add(btnPlus, 3, 3);
        tlpButtonsPanel.Controls.Add(btn0, 0, 4);
        tlpButtonsPanel.Controls.Add(btnDecimal, 1, 4);
        tlpButtonsPanel.Controls.Add(btnEquals, 2, 4);
        tlpButtonsPanel.Dock = DockStyle.Fill;
        tlpButtonsPanel.Location = new Point(0, 124);
        tlpButtonsPanel.Name = "tlpButtonsPanel";
        tlpButtonsPanel.Padding = new Padding(6);
        tlpButtonsPanel.RowCount = 5;
        tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tlpButtonsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        tlpButtonsPanel.Size = new Size(384, 417);
        tlpButtonsPanel.TabIndex = 2;
        // 
        // buttons
        // 
        ConfigureButton(btnClearEntry, "btnClearEntry", "CE");
        btnClearEntry.ForeColor = Color.OrangeRed;
        ConfigureButton(btnBackspace, "btnBackspace", "←");
        ConfigureButton(btnPercent, "btnPercent", "%");
        ConfigureButton(btnDivide, "btnDivide", "/");
        ConfigureButton(btn7, "btn7", "7");
        ConfigureButton(btn8, "btn8", "8");
        ConfigureButton(btn9, "btn9", "9");
        ConfigureButton(btnMultiply, "btnMultiply", "*");
        ConfigureButton(btn4, "btn4", "4");
        ConfigureButton(btn5, "btn5", "5");
        ConfigureButton(btn6, "btn6", "6");
        ConfigureButton(btnMinus, "btnMinus", "-");
        ConfigureButton(btn1, "btn1", "1");
        ConfigureButton(btn2, "btn2", "2");
        ConfigureButton(btn3, "btn3", "3");
        ConfigureButton(btnPlus, "btnPlus", "+");
        ConfigureButton(btn0, "btn0", "0");
        ConfigureButton(btnDecimal, "btnDecimal", ".");
        ConfigureButton(btnEquals, "btnEquals", "=");
        tlpButtonsPanel.SetColumnSpan(btnEquals, 2);
        btnClearEntry.Click += btnClearEntry_Click;
        btnBackspace.Click += btnBackspace_Click;
        btnPercent.Click += btnPercent_Click;
        btnDivide.Click += btnDivide_Click;
        btnMultiply.Click += btnMultiply_Click;
        btnMinus.Click += btnMinus_Click;
        btnPlus.Click += btnPlus_Click;
        btnEquals.Click += btnEquals_Click;
        btn0.Click += NumberButton_Click;
        btn1.Click += NumberButton_Click;
        btn2.Click += NumberButton_Click;
        btn3.Click += NumberButton_Click;
        btn4.Click += NumberButton_Click;
        btn5.Click += NumberButton_Click;
        btn6.Click += NumberButton_Click;
        btn7.Click += NumberButton_Click;
        btn8.Click += NumberButton_Click;
        btn9.Click += NumberButton_Click;
        btnDecimal.Click += NumberButton_Click;
        // 
        // Form1
        // 
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(384, 541);
        Controls.Add(tlpButtonsPanel);
        Controls.Add(pnlPower);
        Controls.Add(pnlDisplay);
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(320, 460);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Калькулятор";
        KeyDown += Form1_KeyDown;
        pnlDisplay.ResumeLayout(false);
        pnlPower.ResumeLayout(false);
        pnlPower.PerformLayout();
        tlpButtonsPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private void ConfigureButton(Button button, string name, string text)
    {
        button.Dock = DockStyle.Fill;
        button.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point);
        button.Margin = new Padding(2);
        button.Name = name;
        button.TabIndex = 0;
        button.Text = text;
        button.UseVisualStyleBackColor = true;
    }

    private Panel pnlDisplay;
    private Label lblDisplay;
    private Panel pnlPower;
    private RadioButton radioOn;
    private RadioButton radioOff;
    private TableLayoutPanel tlpButtonsPanel;
    private Button btnClearEntry;
    private Button btnBackspace;
    private Button btnPercent;
    private Button btnDivide;
    private Button btn7;
    private Button btn8;
    private Button btn9;
    private Button btnMultiply;
    private Button btn4;
    private Button btn5;
    private Button btn6;
    private Button btnMinus;
    private Button btn1;
    private Button btn2;
    private Button btn3;
    private Button btnPlus;
    private Button btn0;
    private Button btnDecimal;
    private Button btnEquals;
}
