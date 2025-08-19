namespace poiski
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtArrayInput;
        private System.Windows.Forms.Button btnSetArray;
        private System.Windows.Forms.TextBox txtSearchNumber;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.RadioButton rbLinear;
        private System.Windows.Forms.RadioButton rbBinary;
        private System.Windows.Forms.RadioButton rbTernary;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ListBox lstSteps;
        private System.Windows.Forms.Label lblTimeElapsed; // Добавленный Label для отображения времени выполнения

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
            this.txtArrayInput = new System.Windows.Forms.TextBox();
            this.btnSetArray = new System.Windows.Forms.Button();
            this.txtSearchNumber = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.rbLinear = new System.Windows.Forms.RadioButton();
            this.rbBinary = new System.Windows.Forms.RadioButton();
            this.rbTernary = new System.Windows.Forms.RadioButton();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lstSteps = new System.Windows.Forms.ListBox();
            this.lblTimeElapsed = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtArrayInput
            // 
            this.txtArrayInput.Location = new System.Drawing.Point(15, 33);
            this.txtArrayInput.Multiline = true;
            this.txtArrayInput.Name = "txtArrayInput";
            this.txtArrayInput.Size = new System.Drawing.Size(229, 43);
            this.txtArrayInput.TabIndex = 13;
            // 
            // btnSetArray
            // 
            this.btnSetArray.Location = new System.Drawing.Point(276, 33);
            this.btnSetArray.Name = "btnSetArray";
            this.btnSetArray.Size = new System.Drawing.Size(94, 43);
            this.btnSetArray.TabIndex = 14;
            this.btnSetArray.Text = "Задать";
            this.btnSetArray.Click += new System.EventHandler(this.btnSetArray_Click);
            // 
            // txtSearchNumber
            // 
            this.txtSearchNumber.Location = new System.Drawing.Point(385, 147);
            this.txtSearchNumber.Name = "txtSearchNumber";
            this.txtSearchNumber.Size = new System.Drawing.Size(264, 20);
            this.txtSearchNumber.TabIndex = 15;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(276, 132);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(94, 35);
            this.btnSearch.TabIndex = 16;
            this.btnSearch.Text = "Поиск";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // rbLinear
            // 
            this.rbLinear.AutoSize = true;
            this.rbLinear.Checked = true;
            this.rbLinear.Location = new System.Drawing.Point(491, 33);
            this.rbLinear.Name = "rbLinear";
            this.rbLinear.Size = new System.Drawing.Size(77, 17);
            this.rbLinear.TabIndex = 17;
            this.rbLinear.TabStop = true;
            this.rbLinear.Text = "Линейный";
            // 
            // rbBinary
            // 
            this.rbBinary.AutoSize = true;
            this.rbBinary.Location = new System.Drawing.Point(385, 34);
            this.rbBinary.Name = "rbBinary";
            this.rbBinary.Size = new System.Drawing.Size(76, 17);
            this.rbBinary.TabIndex = 18;
            this.rbBinary.Text = "Бинарный";
            // 
            // rbTernary
            // 
            this.rbTernary.AutoSize = true;
            this.rbTernary.Location = new System.Drawing.Point(574, 33);
            this.rbTernary.Name = "rbTernary";
            this.rbTernary.Size = new System.Drawing.Size(75, 17);
            this.rbTernary.TabIndex = 19;
            this.rbTernary.Text = "Троичный";
            // 
            // lblResult
            // 
            this.lblResult.Location = new System.Drawing.Point(0, 0);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(100, 23);
            this.lblResult.TabIndex = 20;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 92);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 21;
            // 
            // lstSteps
            // 
            this.lstSteps.Location = new System.Drawing.Point(15, 216);
            this.lstSteps.Name = "lstSteps";
            this.lstSteps.Size = new System.Drawing.Size(295, 108);
            this.lstSteps.TabIndex = 22;
            // 
            // lblTimeElapsed
            // 
            this.lblTimeElapsed.AutoSize = true;
            this.lblTimeElapsed.Location = new System.Drawing.Point(311, 328);
            this.lblTimeElapsed.Name = "lblTimeElapsed";
            this.lblTimeElapsed.Size = new System.Drawing.Size(111, 13);
            this.lblTimeElapsed.TabIndex = 12;
            this.lblTimeElapsed.Text = "Время выполнения: ";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(661, 413);
            this.Controls.Add(this.lblTimeElapsed);
            this.Controls.Add(this.txtArrayInput);
            this.Controls.Add(this.btnSetArray);
            this.Controls.Add(this.txtSearchNumber);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.rbLinear);
            this.Controls.Add(this.rbBinary);
            this.Controls.Add(this.rbTernary);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lstSteps);
            this.Name = "Form1";
            this.Text = "Поиск в массиве";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
