using System;
using System.Windows.Forms;

namespace UnifiedWinForms
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (args != null && args.Length == 1 &&
                string.Equals(args[0], "--self-test", StringComparison.OrdinalIgnoreCase))
            {
                int failures = 0;
                failures += LocalMinimumGoldenSection.SelfTests.Run();
                failures += DefiniteIntegralCalculator.SelfTests.Run();
                failures += FunctionAnalyzerMono.SelfTests.Run();
                failures += LeastSquaresWinForms.SelfTests.Run();
                failures += LinearSystemsWinFormsMono.SelfTests.Run();
                failures += CoordinateDescentWinFormsMono.SelfTests.Run();
                return failures == 0 ? 0 : 1;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
            return 0;
        }
    }
}
