using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MDI
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(string filePath) : this()
        {
            this.Text = Path.GetFileName(filePath);
            pictureBox1.Image = System.Drawing.Image.FromFile(filePath);
        }
    }
}
