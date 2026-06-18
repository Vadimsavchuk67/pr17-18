namespace PR17_18_MultipleFormsCalculator;

partial class ConfirmClearForm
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
        messageLabel = new Label();
        buttonYes = new Button();
        buttonNo = new Button();
        SuspendLayout();
        // 
        // messageLabel
        // 
        messageLabel.AutoSize = false;
        messageLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
        messageLabel.ForeColor = Color.DarkOrange;
        messageLabel.Location = new Point(18, 22);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(430, 58);
        messageLabel.TabIndex = 0;
        messageLabel.Text = "Ви дійсно хочете очистити вміст калькулятора?";
        messageLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // buttonYes
        // 
        buttonYes.DialogResult = DialogResult.Yes;
        buttonYes.Location = new Point(138, 98);
        buttonYes.Name = "buttonYes";
        buttonYes.Size = new Size(94, 32);
        buttonYes.TabIndex = 1;
        buttonYes.Text = "Так";
        buttonYes.UseVisualStyleBackColor = true;
        buttonYes.Click += buttonYes_Click;
        // 
        // buttonNo
        // 
        buttonNo.DialogResult = DialogResult.No;
        buttonNo.Location = new Point(254, 98);
        buttonNo.Name = "buttonNo";
        buttonNo.Size = new Size(94, 32);
        buttonNo.TabIndex = 2;
        buttonNo.Text = "Ні";
        buttonNo.UseVisualStyleBackColor = true;
        buttonNo.Click += buttonNo_Click;
        // 
        // ConfirmClearForm
        // 
        AcceptButton = buttonYes;
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonNo;
        ClientSize = new Size(466, 151);
        Controls.Add(buttonNo);
        Controls.Add(buttonYes);
        Controls.Add(messageLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ConfirmClearForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Очистка стану калькулятора";
        ResumeLayout(false);
    }

    private Label messageLabel;
    private Button buttonYes;
    private Button buttonNo;
}
