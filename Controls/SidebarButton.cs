using System.Drawing;
using System.Windows.Forms;

namespace SystemInfoTool.Controls;

public class SidebarButton : Button
{
    public SidebarButton()
    {
        Dock = DockStyle.Top;
        Height = 55;

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;

        BackColor = Color.FromArgb(30, 30, 30);
        ForeColor = Color.White;

        Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        TextAlign = ContentAlignment.MiddleLeft;
        Padding = new Padding(20, 0, 0, 0);

        Cursor = Cursors.Hand;

        MouseEnter += (_, _) =>
        {
            BackColor = Color.FromArgb(50, 50, 50);
        };

        MouseLeave += (_, _) =>
        {
            BackColor = Color.FromArgb(30, 30, 30);
        };
    }
}