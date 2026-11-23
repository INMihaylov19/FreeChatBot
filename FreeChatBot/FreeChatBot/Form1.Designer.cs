namespace FreeChatBot;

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
        InputLabel = new Label();
        TextBoxInput = new TextBox();
        ButtonSend = new Button();
        OutputLabel = new Label();
        TextBoxOutput = new TextBox();
        HintLabel = new Label();
        SuspendLayout();
        // 
        // InputLabel
        // 
        InputLabel.AutoSize = true;
        InputLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        InputLabel.Location = new Point(20, 20);
        InputLabel.Name = "InputLabel";
        InputLabel.Size = new Size(74, 20);
        InputLabel.TabIndex = 0;
        InputLabel.Text = "Your text";
        // 
        // TextBoxInput
        // 
        TextBoxInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        TextBoxInput.Location = new Point(20, 45);
        TextBoxInput.Multiline = true;
        TextBoxInput.Name = "TextBoxInput";
        TextBoxInput.ScrollBars = ScrollBars.Vertical;
        TextBoxInput.Size = new Size(744, 100);
        TextBoxInput.TabIndex = 1;
        // 
        // ButtonSend
        // 
        ButtonSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        ButtonSend.Location = new Point(650, 155);
        ButtonSend.Name = "ButtonSend";
        ButtonSend.Size = new Size(114, 36);
        ButtonSend.TabIndex = 2;
        ButtonSend.Text = "Send";
        ButtonSend.UseVisualStyleBackColor = true;
        ButtonSend.Click += ButtonSend_Click;
        // 
        // OutputLabel
        // 
        OutputLabel.AutoSize = true;
        OutputLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        OutputLabel.Location = new Point(20, 205);
        OutputLabel.Name = "OutputLabel";
        OutputLabel.Size = new Size(124, 20);
        OutputLabel.TabIndex = 3;
        OutputLabel.Text = "Gemini answer";
        // 
        // TextBoxOutput
        // 
        TextBoxOutput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        TextBoxOutput.BackColor = SystemColors.Window;
        TextBoxOutput.Location = new Point(20, 230);
        TextBoxOutput.Multiline = true;
        TextBoxOutput.Name = "TextBoxOutput";
        TextBoxOutput.ReadOnly = true;
        TextBoxOutput.ScrollBars = ScrollBars.Vertical;
        TextBoxOutput.Size = new Size(744, 265);
        TextBoxOutput.TabIndex = 4;
        // 
        // HintLabel
        // 
        HintLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        HintLabel.AutoSize = true;
        HintLabel.ForeColor = SystemColors.GrayText;
        HintLabel.Location = new Point(20, 507);
        HintLabel.Name = "HintLabel";
        HintLabel.Size = new Size(287, 20);
        HintLabel.TabIndex = 5;
        HintLabel.Text = "Uses the GEMINI_API_KEY environment variable";
        // 
        // Form1
        // 
        AcceptButton = ButtonSend;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 541);
        Controls.Add(HintLabel);
        Controls.Add(TextBoxOutput);
        Controls.Add(OutputLabel);
        Controls.Add(ButtonSend);
        Controls.Add(TextBoxInput);
        Controls.Add(InputLabel);
        MinimumSize = new Size(600, 480);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Free Gemini Chat";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label InputLabel;
    private TextBox TextBoxInput;
    private Button ButtonSend;
    private Label OutputLabel;
    private TextBox TextBoxOutput;
    private Label HintLabel;
}
