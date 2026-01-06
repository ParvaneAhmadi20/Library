namespace Library
{
    partial class BorrowForm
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
            lblMember = new Label();
            txtMember = new TextBox();
            lblBook = new Label();
            txtBook = new TextBox();
            lblBorrow = new Label();
            dtpBorrow = new DateTimePicker();
            lblReturn = new Label();
            dtpReturn = new DateTimePicker();
            lblDays = new Label();
            nupDays = new NumericUpDown();
            btnBorrow = new Button();
            btnReturn = new Button();
            ((System.ComponentModel.ISupportInitialize)nupDays).BeginInit();
            SuspendLayout();
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Location = new Point(22, 25);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(79, 25);
            lblMember.TabIndex = 0;
            lblMember.Text = "Member";
            // 
            // txtMember
            // 
            txtMember.Location = new Point(168, 25);
            txtMember.Name = "txtMember";
            txtMember.Size = new Size(150, 31);
            txtMember.TabIndex = 1;
            // 
            // lblBook
            // 
            lblBook.AutoSize = true;
            lblBook.Location = new Point(22, 82);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(53, 25);
            lblBook.TabIndex = 2;
            lblBook.Text = "Book";
            // 
            // txtBook
            // 
            txtBook.Location = new Point(168, 82);
            txtBook.Name = "txtBook";
            txtBook.Size = new Size(150, 31);
            txtBook.TabIndex = 3;
            // 
            // lblBorrow
            // 
            lblBorrow.AutoSize = true;
            lblBorrow.Location = new Point(22, 140);
            lblBorrow.Name = "lblBorrow";
            lblBorrow.Size = new Size(111, 25);
            lblBorrow.TabIndex = 4;
            lblBorrow.Text = "Borrow Date";
            // 
            // dtpBorrow
            // 
            dtpBorrow.Location = new Point(168, 140);
            dtpBorrow.Name = "dtpBorrow";
            dtpBorrow.Size = new Size(150, 31);
            dtpBorrow.TabIndex = 5;
            // 
            // lblReturn
            // 
            lblReturn.AutoSize = true;
            lblReturn.Location = new Point(22, 207);
            lblReturn.Name = "lblReturn";
            lblReturn.Size = new Size(105, 25);
            lblReturn.TabIndex = 6;
            lblReturn.Text = "Return Date";
            // 
            // dtpReturn
            // 
            dtpReturn.Location = new Point(168, 207);
            dtpReturn.Name = "dtpReturn";
            dtpReturn.Size = new Size(150, 31);
            dtpReturn.TabIndex = 7;
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Location = new Point(22, 271);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(113, 25);
            lblDays.TabIndex = 8;
            lblDays.Text = "Days Borrow";
            // 
            // nupDays
            // 
            nupDays.Location = new Point(168, 271);
            nupDays.Name = "nupDays";
            nupDays.Size = new Size(150, 31);
            nupDays.TabIndex = 9;
            // 
            // btnBorrow
            // 
            btnBorrow.Location = new Point(427, 362);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(112, 34);
            btnBorrow.TabIndex = 10;
            btnBorrow.Text = "Borrow";
            btnBorrow.UseVisualStyleBackColor = true;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(615, 362);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(112, 34);
            btnReturn.TabIndex = 11;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = true;
            // 
            // BorrowForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReturn);
            Controls.Add(btnBorrow);
            Controls.Add(nupDays);
            Controls.Add(lblDays);
            Controls.Add(dtpReturn);
            Controls.Add(lblReturn);
            Controls.Add(dtpBorrow);
            Controls.Add(lblBorrow);
            Controls.Add(txtBook);
            Controls.Add(lblBook);
            Controls.Add(txtMember);
            Controls.Add(lblMember);
            Name = "BorrowForm";
            Text = "BorrowForm";
            ((System.ComponentModel.ISupportInitialize)nupDays).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMember;
        private TextBox txtMember;
        private Label lblBook;
        private TextBox txtBook;
        private Label lblBorrow;
        private DateTimePicker dtpBorrow;
        private Label lblReturn;
        private DateTimePicker dtpReturn;
        private Label lblDays;
        private NumericUpDown nupDays;
        private Button btnBorrow;
        private Button btnReturn;
    }
}