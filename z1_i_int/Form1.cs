using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace z1_i_int
{
    public partial class Form1 : Form
    {

        public class Circle : IColoredShape
        {
            public string col;
            public string Draw() { return $"Коло має {col} колір";  }
            public void SetColor(string color) { col = color; }
        }
        private List<Circle> Circles = new List<Circle>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Circle n = new Circle();
            n.SetColor(comboBox1.Text);
            comboBox1.Text = "";
            Circles.Add(n);
            listBox1.Items.Add( n.Draw());
        }

    }
}
