using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SystemInfoTool.Controls;

public class ChartControl : UserControl
{
    public List<float> Values { get; } = new();

    public string Title { get; set; } = "Chart";

    public int MaxPoints { get; set; } = 60;

    public ChartControl()
    {
        DoubleBuffered = true;

        Height = 250;
        Width = 700;

        BackColor = Color.FromArgb(30, 30, 30);
    }

    public void AddValue(float value)
    {
        Values.Add(value);

        if (Values.Count > MaxPoints)
            Values.RemoveAt(0);

        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;

        g.SmoothingMode = SmoothingMode.AntiAlias;

        g.Clear(BackColor);

        using Font titleFont =
            new("Segoe UI", 10, FontStyle.Bold);

        g.DrawString(
            Title,
            titleFont,
            Brushes.White,
            10,
            10);

        if (Values.Count < 2)
            return;

        int chartX = 20;
        int chartY = 40;

        int chartWidth = Width - 40;
        int chartHeight = Height - 60;

        using Pen gridPen =
            new(Color.FromArgb(50, 50, 50));

        for (int i = 0; i <= 10; i++)
        {
            int y = chartY + (chartHeight * i / 10);

            g.DrawLine(
                gridPen,
                chartX,
                y,
                chartX + chartWidth,
                y);
        }

        float stepX =
            chartWidth /
            (float)(Values.Count - 1);

        PointF[] points =
            Values.Select((v, i) =>
            {
                float x = chartX + i * stepX;

                float y =
                    chartY +
                    chartHeight -
                    (v / 100f * chartHeight);

                return new PointF(x, y);

            }).ToArray();

        using Pen linePen =
            new(Color.LimeGreen, 2);

        g.DrawLines(linePen, points);
    }
}