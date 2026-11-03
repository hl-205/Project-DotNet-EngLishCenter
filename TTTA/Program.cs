namespace TTTA
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseHelper.InitDatabase();
            Application.Run(new TheoDoiCongNo());
        }
    }
}