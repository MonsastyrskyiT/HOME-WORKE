namespace serverWinFroms
{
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
            btnsend = new Button();
            txtSend = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnsend
            // 
            btnsend.Location = new Point(31, 147);
            btnsend.Name = "btnsend";
            btnsend.Size = new Size(259, 38);
            btnsend.TabIndex = 0;
            btnsend.Text = "send";
            btnsend.UseVisualStyleBackColor = true;
            btnsend.Click += btnsend_Click;
            // 
            // txtSend
            // 
            txtSend.Font = new Font("Segoe UI", 20F);
            txtSend.Location = new Point(31, 88);
            txtSend.Name = "txtSend";
            txtSend.Size = new Size(262, 43);
            txtSend.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 31);
            label1.Name = "label1";
            label1.Size = new Size(201, 15);
            label1.TabIndex = 2;
            label1.Text = "print nesenge to send for yur freands";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(460, 267);
            Controls.Add(label1);
            Controls.Add(txtSend);
            Controls.Add(btnsend);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnsend;
        private TextBox txtSend;
        private Label label1;
    }
}
