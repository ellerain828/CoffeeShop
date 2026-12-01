using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

namespace KAVEZO
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            List<Kavek> kavek = new List<Kavek>();
            foreach (var sor in File.ReadAllLines("kavek.txt"))
            {
                if (sor.Trim() != "")
                {
                    kavek.Add(new Kavek(sor));
                }
            }

            Application.Run(new Form1(kavek));
        }
    }
}
