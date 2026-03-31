using System;
using System.Windows.Forms;

namespace DiamondGlassTyper
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TyperForm());
        }
    }
}