namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Button clicked!";
        }

        private void label1_DoubleClick(object sender, EventArgs e)
        {
            label1.Text = "Label double-clicked!";
        }
    }
}
