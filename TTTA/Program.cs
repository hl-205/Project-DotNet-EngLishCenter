namespace TTTA
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseHelper.InitDatabase();

            bool tiepTucDangNhap = true;
            while (tiepTucDangNhap)
            {
                using var formDangNhap = new FormDangNhap();
                if (formDangNhap.ShowDialog() != DialogResult.OK)
                    break;

                using var formChinh = new Form1(
                    formDangNhap.TenDangNhap,
                    formDangNhap.HoTen,
                    formDangNhap.VaiTro);
                formChinh.ShowDialog();

                // Chỉ quay lại đăng nhập khi người dùng xác nhận đăng xuất.
                tiepTucDangNhap = formChinh.DaDangXuat;
            }
        }
    }
}
