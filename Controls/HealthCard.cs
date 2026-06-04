using System.Drawing;
using System.Windows.Forms;

namespace SystemInfoTool.Controls;

public class HealthCard : Panel
{
    private Label lblTitle;
    private Label lblValue;
    private Label lblHealth;
    private ProgressBar progress;

    public HealthCard()
    {
        Width = 300;
        Height = 170;

        BackColor = Color.FromArgb(40,40,40);

        lblTitle = new Label
        {
            Top = 15,
            Left = 15,
            Width = 250,
            ForeColor = Color.White,
            Font = new Font("Segoe UI",11,FontStyle.Bold)
        };

        lblValue = new Label
        {
            Top = 55,
            Left = 15,
            Width = 260,
            ForeColor = Color.Gainsboro,
            Font = new Font("Segoe UI",9)
        };

        lblHealth = new Label
        {
            Top = 85,
            Left = 15,
            Width = 260,
            ForeColor = Color.White,
            Font = new Font("Segoe UI",10,FontStyle.Bold)
        };

        progress = new ProgressBar
        {
            Top = 120,
            Left = 15,
            Width = 260,
            Height = 20,
            Maximum = 100
        };

        Controls.Add(lblTitle);
        Controls.Add(lblValue);
        Controls.Add(lblHealth);
        Controls.Add(progress);
    }

    public void SetData(
        string title,
        string value,
        float health)
    {
        lblTitle.Text = title;
        lblValue.Text = value;
        lblHealth.Text = $"Health : {health:F0}%";

        progress.Value =
            Math.Min(100, Math.Max(0, (int)health));
    }
}