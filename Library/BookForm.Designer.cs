namespace Library
{
    partial class BookForm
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
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblAuthour = new Label();
            txtAuthour = new TextBox();
            lblPublished = new Label();
            txtPublished = new TextBox();
            lblGenre = new Label();
            txtGenre = new TextBox();
            lblCount = new Label();
            nudCount = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dvgBookForm = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dvgBookForm).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(44, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(167, 21);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(150, 31);
            txtTitle.TabIndex = 1;
            // 
            // lblAuthour
            // 
            lblAuthour.AutoSize = true;
            lblAuthour.Location = new Point(25, 80);
            lblAuthour.Name = "lblAuthour";
            lblAuthour.Size = new Size(77, 25);
            lblAuthour.TabIndex = 2;
            lblAuthour.Text = "Authour";
            // 
            // txtAuthour
            // 
            txtAuthour.Location = new Point(167, 80);
            txtAuthour.Name = "txtAuthour";
            txtAuthour.Size = new Size(150, 31);
            txtAuthour.TabIndex = 3;
            // 
            // lblPublished
            // 
            lblPublished.AutoSize = true;
            lblPublished.Location = new Point(25, 149);
            lblPublished.Name = "lblPublished";
            lblPublished.Size = new Size(126, 25);
            lblPublished.TabIndex = 4;
            lblPublished.Text = "Published Year";
            // 
            // txtPublished
            // 
            txtPublished.Location = new Point(167, 149);
            txtPublished.Name = "txtPublished";
            txtPublished.Size = new Size(150, 31);
            txtPublished.TabIndex = 5;
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(25, 210);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(58, 25);
            lblGenre.TabIndex = 6;
            lblGenre.Text = "Genre";
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(167, 210);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(150, 31);
            txtGenre.TabIndex = 7;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(25, 275);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(60, 25);
            lblCount.TabIndex = 8;
            lblCount.Text = "Count";
            // 
            // nudCount
            // 
            nudCount.Location = new Point(167, 275);
            nudCount.Name = "nudCount";
            nudCount.Size = new Size(150, 31);
            nudCount.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(291, 384);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(421, 384);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(549, 384);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(676, 384);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dvgBookForm
            // 
            dvgBookForm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgBookForm.Location = new Point(323, 21);
            dvgBookForm.Name = "dvgBookForm";
            dvgBookForm.RowHeadersWidth = 62;
            dvgBookForm.Size = new Size(465, 334);
            dvgBookForm.TabIndex = 14;
            dvgBookForm.CellClick += dvgBookForm_CellClick;
            // 
            // BookForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dvgBookForm);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(nudCount);
            Controls.Add(lblCount);
            Controls.Add(txtGenre);
            Controls.Add(lblGenre);
            Controls.Add(txtPublished);
            Controls.Add(lblPublished);
            Controls.Add(txtAuthour);
            Controls.Add(lblAuthour);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Name = "BookForm";
            Text = "BookForm";
            Load += BookForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)dvgBookForm).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblAuthour;
        private TextBox txtAuthour;
        private Label lblPublished;
        private TextBox txtPublished;
        private Label lblGenre;
        private TextBox txtGenre;
        private Label lblCount;
        private NumericUpDown nudCount;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dvgBookForm;
    }
}