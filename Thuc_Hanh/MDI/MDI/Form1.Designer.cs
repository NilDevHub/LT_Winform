namespace MDI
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
            btnOpen = new Button();
            btnNgang = new Button();
            btnDoc = new Button();
            SuspendLayout();
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(12, 12);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(75, 23);
            btnOpen.TabIndex = 1;
            btnOpen.Text = "Open";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnNgang
            // 
            btnNgang.Location = new Point(12, 41);
            btnNgang.Name = "btnNgang";
            btnNgang.Size = new Size(75, 23);
            btnNgang.TabIndex = 1;
            btnNgang.Text = "Ngang";
            btnNgang.UseVisualStyleBackColor = true;
            btnNgang.Click += btnNgang_Click;
            // 
            // btnDoc
            // 
            btnDoc.Location = new Point(12, 70);
            btnDoc.Name = "btnDoc";
            btnDoc.Size = new Size(75, 23);
            btnDoc.TabIndex = 1;
            btnDoc.Text = "Doc";
            btnDoc.UseVisualStyleBackColor = true;
            btnDoc.Click += btnDoc_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDoc);
            Controls.Add(btnNgang);
            Controls.Add(btnOpen);
            IsMdiContainer = true;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnOpen;
        private Button btnNgang;
        private Button btnDoc;
    }
}
