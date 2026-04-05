using System;
using System.Drawing;
using System.Windows.Forms;

namespace lab_3
{
    public partial class Form1 : Form
    {
        double currentA = 50;
        double currentB = 60;
        int currentX = 150;
        int currentY = 150;

        Button btnDraw;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Лабораторна 3 - Ромб";
            this.Size = new Size(800, 600);

            btnDraw = new Button();
            btnDraw.Text = "Намалювати ромб";
            btnDraw.Location = new Point(10, 10);
            btnDraw.Size = new Size(150, 40);     
            btnDraw.Click += new EventHandler(BtnDraw_Click);


            this.Controls.Add(btnDraw);
        }

        private void BtnDraw_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            Color randomColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));

            Rhombus rhomb = new Rhombus(currentA, currentB, currentX, currentY, randomColor);

            Graphics g = this.CreateGraphics();
            rhomb.Draw(g);

            currentA += 10;
            currentB += 12;
            currentX += 40;
            currentY += 20;

            this.Text = $"Кількість побудованих ромбів: {Rhombus.Count}";
        }
    }
}