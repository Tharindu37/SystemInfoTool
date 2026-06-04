using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SystemInfoTool.Controls;

public class GaugeControl : UserControl
{
    private float _value;

    public string Title { get; set; } = "Gauge";

    public float Value
    {
        get => _value;
        set
        {
            _value = Math.Max(0, Math.Min(100, value));
            Invalidate();
        }
    }

    public GaugeControl()
    {
        DoubleBuffered = true;

        Width = 250;
        Height = 250;

        BackColor = Color.FromArgb(30, 30, 30);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics g = e.Graphics;

        g.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = new(20, 20, 200, 200);

        using Pen backgroundPen = new(Color.FromArgb(60, 60, 60), 15);

        g.DrawArc(backgroundPen, rect, 135, 270);

        Color progressColor =
            Value < 60 ? Color.LimeGreen :
            Value < 85 ? Color.Gold :
            Color.Red;

        using Pen progressPen = new(progressColor, 15);

        float sweep = (270f * Value) / 100f;

        g.DrawArc(progressPen, rect, 135, sweep);

        using Font valueFont =
            new("Segoe UI", 20, FontStyle.Bold);

        using Font titleFont =
            new("Segoe UI", 10, FontStyle.Bold);

        StringFormat center = new()
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        g.DrawString(
            $"{Value:F0}%",
            valueFont,
            Brushes.White,
            new RectangleF(20, 70, 200, 60),
            center);

        g.DrawString(
            Title,
            titleFont,
            Brushes.Silver,
            new RectangleF(20, 140, 200, 40),
            center);
    }
}