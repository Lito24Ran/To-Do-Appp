namespace To_Do_Appp
{
    partial class FormEdite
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

      
        public string FirstName
        {
            get { return richTextBoxUpdate.Text; }
            set { richTextBoxUpdate.Text = value; }
        }
        public int ClientId { get; set; } // Pour passer l'ID à modifier

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UpdateBtn = new Button();
            richTextBoxUpdate = new RichTextBox();
            TextModifier = new Label();
            SuspendLayout();
            // 
            // UpdateBtn
            // 
            UpdateBtn.Location = new Point(39, 175);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.Size = new Size(357, 56);
            UpdateBtn.TabIndex = 0;
            UpdateBtn.Text = "Modifier";
            UpdateBtn.UseVisualStyleBackColor = true;
            UpdateBtn.Click += this.UpdateBtn_Click_3;
            // 
            // richTextBoxUpdate
            // 
            richTextBoxUpdate.Location = new Point(39, 61);
            richTextBoxUpdate.Name = "richTextBoxUpdate";
            richTextBoxUpdate.Size = new Size(357, 82);
            richTextBoxUpdate.TabIndex = 1;
            richTextBoxUpdate.Text = "";
            // 
            // TextModifier
            // 
            TextModifier.AutoSize = true;
            TextModifier.Location = new Point(172, 21);
            TextModifier.Name = "TextModifier";
            TextModifier.Size = new Size(94, 20);
            TextModifier.TabIndex = 2;
            TextModifier.Text = "Modification";
            // 
            // FormEdite
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 287);
            Controls.Add(TextModifier);
            Controls.Add(richTextBoxUpdate);
            Controls.Add(UpdateBtn);
            Name = "FormEdite";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button UpdateBtn;
        private RichTextBox richTextBoxUpdate;
        private Label TextModifier;
    }
}