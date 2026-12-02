namespace Lab02_01;

partial class frm_SP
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
        lvwSP = new ListView();
        colLastName = new ColumnHeader();
        colFirstName = new ColumnHeader();
        colPhone = new ColumnHeader();
        txtLastName = new TextBox();
        txtFirstName = new TextBox();
        txtPhone = new TextBox();
        lblLastName = new Label();
        lblFirstName = new Label();
        lblPhone = new Label();
        btnAdd = new Button();
        btnAlter = new Button();
        btnDelete = new Button();
        SuspendLayout();
        // 
        // lvwSP
        // 
        lvwSP.Columns.AddRange(new ColumnHeader[] { colLastName, colFirstName, colPhone });
        lvwSP.FullRowSelect = true;
        lvwSP.Location = new Point(12, 12);
        lvwSP.MultiSelect = false;
        lvwSP.Name = "lvwSP";
        lvwSP.Size = new Size(525, 310);
        lvwSP.TabIndex = 0;
        lvwSP.UseCompatibleStateImageBehavior = false;
        lvwSP.View = View.Details;
        lvwSP.DoubleClick += lvwSP_DoubleClick;
        // 
        // colLastName
        // 
        colLastName.Text = "LastName";
        colLastName.Width = 120;
        // 
        // colFirstName
        // 
        colFirstName.Text = "FirstName";
        colFirstName.Width = 200;
        // 
        // colPhone
        // 
        colPhone.Text = "Phone";
        colPhone.TextAlign = HorizontalAlignment.Right;
        colPhone.Width = 200;
        // 
        // txtLastName
        // 
        txtLastName.Location = new Point(686, 12);
        txtLastName.Name = "txtLastName";
        txtLastName.Size = new Size(300, 39);
        txtLastName.TabIndex = 1;
        // 
        // txtFirstName
        // 
        txtFirstName.Location = new Point(686, 91);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.Size = new Size(300, 39);
        txtFirstName.TabIndex = 1;
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(686, 166);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(300, 39);
        txtPhone.TabIndex = 1;
        // 
        // lblLastName
        // 
        lblLastName.AutoSize = true;
        lblLastName.Location = new Point(575, 15);
        lblLastName.Name = "lblLastName";
        lblLastName.Size = new Size(45, 32);
        lblLastName.TabIndex = 2;
        lblLastName.Text = "Họ";
        // 
        // lblFirstName
        // 
        lblFirstName.AutoSize = true;
        lblFirstName.Location = new Point(575, 94);
        lblFirstName.Name = "lblFirstName";
        lblFirstName.Size = new Size(52, 32);
        lblFirstName.TabIndex = 2;
        lblFirstName.Text = "Tên";
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(575, 169);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(57, 32);
        lblPhone.TabIndex = 2;
        lblPhone.Text = "SĐT";
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(575, 276);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(102, 46);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "Thêm";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnAlter
        // 
        btnAlter.Location = new Point(732, 276);
        btnAlter.Name = "btnAlter";
        btnAlter.Size = new Size(102, 46);
        btnAlter.TabIndex = 3;
        btnAlter.Text = "Sửa";
        btnAlter.UseVisualStyleBackColor = true;
        btnAlter.Click += btnAlter_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(884, 276);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(102, 46);
        btnDelete.TabIndex = 3;
        btnDelete.Text = "Xoá";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // frm_SP
        // 
        AutoScaleDimensions = new SizeF(13F, 32F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(998, 340);
        Controls.Add(btnDelete);
        Controls.Add(btnAlter);
        Controls.Add(btnAdd);
        Controls.Add(lblPhone);
        Controls.Add(lblFirstName);
        Controls.Add(lblLastName);
        Controls.Add(txtPhone);
        Controls.Add(txtFirstName);
        Controls.Add(txtLastName);
        Controls.Add(lvwSP);
        Name = "frm_SP";
        Text = "Quản lý sản phẩm";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ListView lvwSP;
    private ColumnHeader colLastName;
    private ColumnHeader colFirstName;
    private ColumnHeader colPhone;
    private TextBox txtLastName;
    private TextBox txtFirstName;
    private TextBox txtPhone;
    private Label lblLastName;
    private Label lblFirstName;
    private Label lblPhone;
    private Button btnAdd;
    private Button btnAlter;
    private Button btnDelete;
}
