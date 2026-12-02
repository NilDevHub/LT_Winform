namespace Lab02_01;

public partial class frm_SP : Form
{
    public frm_SP()
    {
        InitializeComponent();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        ListViewItem item = new ListViewItem(txtLastName.Text);

        item.SubItems.Add(txtFirstName.Text);
        item.SubItems.Add(txtPhone.Text);

        lvwSP.Items.Add(item);
    }

    private void btnAlter_Click(object sender, EventArgs e)
    {
        if (lvwSP.SelectedItems.Count > 0)
        {
            ListViewItem item = lvwSP.SelectedItems[0];
            item.SubItems[0].Text = txtLastName.Text;
            item.SubItems[1].Text = txtFirstName.Text;
            item.SubItems[2].Text = txtPhone.Text;
        }
        else
        {
            MessageBox.Show("Please select an item to alter.");
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (lvwSP.SelectedItems.Count > 0)
        {
            lvwSP.Items.Remove(lvwSP.SelectedItems[0]);
        }
        else
        {
            MessageBox.Show("Please select an item to delete.");
        }
    }

    private void lvwSP_DoubleClick(object sender, EventArgs e)
    {
        if (lvwSP.SelectedItems.Count > 0)
        {
            ListViewItem item = lvwSP.SelectedItems[0];
            txtLastName.Text = item.SubItems[0].Text;
            txtFirstName.Text = item.SubItems[1].Text;
            txtPhone.Text = item.SubItems[2].Text;
        }
    }
}
