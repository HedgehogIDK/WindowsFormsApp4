using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        Point start;
        int counter = 0;

        public Form1()
        {
            InitializeComponent();
            this.MouseDown += Form1_MouseDown;
            this.MouseUp += Form1_MouseUp;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                start = e.Location;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                int w = Math.Abs(e.X - start.X);
                int h = Math.Abs(e.Y - start.Y);
                if (w < 10 || h < 10)
                {
                    MessageBox.Show("Минимальный размер 10x10");
                    return;
                }

                counter++;
                Label lbl = new Label();
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.Text = counter.ToString();
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Location = new Point(Math.Min(start.X, e.X), Math.Min(start.Y, e.Y));
                lbl.Size = new Size(w, h);
                lbl.MouseClick += Lbl_MouseClick;
                lbl.DoubleClick += Lbl_DoubleClick;
                this.Controls.Add(lbl);
            }
        }

        private void Lbl_MouseClick(object sender, MouseEventArgs e)
        {
            Label lbl = sender as Label;
            if (e.Button == MouseButtons.Right)
            {
                this.Text = $"Площадь={lbl.Width * lbl.Height}, X={lbl.Left}, Y={lbl.Top}";
            }
        }

        private void Lbl_DoubleClick(object sender, EventArgs e)
        {
            (sender as Label).Dispose();
        }
    }
}
