namespace Library
{
    partial class MemberForm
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
            lblFname = new Label();
            txtFname = new TextBox();
            lblLname = new Label();
            txtLname = new TextBox();
            lblNational = new Label();
            txtNational = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblRegister = new Label();
            dtpRegister = new DateTimePicker();
            btnAdd = new Button();
            btnUpdate = new Button();
            Delete = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblFname
            // 
            lblFname.AutoSize = true;
            lblFname.Location = new Point(12, 9);
            lblFname.Name = "lblFname";
            lblFname.Size = new Size(97, 25);
            lblFname.TabIndex = 0;
            lblFname.Text = "First Name";
            // 
            // txtFname
            // 
            txtFname.Location = new Point(150, 9);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(150, 31);
            txtFname.TabIndex = 1;
            // 
            // lblLname
            // 
            lblLname.AutoSize = true;
            lblLname.Location = new Point(12, 67);
            lblLname.Name = "lblLname";
            lblLname.Size = new Size(95, 25);
            lblLname.TabIndex = 2;
            lblLname.Text = "Last Name";
            // 
            // txtLname
            // 
            txtLname.Location = new Point(150, 67);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(150, 31);
            txtLname.TabIndex = 3;
            // 
            // lblNational
            // 
            lblNational.AutoSize = true;
            lblNational.Location = new Point(12, 130);
            lblNational.Name = "lblNational";
            lblNational.Size = new Size(125, 25);
            lblNational.TabIndex = 4;
            lblNational.Text = "National Code";
            // 
            // txtNational
            // 
            txtNational.Location = new Point(150, 130);
            txtNational.Name = "txtNational";
            txtNational.Size = new Size(150, 31);
            txtNational.TabIndex = 5;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(12, 193);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(132, 25);
            lblPhone.TabIndex = 6;
            lblPhone.Text = "Phone Number";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(150, 193);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 31);
            txtPhone.TabIndex = 7;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 257);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 257);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(150, 31);
            txtEmail.TabIndex = 9;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(12, 319);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(77, 25);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(150, 319);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(150, 31);
            txtAddress.TabIndex = 11;
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.Location = new Point(12, 388);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(117, 25);
            lblRegister.TabIndex = 12;
            lblRegister.Text = "Register Date";
            // 
            // dtpRegister
            // 
            dtpRegister.Location = new Point(150, 388);
            dtpRegister.Name = "dtpRegister";
            dtpRegister.Size = new Size(150, 31);
            dtpRegister.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(321, 396);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(440, 396);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // Delete
            // 
            Delete.Location = new Point(558, 396);
            Delete.Name = "Delete";
            Delete.Size = new Size(112, 34);
            Delete.TabIndex = 16;
            Delete.Text = "btnDelete";
            Delete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(676, 396);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 17;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // MemberForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClear);
            Controls.Add(Delete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dtpRegister);
            Controls.Add(lblRegister);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtNational);
            Controls.Add(lblNational);
            Controls.Add(txtLname);
            Controls.Add(lblLname);
            Controls.Add(txtFname);
            Controls.Add(lblFname);
            Name = "MemberForm";
            Text = "MemberForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFname;
        private TextBox txtFname;
        private Label lblLname;
        private TextBox txtLname;
        private Label lblNational;
        private TextBox txtNational;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblRegister;
        private DateTimePicker dtpRegister;
        private Button btnAdd;
        private Button btnUpdate;
        private Button Delete;
        private Button btnClear;
    }
}