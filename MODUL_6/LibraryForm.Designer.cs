namespace LibraryApp
{
    partial class LibraryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRent;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Label lblSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRent = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // dataGridView1
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(12, 60);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(560, 250);
            this.dataGridView1.ReadOnly = true;

            // lblSearch
            this.lblSearch.Text = "Поиск:";
            this.lblSearch.Location = new System.Drawing.Point(12, 20);
            this.lblSearch.AutoSize = true;

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(65, 17);
            this.txtSearch.Size = new System.Drawing.Size(200, 23);

            // btnSearch
            this.btnSearch.Text = "Найти";
            this.btnSearch.Location = new System.Drawing.Point(280, 16);
            this.btnSearch.Size = new System.Drawing.Size(80, 25);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnRent
            this.btnRent.Text = "Арендовать";
            this.btnRent.Location = new System.Drawing.Point(380, 16);
            this.btnRent.Size = new System.Drawing.Size(90, 25);
            this.btnRent.Click += new System.EventHandler(this.btnRent_Click);

            // btnReturn
            this.btnReturn.Text = "Вернуть";
            this.btnReturn.Location = new System.Drawing.Point(480, 16);
            this.btnReturn.Size = new System.Drawing.Size(90, 25);
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);

            // LibraryForm
            this.ClientSize = new System.Drawing.Size(584, 331);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnRent);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.lblSearch);
            this.Text = "Библиотека";
            this.Load += new System.EventHandler(this.LibraryForm_Load);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}