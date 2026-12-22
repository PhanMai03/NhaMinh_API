# NhaMinh API

Backend REST API cho hệ thống quản lý và bán đồ uống Nha Minh. API cung cấp các chức năng xác thực người dùng, menu, giỏ hàng, đặt hàng, quản lý bàn, vận hành tại quầy, khuyến mãi, thống kê và đánh giá món.

## Tính năng chính

- Đăng ký, đăng nhập và xác thực bằng JWT.
- Quản lý danh mục, món uống, size, topping và trạng thái món.
- Quản lý giỏ hàng và tạo đơn Dine-in, Takeaway hoặc giao hàng.
- Quản lý đơn hàng, trạng thái thanh toán, chuyển/gộp/tách bàn và ghi chú từng món.
- Dữ liệu in hóa đơn và tem dán ly cho vận hành tại quầy.
- Banner public và quản lý banner dành cho Admin.
- Voucher theo phần trăm hoặc số tiền cố định, có điều kiện đơn tối thiểu, hạn dùng, giới hạn lượt dùng và kiểm tra khi checkout.
- Dashboard doanh thu, chi phí, số đơn và lợi nhuận cho Admin.
- Đánh giá 1–5 sao và bình luận cho món trong đơn đã hoàn thành.
- Real-time có xác thực bằng SignalR tại `/hubs/realtime`: chat 1–1, thông báo đơn mới cho nhân viên và cập nhật trạng thái đơn cho khách hàng.

## Công nghệ sử dụng

- **Runtime/framework:** .NET SDK `10.0.403`, ASP.NET Core Web API, target framework `net10.0`.
- **ORM/database:** Entity Framework Core `10.0.x`, SQL Server.
- **Authentication:** JWT Bearer và `BCrypt.Net-Next 4.2.0`.
- **Real-time:** ASP.NET Core SignalR, JWT được truyền qua `access_token` khi WebSocket kết nối.
- **API documentation:** Swashbuckle.AspNetCore `11.0.1`.
- **Project format:** SDK-style `.csproj`, solution file `NhaMinh_API.slnx`.

## Cấu trúc dự án

```text
.
├── Controllers/       # HTTP API controllers
├── DTOs/              # Request/response models
├── Models/            # Entity models
├── Data/              # AppDbContext và mapping EF Core
├── Services/          # Business logic
├── Interfaces/        # Service contracts
├── Middleware/        # Exception handling middleware
├── Constants/         # Role và hằng số dùng chung
├── Database/          # SQL tạo/cập nhật dữ liệu và seed mẫu
├── Properties/        # launchSettings.json
├── *.http             # Request mẫu để chạy trong VS Code
├── Program.cs         # Entry point và cấu hình ứng dụng
└── NhaMinh_API.csproj # Dependencies và target framework
```

## Bắt đầu

### Yêu cầu

- .NET SDK `10.0.403` hoặc SDK tương thích theo `global.json`.
- SQL Server truy cập được từ máy chạy API.
- Database `NhaMinhDB` và schema nền của hệ thống. Repo này không chứa EF Core migrations; các file trong `Database/` là script tạo/cập nhật một số bảng và dữ liệu mẫu.
- `sqlcmd` hoặc SQL Server Management Studio nếu cần chạy script bằng dòng lệnh.

### Cấu hình

Cấu hình hiện tại nằm trong `appsettings.json` và có thể được ghi đè bằng `appsettings.Development.json` hoặc cơ chế configuration của ASP.NET Core.

Các key cần quan tâm:

```text
ConnectionStrings:DefaultConnection
Jwt:Key
Jwt:Issuer
Jwt:Audience
AllowedHosts
```

Không commit secret thật vào repository. `Jwt:Key` phải đủ mạnh và được thay bằng secret riêng ở môi trường triển khai.

### Cài dependency, build và chạy

Từ thư mục gốc repository:

```powershell
dotnet restore
dotnet build .\NhaMinh_API.csproj
dotnet run --launch-profile http
```

Profile `http` chạy tại:

```text
http://localhost:5077
```

Để chạy profile HTTPS:

```powershell
dotnet run --launch-profile https
```

Profile này dùng:

```text
https://localhost:7045
http://localhost:5077
```

Khi chạy ở Development, Swagger UI có tại [`/swagger`](https://localhost:7045/swagger) nếu dùng profile HTTPS, hoặc [`/swagger`](http://localhost:5077/swagger) nếu dùng profile HTTP.

### Database setup

Các script có thể chạy lại theo nhu cầu trên database `NhaMinhDB`:

```powershell
sqlcmd -S DESKTOP-NVQERFI -d NhaMinhDB -E -C -b -i .\Database\create_expenses.sql
sqlcmd -S DESKTOP-NVQERFI -d NhaMinhDB -E -C -b -i .\Database\create_banners_vouchers.sql
sqlcmd -S DESKTOP-NVQERFI -d NhaMinhDB -E -C -b -i .\Database\create_counter_operations.sql
sqlcmd -S DESKTOP-NVQERFI -d NhaMinhDB -E -C -b -i .\Database\create_reviews.sql
sqlcmd -S DESKTOP-NVQERFI -d NhaMinhDB -E -C -b -i .\Database\seed.sql
sqlcmd -S DESKTOP-NVQERFI -d NhaMinhDB -E -C -b -i .\Database\seed_promotions.sql
sqlcmd -S DESKTOP-NVQERFI -d NhaMinhDB -E -C -b -i .\Database\create_chat.sql
```

Nếu SQL Server hoặc phương thức xác thực khác với cấu hình hiện tại, thay `-S`, `-E` và giá trị connection string tương ứng. Các script promotion, counter operation và review cần được chạy sau khi schema nền liên quan đã tồn tại.

## Ví dụ sử dụng

### Đăng nhập

```http
POST http://localhost:5077/api/auth/login
Content-Type: application/json

{
  "email": "customer@example.com",
  "password": "your-password"
}
```

Dùng JWT trả về trong header cho các endpoint yêu cầu xác thực:

```http
Authorization: Bearer <jwt>
```

### Tạo đơn có voucher

```http
POST http://localhost:5077/api/orders
Authorization: Bearer <customer-jwt>
Content-Type: application/json

{
  "orderType": "TakeAway",
  "paymentMethod": "Cash",
  "fromCart": true,
  "voucherCode": "WELCOME10"
}
```

### Gửi đánh giá cho món trong đơn đã hoàn thành

```http
POST http://localhost:5077/api/reviews
Authorization: Bearer <customer-jwt>
Content-Type: application/json

{
  "orderId": 1,
  "orderItemId": 1,
  "rating": 5,
  "comment": "Cà phê thơm, phục vụ nhanh."
}
```

Chỉ item thuộc đơn của người dùng và có trạng thái `Completed` mới được đánh giá. Có thể xem đánh giá public của món bằng `GET /api/reviews/drinks/{drinkId}`.

### Request mẫu có sẵn

- [NhaMinh_API.http](./NhaMinh_API.http) — request cơ bản.
- [AdminPortal.http](./AdminPortal.http) — quản trị đơn hàng, bàn, chi phí và dashboard.
- [Promotions.http](./Promotions.http) — banner và voucher.
- [CounterOperations.http](./CounterOperations.http) — chuyển/gộp/tách bàn, ghi chú món và dữ liệu in.
- [Reviews.http](./Reviews.http) — tạo và đọc đánh giá.

## Tài liệu và hỗ trợ

- Swagger UI: `/swagger` khi ứng dụng chạy ở Development.
- [README_ADMIN_PORTAL.md](./README_ADMIN_PORTAL.md) — ghi chú API cho Admin Portal.
- [Database/](./Database/) — script database và dữ liệu mẫu.
- Repository: [github.com/PhanMai03/NhaMinh_API](https://github.com/PhanMai03/NhaMinh_API).

## Maintainer & đóng góp

Maintainer hiện được xác định từ repository GitHub là [PhanMai03](https://github.com/PhanMai03). Chưa có `CONTRIBUTING.md` trong repo; khi đóng góp, nên tạo branch riêng, mô tả thay đổi, chạy `dotnet build` và kiểm tra các request liên quan trong file `.http` trước khi mở pull request.

## Thông tin cần bổ sung

- URL môi trường demo/staging hoặc production, nếu có.
- Chính sách license của dự án; repo hiện chưa có file `LICENSE`.
- Email/kênh liên hệ maintainer.
- Hướng dẫn schema nền ban đầu nếu database không được tạo từ hệ thống khác.
