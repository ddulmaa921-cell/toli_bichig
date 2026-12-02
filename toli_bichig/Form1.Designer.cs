namespace toli_bichig
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnRemember = new Button();
            btnFavorites = new Button();
            listView1 = new ListView();
            colEn = new ColumnHeader();
            colMn = new ColumnHeader();
            colRu = new ColumnHeader();
            lblEn = new Label();
            txtEn = new TextBox();
            lblRu = new Label();
            txtRu = new TextBox();
            lblMn = new Label();
            txtMn = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnAbout = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(20, 20);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(42, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Хайх:";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(92, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(625, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnRemember
            // 
            btnRemember.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemember.Location = new Point(733, 8);
            btnRemember.Name = "btnRemember";
            btnRemember.Size = new Size(122, 36);
            btnRemember.TabIndex = 2;
            btnRemember.Text = "★ Санах";
            btnRemember.UseVisualStyleBackColor = true;
            btnRemember.Click += btnRemember_Click;
            // 
            // btnFavorites
            // 
            btnFavorites.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFavorites.Location = new Point(866, 8);
            btnFavorites.Name = "btnFavorites";
            btnFavorites.Size = new Size(122, 36);
            btnFavorites.TabIndex = 3;
            btnFavorites.Text = "Санасан үгс";
            btnFavorites.UseVisualStyleBackColor = true;
            btnFavorites.Click += btnFavorites_Click;
            // 
            // listView1
            // 
            listView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listView1.Columns.AddRange(new ColumnHeader[] { colEn, colMn, colRu });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.HideSelection = false;
            listView1.Location = new Point(20, 53);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(960, 351);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // colEn
            // 
            colEn.Text = "Англи";
            colEn.Width = 315;
            // 
            // colMn
            // 
            colMn.Text = "Монгол";
            colMn.Width = 315;
            // 
            // colRu
            // 
            colRu.Text = "Орос";
            colRu.Width = 315;
            // 
            // lblEn
            // 
            lblEn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEn.AutoSize = true;
            lblEn.Location = new Point(20, 439);
            lblEn.Name = "lblEn";
            lblEn.Size = new Size(46, 15);
            lblEn.TabIndex = 5;
            lblEn.Text = "Англи:";
            // 
            // txtEn
            // 
            txtEn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtEn.Location = new Point(92, 435);
            txtEn.Name = "txtEn";
            txtEn.Size = new Size(236, 23);
            txtEn.TabIndex = 6;
            // 
            // lblRu
            // 
            lblRu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRu.AutoSize = true;
            lblRu.Location = new Point(350, 439);
            lblRu.Name = "lblRu";
            lblRu.Size = new Size(41, 15);
            lblRu.TabIndex = 7;
            lblRu.Text = "Орос:";
            // 
            // txtRu
            // 
            txtRu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtRu.Location = new Point(405, 435);
            txtRu.Name = "txtRu";
            txtRu.Size = new Size(236, 23);
            txtRu.TabIndex = 8;
            // 
            // lblMn
            // 
            lblMn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMn.AutoSize = true;
            lblMn.Location = new Point(664, 439);
            lblMn.Name = "lblMn";
            lblMn.Size = new Size(52, 15);
            lblMn.TabIndex = 9;
            lblMn.Text = "Монгол:";
            // 
            // txtMn
            // 
            txtMn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtMn.Location = new Point(737, 435);
            txtMn.Name = "txtMn";
            txtMn.Size = new Size(250, 23);
            txtMn.TabIndex = 10;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAdd.Location = new Point(18, 480);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(122, 33);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Нэмэх";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEdit.Location = new Point(153, 480);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(122, 33);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "Засах";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Location = new Point(285, 480);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(122, 33);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Устгах";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnClear.Location = new Point(418, 480);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(122, 33);
            btnClear.TabIndex = 14;
            btnClear.Text = "Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnAbout
            // 
            btnAbout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAbout.Location = new Point(733, 480);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(122, 33);
            btnAbout.TabIndex = 15;
            btnAbout.Text = "Тухай";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExit.Location = new Point(866, 480);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(122, 33);
            btnExit.TabIndex = 16;
            btnExit.Text = "Гарах";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 528);
            Controls.Add(btnExit);
            Controls.Add(btnAbout);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(txtMn);
            Controls.Add(lblMn);
            Controls.Add(txtRu);
            Controls.Add(lblRu);
            Controls.Add(txtEn);
            Controls.Add(lblEn);
            Controls.Add(listView1);
            Controls.Add(btnFavorites);
            Controls.Add(btnRemember);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            MinimumSize = new Size(900, 440);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Толь бичиг";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnRemember;
        private Button btnFavorites;
        private ListView listView1;
        private ColumnHeader colEn;
        private ColumnHeader colMn;
        private ColumnHeader colRu;
        private Label lblEn;
        private TextBox txtEn;
        private Label lblRu;
        private TextBox txtRu;
        private Label lblMn;
        private TextBox txtMn;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Button btnAbout;
        private Button btnExit;
    }
}
