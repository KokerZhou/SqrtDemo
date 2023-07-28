using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace SqrtDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (thread == null)
            {
                thread = new Thread(ThreadProc);
                thread.Start();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (thread != null)
            {
                thread.Abort();
                thread = null;
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            chart1.Series["Series1"].Points.AddXY(-a, u(-a));
            chart3.Series["Series1"].Points.AddXY(-a, d(-a));
            for (double x = -a; x <= a; x += 0.01)
            {
                chart1.Series["Series1"].Points.AddXY(x, u(x));
                chart3.Series["Series1"].Points.AddXY(x, d(x));
            }
            chart1.Series["Series1"].Points.AddXY(a, u(a));
            chart3.Series["Series1"].Points.AddXY(a, d(a));

            const double r = 5;

            chart1.ChartAreas["ChartArea1"].AxisX.Maximum = r + a;
            chart1.ChartAreas["ChartArea1"].AxisX.Minimum = -r + -a;
            chart1.ChartAreas["ChartArea1"].AxisY.Maximum = r + Math.Ceiling(Math.Max(a * a, u(a)) / 10) * 10;
            chart1.ChartAreas["ChartArea1"].AxisY.Minimum = -r + 0;
            chart3.ChartAreas["ChartArea1"].AxisX.Maximum = r + a;
            chart3.ChartAreas["ChartArea1"].AxisX.Minimum = -r + -a;
            chart3.ChartAreas["ChartArea1"].AxisY.Maximum = r + Math.Ceiling(Math.Max(d(-Math.Sqrt(a)), d(a)) / 10) * 10;
            chart3.ChartAreas["ChartArea1"].AxisY.Minimum = -r + Math.Floor(Math.Min(d(Math.Sqrt(a)), d(-a)) / 10) * 10;
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (thread != null)
            {
                thread.Abort();
                thread = null;
            }
        }

        private void ThreadProc()
        {
            Invoke(new Action(() =>
            {
                chart1.Series["Series2"].Points.Clear();
                chart1.Series["Series3"].Points.Clear();
                chart2.Series["Series1"].Points.Clear();
                chart2.Series["Series2"].Points.Clear();
                chart3.Series["Series2"].Points.Clear();
                chart3.Series["Series3"].Points.Clear();
                chart4.Series["Series1"].Points.Clear();
                chart4.Series["Series2"].Points.Clear();
            }));

            double xu_gd = a, xu_gd_;
            double xu_nr = a, xu_nr_;
            double xd_gd = a, xd_gd_;
            double xd_nr = a, xd_nr_;
            Invoke(new Action(() =>
            {
                chart1.Series["Series2"].Points.AddXY(xu_gd, u(xu_gd));
                chart1.Series["Series3"].Points.AddXY(xu_nr, u(xu_nr));
                chart2.Series["Series1"].Points.AddXY(0, u(xu_gd));
                chart2.Series["Series2"].Points.AddXY(0, u(xu_nr));
                chart3.Series["Series2"].Points.AddXY(xd_gd, d(xd_gd));
                chart3.Series["Series3"].Points.AddXY(xd_nr, d(xd_nr));
                chart4.Series["Series1"].Points.AddXY(0, d(xd_gd));
                chart4.Series["Series2"].Points.AddXY(0, d(xd_nr));
            }));
            for (int i = 1; i <= 50; i++)
            {
                xu_gd_ = xu_gd;
                xu_gd = xu_gd_ - 0.001 * (4 * xu_gd_ * xu_gd_ * xu_gd_ - 4 * a * xu_gd_);
                xu_nr_ = xu_nr;
                xu_nr = xu_nr_ - 1.000 * ((4 * xu_nr_ * xu_nr_ * xu_nr_ - 4 * a * xu_nr_) / (12 * xu_nr_ * xu_nr_ - 4 * a));
                xd_gd_ = xd_gd;
                xd_gd = xd_gd_ - 0.010 * (xd_gd_ * xd_gd_ - a);
                xd_nr_ = xd_nr;
                xd_nr = xd_nr_ - 1.000 * ((xd_nr_ * xd_nr_ - a) / (2 * xd_nr_));

                Invoke(new Action(() =>
                {
                    chart1.Series["Series2"].Points.AddXY(xu_gd, u(xu_gd));
                    chart1.Series["Series3"].Points.AddXY(xu_nr, u(xu_nr));
                    chart2.Series["Series1"].Points.AddXY(i, u(xu_gd));
                    chart2.Series["Series2"].Points.AddXY(i, u(xu_nr));
                    chart3.Series["Series2"].Points.AddXY(xd_gd, d(xd_gd));
                    chart3.Series["Series3"].Points.AddXY(xd_nr, d(xd_nr));
                    chart4.Series["Series1"].Points.AddXY(i, d(xd_gd));
                    chart4.Series["Series2"].Points.AddXY(i, d(xd_nr));
                }));

                Thread.Sleep(300);
            }
        }

        private Thread thread;

        private const double a = 4;

        private double u(double x)
        {
            double result = (x * x - a) * (x * x - a);
            return result;
        }

        private double d(double x)
        {
            double result = x * x * x / 3 - a * x;
            return result;
        }
    }
}
