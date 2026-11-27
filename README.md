# IT-Fitness

Ứng dụng web bán gói tập và ghi nhận thanh toán tiền mặt cho phòng gym/yoga. Nhân viên có thể chọn hội viên, bán gói Gym hoặc Yoga, lập hóa đơn và tra cứu hóa đơn đã lưu.

## Yêu cầu

- Visual Studio 2022 có hỗ trợ mở solution `.slnx`
- .NET 8 SDK
- SQL Server hoặc SQL Server Express và SQL Server Management Studio (SSMS)

## Cách chạy

1. Mở `ITFitnessDB.sql` trong SSMS và chạy toàn bộ script để tạo cơ sở dữ liệu, dữ liệu mẫu và tài khoản demo.
2. Mở `ITFitness.slnx` bằng Visual Studio.
3. Trong `ITFitness/appsettings.json`, kiểm tra chuỗi kết nối `ConnectionStrings:ITFitnessDb`. Cấu hình mẫu dùng `localhost\SQLEXPRESS`. Nếu máy bạn dùng tên máy chủ khác, sửa lại cho phù hợp.
4. Nhấn Ctrl + F5. Trên địa chỉ localhost mà Visual Studio mở, vào đường dẫn `/BanGoiTap`.
5. Đăng nhập bằng tài khoản demo `nhanvien`. Mật khẩu demo có trong hướng dẫn nộp bài.

## Thử chức năng

1. Chọn hội viên An và gói Yoga 1 tháng. Màn hình hiển thị 400.000 đồng.
2. Bấm **Xác nhận đã thu tiền** để lưu hóa đơn.
3. Bấm **Tra cứu hóa đơn**, tìm hóa đơn vừa lập và chọn **Xem chi tiết**.