# NHẬT KÝ SỬA LỖI (BUG LOG)

| Thời gian | Mã lỗi (Error Code) | Mô tả lỗi | Nguyên nhân | Cách khắc phục (Solution) |
| :--- | :--- | :--- | :--- | :--- |
| 02/02/2026 | **CS0103 & CS0234** | `The name 'DataProvider' does not exist` <br> `The type or namespace name 'DAL' does not exist` | Do file `DataProvider.cs` được tạo tự động từ bên ngoài Visual Studio nên chưa được khai báo trong file cấu hình `.csproj`. Trình biên dịch không nhận diện được file này. | Mở file `doancnet.csproj` và thêm dòng lệnh khai báo thủ công: <br> `<Compile Include="DAL\DataProvider.cs" />` vào trong nhóm `<ItemGroup>`. |
| 02/02/2026 | **CS1503** | `Argument 1: cannot convert from 'char' to 'string'` | Lỗi xảy ra tại hàm `item.Contains('@')`. <br> Trong .NET Framework 4.7.2, phương thức `Contains` của chuỗi (String) yêu cầu tham số đầu vào là một chuỗi (`string`), nhưng code lại truyền vào một ký tự (`char`) do dùng dấu nháy đơn. | Sửa dấu nháy đơn thành dấu nháy kép để biến ký tự thành chuỗi. <br> **Code cũ:** `item.Contains('@')` <br> **Code mới:** `item.Contains("@")` |

---
*Ghi chú: Luôn kiểm tra file `.csproj` khi thêm file code từ bên ngoài IDE.*
