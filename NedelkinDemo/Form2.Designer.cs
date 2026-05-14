namespace NedelkinDemo
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            this.buttonExitTwo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonExitTwo
            // 
            this.buttonExitTwo.Location = new System.Drawing.Point(657, 449);
            this.buttonExitTwo.Name = "buttonExitTwo";
            this.buttonExitTwo.Size = new System.Drawing.Size(104, 43);
            this.buttonExitTwo.TabIndex = 0;
            this.buttonExitTwo.Text = "Выйти";
            this.buttonExitTwo.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(773, 504);
            this.Controls.Add(this.buttonExitTwo);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonExitTwo;
    }
}