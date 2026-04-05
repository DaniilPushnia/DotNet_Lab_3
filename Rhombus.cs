using System;
using System.Drawing;

namespace lab_3
{
    class Rhombus
    {
        public static int Count { get; set; } = 0;

        public double A { get; set; } 
        public double B { get; set; } 
        public int X { get; set; }    
        public int Y { get; set; }    
        public Color FigureColor { get; set; } 

        public Rhombus()
        {
            A = 0; B = 0; X = 0; Y = 0;
            FigureColor = Color.Black;
            Count++; 
        }

        public Rhombus(double a, double b, int x, int y, Color color)
        {
            A = a; B = b; X = x; Y = y;
            FigureColor = color;
            Count++; 
        }

        public void Draw(Graphics g)
        {
            if (A <= B / 2) return; 

            double halfB = B / 2;
            double halfH = Math.Sqrt(A * A - halfB * halfB);

            Point[] points = {
                new Point(X, Y - (int)halfH), 
                new Point(X + (int)halfB, Y), 
                new Point(X, Y + (int)halfH), 
                new Point(X - (int)halfB, Y)  
            };

            Pen pen = new Pen(FigureColor, 2);
            g.DrawPolygon(pen, points); 
        }
    }
}