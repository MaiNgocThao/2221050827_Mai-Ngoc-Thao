# HUMG - Quản lý kết quả thi ngoại ngữ

Ứng dụng ASP.NET Core MVC quản lý sinh viên, đợt thi, kết quả và cấu hình mức chuẩn đầu ra.

## Chạy ứng dụng

Yêu cầu .NET 10 SDK và SQL Server. Mặc định ứng dụng dùng Windows Authentication tới `.\SQLEXPRESS` và database `HUMGLanguageExam`. Có thể override chuỗi kết nối bằng biến môi trường `ConnectionStrings__DefaultConnection`.

```powershell
dotnet restore
dotnet run
```

Khi khởi động, ứng dụng áp dụng EF Core migrations và tạo dữ liệu minh họa ban đầu nếu chưa có. Dữ liệu thực tế thêm/sửa/xóa được lưu trong SQL Server.

## Chuẩn đầu ra

Mức điểm tối thiểu mặc định chưa được cấu hình. Người quản trị cần nhập ngưỡng trên thang 100 và ghi lại căn cứ được phê duyệt. Khi chưa cấu hình hoặc chưa có kết quả, sinh viên hiển thị trạng thái **Chờ xác minh**; nếu đã cấu hình thì điểm thi gần nhất được so sánh với ngưỡng đó.
