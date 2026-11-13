namespace TTTA
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseHelper.InitDatabase();

            using (var formDangNhap = new FormDangNhap())
            {
                if (formDangNhap.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new Form1(
                        formDangNhap.TenDangNhap,
                        formDangNhap.HoTen,
                        formDangNhap.VaiTro));
                }
            }
        }
    }
}
