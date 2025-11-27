namespace Doneda.JAK.Winforms.UserManager
{
    partial class ListUserForm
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
            dgViewUsers = new DataGridView();
            label1 = new Label();
            btnNew = new Button();
            button2 = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgViewUsers).BeginInit();
            SuspendLayout();
            // 
            // dgViewUsers
            // 
            dgViewUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgViewUsers.Location = new Point(12, 135);
            dgViewUsers.Name = "dgViewUsers";
            dgViewUsers.Size = new Size(394, 334);
            dgViewUsers.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(116, 9);
            label1.Name = "label1";
            label1.Size = new Size(202, 45);
            label1.TabIndex = 1;
            label1.Text = "List of Users";
            // 
            // btnNew
            // 
            btnNew.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNew.Location = new Point(12, 86);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(115, 46);
            btnNew.TabIndex = 2;
            btnNew.Text = "NEW";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(12, 475);
            button2.Name = "button2";
            button2.Size = new Size(394, 46);
            button2.TabIndex = 3;
            button2.Text = "VIEW";
            button2.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(262, 86);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(144, 46);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ListUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(418, 524);
            Controls.Add(btnRefresh);
            Controls.Add(button2);
            Controls.Add(btnNew);
            Controls.Add(label1);
            Controls.Add(dgViewUsers);
            Name = "ListUserForm";
            Text = "ListUserForm";
            Load += ListUserForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgViewUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgViewUsers;
        private Label label1;
        private Button btnNew;
        private Button button2;
        private Button btnRefresh;
    }
}