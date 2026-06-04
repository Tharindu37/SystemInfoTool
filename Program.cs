using System;
using System.Windows.Forms;
using SystemInfoTool.Forms;

namespace SystemInfoTool;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}