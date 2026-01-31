using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lr17._1._3
{
    public partial class Form1 : Form
    {
        private Point location = new Point(50, 50);
        private int R = 50;
        private bool DragStarted = false;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;          
            this.BackColor = Color.White;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics gr = e.Graphics;
            gr.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // красный круг с толщиной линии 5
            gr.DrawEllipse(new Pen(Color.Red, 5),
                location.X - R, location.Y - R, 2 * R, 2 * R);
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            int dx = e.X - location.X;
            int dy = e.Y - location.Y;

            if (dx * dx + dy * dy <= R * R)
            {
                DragStarted = true;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!DragStarted) return;

            location.X = e.X;
            location.Y = e.Y;

            Invalidate();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            DragStarted = false;
        }
    }
}
