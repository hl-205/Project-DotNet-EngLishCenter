# Hướng dẫn thiết lập dự án

### 🛠️ Môi trường phát triển
* **IDE:** JetBrains Rider
* **.NET SDK:** Phiên bản 8.0.x
* **Database:** DB-Browser-for-SQLite

### 📦 Lưu ý về Nuget Package
Nếu sau khi `pull code` về máy mà hệ thống báo chưa có Nuget, bạn vui lòng thực hiện:
1. Tìm và tải package: `Microsoft.Data.Sqlite`
2. Chọn phiên bản: **8.0.x** (Phiên bản đầu 8 nào cao nhất)

### Test trên Local
Nếu muốn test chạy thử các windowform để kiểm tra xem đạt yêu cầu hay chưa:
1. Mở file Program.cs
2. Tìm dòng code "Application.Run(new Form1());"
3. Thay new Form1() bằng new <ten-windowform-muon-test>()
4. **KHI ĐÃ TEST XONG THÌ PHẢI XÓA VÀ ĐỂ LẠI MẶC ĐỊNH LÀ "new Form1()"** 

### DATABASE đã được tạo sẵn trong code, pull về chạy là sẽ tự khởi tạo 

