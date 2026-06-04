using System.Drawing;
using System.Windows.Forms;

namespace SystemInfoTool.Controls;

public class InfoCard : Panel
{
    public Label TitleLabel { get; private set; }

    public Label ValueLabel { get; private set; }

    public InfoCard()
    {
        Width = 280;
        Height = 140;

        Margin = new Padding(15);

        BackColor = Color.FromArgb(40, 40, 40);

        BorderStyle = BorderStyle.FixedSingle;

        TitleLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 40,
            ForeColor = Color.Silver,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        ValueLabel = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Controls.Add(ValueLabel);
        Controls.Add(TitleLabel);
    }

    public void SetData(string title, string value)
    {
        TitleLabel.Text = title;
        ValueLabel.Text = value;
    }
}