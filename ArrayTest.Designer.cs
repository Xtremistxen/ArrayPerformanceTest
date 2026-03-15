namespace ArrayPerformanceTest
{
    partial class ArrayTest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArrayTest));
            lblInstrunctions = new Label();
            lblSortTime = new Label();
            lblStatus = new Label();
            lblGenerateTime = new Label();
            txtArraySize = new TextBox();
            btnRunTest = new Button();
            SuspendLayout();
            // 
            // lblInstrunctions
            // 
            lblInstrunctions.AutoSize = true;
            lblInstrunctions.Font = new Font("Copperplate Gothic Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInstrunctions.Location = new Point(106, 9);
            lblInstrunctions.Name = "lblInstrunctions";
            lblInstrunctions.Size = new Size(590, 21);
            lblInstrunctions.TabIndex = 0;
            lblInstrunctions.Text = "Enter a number greater than 0 and less than 100000";
            // 
            // lblSortTime
            // 
            lblSortTime.AutoSize = true;
            lblSortTime.Font = new Font("Yu Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSortTime.Location = new Point(340, 329);
            lblSortTime.Name = "lblSortTime";
            lblSortTime.Size = new Size(101, 25);
            lblSortTime.TabIndex = 1;
            lblSortTime.Text = "Sort Time";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Yu Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(340, 355);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(140, 25);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status: Ready";
            // 
            // lblGenerateTime
            // 
            lblGenerateTime.AutoSize = true;
            lblGenerateTime.Font = new Font("Yu Gothic", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGenerateTime.Location = new Point(340, 303);
            lblGenerateTime.Name = "lblGenerateTime";
            lblGenerateTime.Size = new Size(148, 25);
            lblGenerateTime.TabIndex = 3;
            lblGenerateTime.Text = "Generate Time";
            // 
            // txtArraySize
            // 
            txtArraySize.Location = new Point(340, 217);
            txtArraySize.Name = "txtArraySize";
            txtArraySize.Size = new Size(131, 23);
            txtArraySize.TabIndex = 4;
            // 
            // btnRunTest
            // 
            btnRunTest.Font = new Font("Yu Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRunTest.Location = new Point(340, 259);
            btnRunTest.Name = "btnRunTest";
            btnRunTest.Size = new Size(131, 41);
            btnRunTest.TabIndex = 5;
            btnRunTest.Text = "Run Test";
            btnRunTest.UseVisualStyleBackColor = true;
            btnRunTest.Click += btnRunTest_Click;
            // 
            // ArrayTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Plum;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRunTest);
            Controls.Add(txtArraySize);
            Controls.Add(lblGenerateTime);
            Controls.Add(lblStatus);
            Controls.Add(lblSortTime);
            Controls.Add(lblInstrunctions);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ArrayTest";
            Text = "Array Performance Test";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInstrunctions;
        private Label lblSortTime;
        private Label lblStatus;
        private Label lblGenerateTime;
        private TextBox txtArraySize;
        private Button btnRunTest;
    }
}
