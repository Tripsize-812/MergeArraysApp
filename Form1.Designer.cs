namespace MergeArraysApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxArray1;
        private System.Windows.Forms.ListBox listBoxArray2;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.Button buttonMergeArrays;
        private System.Windows.Forms.Label labelArray1;
        private System.Windows.Forms.Label labelArray2;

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
            this.listBoxArray1 = new System.Windows.Forms.ListBox();
            this.listBoxArray2 = new System.Windows.Forms.ListBox();
            this.labelResult = new System.Windows.Forms.Label();
            this.buttonMergeArrays = new System.Windows.Forms.Button();
            this.labelArray1 = new System.Windows.Forms.Label();
            this.labelArray2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBoxArray1
            // 
            this.listBoxArray1.FormattingEnabled = true;
            this.listBoxArray1.ItemHeight = 16;
            this.listBoxArray1.Items.AddRange(new object[] {
            "1 3 5 7 9",
            "2 4 6 8 10",
            "1 2 3 4 5",
            "1 1 2 3 3 4 5"});
            this.listBoxArray1.Location = new System.Drawing.Point(30, 50);
            this.listBoxArray1.Name = "listBoxArray1";
            this.listBoxArray1.Size = new System.Drawing.Size(250, 116);
            this.listBoxArray1.TabIndex = 0;
            // 
            // listBoxArray2
            // 
            this.listBoxArray2.FormattingEnabled = true;
            this.listBoxArray2.ItemHeight = 16;
            this.listBoxArray2.Items.AddRange(new object[] {
            "2 4 6 8 10",
            "1 3 5 7 9",
            "3 5 7 9 11",
            "2 3 4 5 6 6 7"});
            this.listBoxArray2.Location = new System.Drawing.Point(320, 50);
            this.listBoxArray2.Name = "listBoxArray2";
            this.listBoxArray2.Size = new System.Drawing.Size(250, 116);
            this.listBoxArray2.TabIndex = 1;
            // 
            // labelResult
            // 
            this.labelResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelResult.Location = new System.Drawing.Point(30, 230);
            this.labelResult.Name = "labelResult";
            this.labelResult.Size = new System.Drawing.Size(540, 80);
            this.labelResult.TabIndex = 2;
            this.labelResult.Text = "Результат будет здесь";
            this.labelResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonMergeArrays
            // 
            this.buttonMergeArrays.Location = new System.Drawing.Point(30, 180);
            this.buttonMergeArrays.Name = "buttonMergeArrays";
            this.buttonMergeArrays.Size = new System.Drawing.Size(540, 35);
            this.buttonMergeArrays.TabIndex = 3;
            this.buttonMergeArrays.Text = "Объединить массивы (без дубликатов)";
            this.buttonMergeArrays.UseVisualStyleBackColor = true;
            this.buttonMergeArrays.Click += new System.EventHandler(this.ButtonMergeArrays_Click);
            // 
            // labelArray1
            // 
            this.labelArray1.AutoSize = true;
            this.labelArray1.Location = new System.Drawing.Point(30, 20);
            this.labelArray1.Name = "labelArray1";
            this.labelArray1.Size = new System.Drawing.Size(186, 16);
            this.labelArray1.TabIndex = 4;
            this.labelArray1.Text = "Первый массив (выберите):";
            // 
            // labelArray2
            // 
            this.labelArray2.AutoSize = true;
            this.labelArray2.Location = new System.Drawing.Point(320, 20);
            this.labelArray2.Name = "labelArray2";
            this.labelArray2.Size = new System.Drawing.Size(183, 16);
            this.labelArray2.TabIndex = 5;
            this.labelArray2.Text = "Второй массив (выберите):";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(600, 330);
            this.Controls.Add(this.labelArray2);
            this.Controls.Add(this.labelArray1);
            this.Controls.Add(this.buttonMergeArrays);
            this.Controls.Add(this.labelResult);
            this.Controls.Add(this.listBoxArray2);
            this.Controls.Add(this.listBoxArray1);
            this.Name = "Form1";
            this.Text = "Пр №7 Перов Владислав";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}