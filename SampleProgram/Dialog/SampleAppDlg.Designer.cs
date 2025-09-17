namespace SampleProgram
{
    partial class SampleAppDlg
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources begin used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Step2Button = new System.Windows.Forms.Button();
            this.Step1Label = new System.Windows.Forms.Label();
            this.PrinterInfoComboBox = new System.Windows.Forms.ComboBox();
            this.Step3Button = new System.Windows.Forms.Button();
            this.Step4Button = new System.Windows.Forms.Button();
            this.Step5Button = new System.Windows.Forms.Button();
            this.ExitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Step2Button
            // 
            this.Step2Button.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Step2Button.Location = new System.Drawing.Point(22, 71);
            this.Step2Button.Name = "Step2Button";
            this.Step2Button.Size = new System.Drawing.Size(400, 28);
            this.Step2Button.TabIndex = 0;
            this.Step2Button.Text = "Step.2 Add the media layout";
            this.Step2Button.UseVisualStyleBackColor = true;
            this.Step2Button.Click += new System.EventHandler(this.Step2Button_Click);
            // 
            // Step1Label
            // 
            this.Step1Label.AutoSize = true;
            this.Step1Label.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Step1Label.Location = new System.Drawing.Point(19, 9);
            this.Step1Label.Name = "Step1Label";
            this.Step1Label.Size = new System.Drawing.Size(201, 16);
            this.Step1Label.TabIndex = 1;
            this.Step1Label.Text = "Step.1 Select the printer";
            // 
            // PrinterInfoComboBox
            // 
            this.PrinterInfoComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PrinterInfoComboBox.Font = new System.Drawing.Font("MS UI Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.PrinterInfoComboBox.FormattingEnabled = true;
            this.PrinterInfoComboBox.Location = new System.Drawing.Point(257, 28);
            this.PrinterInfoComboBox.Name = "PrinterInfoComboBox";
            this.PrinterInfoComboBox.Size = new System.Drawing.Size(165, 21);
            this.PrinterInfoComboBox.TabIndex = 2;
            this.PrinterInfoComboBox.SelectedIndexChanged += new System.EventHandler(this.PrinterInfoComboBox_SelectedIndexChanged);
            // 
            // Step3Button
            // 
            this.Step3Button.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Step3Button.Location = new System.Drawing.Point(22, 117);
            this.Step3Button.Name = "Step3Button";
            this.Step3Button.Size = new System.Drawing.Size(400, 28);
            this.Step3Button.TabIndex = 3;
            this.Step3Button.Text = "Step.3 Set the roll paper";
            this.Step3Button.UseVisualStyleBackColor = true;
            this.Step3Button.Click += new System.EventHandler(this.Step3Button_Click);
            // 
            // Step4Button
            // 
            this.Step4Button.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Step4Button.Location = new System.Drawing.Point(22, 163);
            this.Step4Button.Name = "Step4Button";
            this.Step4Button.Size = new System.Drawing.Size(400, 28);
            this.Step4Button.TabIndex = 4;
            this.Step4Button.Text = "Step.4 Change the print settings";
            this.Step4Button.UseVisualStyleBackColor = true;
            this.Step4Button.Click += new System.EventHandler(this.Step4Button_Click);
            // 
            // Step5Button
            // 
            this.Step5Button.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Step5Button.Location = new System.Drawing.Point(22, 210);
            this.Step5Button.Name = "Step5Button";
            this.Step5Button.Size = new System.Drawing.Size(400, 28);
            this.Step5Button.TabIndex = 5;
            this.Step5Button.Text = "Step.5 Printing...";
            this.Step5Button.UseVisualStyleBackColor = true;
            this.Step5Button.Click += new System.EventHandler(this.Step5Button_Click);
            // 
            // ExitButton
            // 
            this.ExitButton.Font = new System.Drawing.Font("MS UI Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ExitButton.Location = new System.Drawing.Point(309, 255);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(112, 31);
            this.ExitButton.TabIndex = 6;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = true;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // SampleAppDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(447, 308);
            this.Controls.Add(this.ExitButton);
            this.Controls.Add(this.Step5Button);
            this.Controls.Add(this.Step4Button);
            this.Controls.Add(this.Step3Button);
            this.Controls.Add(this.PrinterInfoComboBox);
            this.Controls.Add(this.Step1Label);
            this.Controls.Add(this.Step2Button);
            this.Name = "SampleAppDlg";
            this.Text = "Label printer sample program";
            this.Load += new System.EventHandler(this.SampleAppDlg_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Step2Button;
        private System.Windows.Forms.Label Step1Label;
        private System.Windows.Forms.ComboBox PrinterInfoComboBox;
        private System.Windows.Forms.Button Step3Button;
        private System.Windows.Forms.Button Step4Button;
        private System.Windows.Forms.Button Step5Button;
        private System.Windows.Forms.Button ExitButton;
    }
}

