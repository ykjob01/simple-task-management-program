# HỆ THỐNG QUẢN LÝ CÔNG VIỆC

Hệ thống quản lý công việc được xây dựng bằng ASP.NET Core Web API, Vue.js và SQL Server. Dự án được thiết kế cho chương trình thực tập sinh với đầy đủ các tính năng xác thực, phân quyền, quản lý công việc và containerization.

## Giới thiệu

Đây là một ứng dụng web hoàn chỉnh cho phép người dùng quản lý công việc cá nhân một cách hiệu quả. Hệ thống cung cấp giao diện web thân thiện và API RESTful để tương tác với dữ liệu.

### Tính năng chính

**Quản lý tài khoản:**
- Đăng ký tài khoản mới
- Đăng nhập an toàn với JWT
- Mã hóa mật khẩu bằng BCrypt
- Phân quyền người dùng (USER và ADMIN)

**Quản lý công việc:**
- Tạo, xem, sửa, xóa công việc
- Phân loại theo mức độ ưu tiên (Thấp, Trung bình, Cao)
- Đặt hạn chót cho công việc
- Đánh dấu hoàn thành
- Lọc và sắp xếp công việc
- Phân trang khi xem danh sách

**Bảo mật:**
- Người dùng chỉ xem được công việc của mình
- Admin có quyền xem tất cả công việc
- Xác thực bằng JWT token
- Validation dữ liệu đầu vào

## Công nghệ sử dụng

**Backend:**
- ASP.NET Core 8.0 Web API
- SQL Server 2022
- Entity Framework Core 8.0
- JWT Authentication
- BCrypt để mã hóa mật khẩu
- FluentValidation
- AutoMapper
- Serilog (Logging)
- xUnit (Testing)

**Frontend:**
- Vue.js 3
- TypeScript
- Pinia (quản lý state)
- Vue Router
- Axios
- Tailwind CSS
- Vite

**DevOps:**
- Docker & Docker Compose
- Nginx
- Git

## Kiến trúc hệ thống

Dự án sử dụng Clean Architecture với 3 lớp:

1. **TaskApi** (Presentation): Controllers, Middleware, Services, Validators
2. **TaskCore** (Domain): Entities, DTOs, Interfaces
3. **TaskInfrastructure** (Data): DbContext, Repositories, Migrations

Lợi ích: Dễ test, dễ bảo trì, dễ mở rộng

## Cơ sở dữ liệu

**Bảng Users:**
- Id, Username, Email, PasswordHash, Role, CreatedAt

**Bảng Tasks:**
- Id, Title, Description, CreatedAt, Deadline, Completed, Priority, UserId

Mối quan hệ: 1 User có nhiều Tasks (1-n)

## Yêu cầu hệ thống

**Chạy với Docker (khuyến nghị):**
- Docker Desktop 4.0+
- Docker Compose 2.0+

**Chạy local:**
- .NET SDK 8.0+
- Node.js 18+
- SQL Server 2019+ hoặc LocalDB
- Git

## Hướng dẫn cài đặt

### Cách 1: Chạy với Docker (đơn giản nhất)

```bash
# Clone repository
git clone <repository-url>
cd Plan_Intern_CS

# Chạy toàn bộ hệ thống
docker-compose up -d

# Truy cập:
# Frontend: http://localhost:3000
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
```

### Cách 2: Chạy local

**Bước 1: Chuẩn bị database**
```bash
# Dùng Docker cho SQL Server
docker-compose up mssql -d

# Hoặc cài SQL Server local và cập nhật connection string
```

**Bước 2: Chạy Backend**
```bash
cd src/TaskApi
dotnet restore
dotnet ef database update --project ../TaskInfrastructure
dotnet run
```

**Bước 3: Chạy Frontend**
```bash
cd frontend/task-frontend
npm install
npm run dev
```

## Sử dụng API

### Tài khoản mặc định

**Admin:**
- Username: admin
- Password: Admin123

**User thường:**
- Username: user
- Password: User123

### API Documentation

Xem file `API_DOCUMENTATION.md` để biết chi tiết tất cả endpoints

Hoặc truy cập Swagger UI: http://localhost:5000/swagger

### Ví dụ sử dụng

**Đăng ký:**
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"test","email":"test@test.com","password":"Test123"}'
```

**Tạo công việc:**
```bash
curl -X POST http://localhost:5000/api/tasks \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{"title":"Công việc mới","priority":1}'
```

## Testing

```bash
# Chạy tests
cd tests/TaskApi.Tests
dotnet test
```

## Triển khai

### Triển khai lên Azure App Service

1. Tạo resources trên Azure Portal
2. Cấu hình connection string và JWT settings
3. Deploy từ Visual Studio hoặc dùng Azure CLI

### Triển khai lên VPS

1. Cài Docker và Docker Compose trên VPS
2. Clone repository
3. Chạy `docker-compose up -d`
4. Cấu hình Nginx làm reverse proxy (tùy chọn)

Chi tiết xem trong file `README.md` đầy đủ

## Cấu trúc project

```
Plan_Intern_CS/
├── src/                    # Mã nguồn backend
│   ├── TaskApi/           # API Controllers, Services
│   ├── TaskCore/          # Domain models, DTOs
│   └── TaskInfrastructure/# Database, Repositories
├── tests/                 # Unit & Integration tests
├── frontend/              # Mã nguồn frontend Vue.js
├── docker-compose.yml     # Docker configuration
└── README.md             # File này
```

## Bảo mật

- Mật khẩu được mã hóa bằng BCrypt
- Xác thực bằng JWT token (hết hạn sau 24h)
- Phân quyền dựa trên vai trò
- Validation dữ liệu đầu vào
- Ngăn chặn SQL injection
- CORS được cấu hình phù hợp

## Hỗ trợ

Nếu gặp vấn đề:
- Xem file `QUICKSTART.md` để khởi động nhanh
- Xem file `API_DOCUMENTATION.md` để biết chi tiết API
- Tạo issue trên GitHub
- Liên hệ email: your-email@example.com

## License

Dự án sử dụng MIT License

---

Được xây dựng cho chương trình thực tập CS
