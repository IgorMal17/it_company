namespace it_company
{
    partial class FormLogin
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
            flowLayoutPanelLogin = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flowLayoutPanelLogin
            // 
            flowLayoutPanelLogin.BackColor = Color.White;
            flowLayoutPanelLogin.Dock = DockStyle.Fill;
            flowLayoutPanelLogin.Location = new Point(0, 0);
            flowLayoutPanelLogin.Name = "flowLayoutPanelLogin";
            flowLayoutPanelLogin.Size = new Size(484, 661);
            flowLayoutPanelLogin.TabIndex = 0;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(484, 661);
            Controls.Add(flowLayoutPanelLogin);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Вход";
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanelLogin;
    }
}
