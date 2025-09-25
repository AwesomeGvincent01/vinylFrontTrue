using System.Drawing;
using System.Windows.Forms;

namespace vinylFront
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            lblMessage = new Label();
            pbLogin = new PictureBox();
            pbExit = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbLogin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbExit).BeginInit();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(136, 69);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(507, 71);
            txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(136, 194);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(507, 71);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(213, 250);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 15);
            lblMessage.TabIndex = 7;
            // 
            // pbLogin
            // 
            pbLogin.Image = (Image)resources.GetObject("pbLogin.Image");
            pbLogin.Location = new Point(180, 292);
            pbLogin.Name = "pbLogin";
            pbLogin.Size = new Size(219, 78);
            pbLogin.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLogin.TabIndex = 6;
            pbLogin.TabStop = false;
            // 
            // pbExit
            // 
            pbExit.Image = (Image)resources.GetObject("pbExit.Image");
            pbExit.Location = new Point(437, 292);
            pbExit.Name = "pbExit";
            pbExit.Size = new Size(181, 78);
            pbExit.SizeMode = PictureBoxSizeMode.StretchImage;
            pbExit.TabIndex = 9;
            pbExit.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(703, 450);
            Controls.Add(pbExit);
            Controls.Add(lblMessage);
            Controls.Add(pbLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbLogin).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbExit).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblMessage;
        private PictureBox pbLogin;
        private PictureBox pbExit;
    }
}
