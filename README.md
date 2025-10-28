# HỆ THỐNG QUẢN LÝ CÔNG VIỆC

Hệ thống quản lý công việc được xây dựng bằng ASP.NET Core Web API, Vue.js và SQL Server. Dự án được thiết kế cho chương trình thực tập sinh với đầy đủ các tính năng xác thực, phân quyền, quản lý công việc và containerization.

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

## Hướng dẫn cài đặt (SETUP)

# HƯỚNG DẪN SETUP DỰ ÁN Ở MÁY MỚI

## 📋 Yêu cầu trước khi bắt đầu

- **Git** đã được cài đặt
- **Docker Desktop** (khuyến nghị) HOẶC
- **.NET SDK 8.0** + **Node.js 18+** + **SQL Server** (nếu chạy local)

## 🚀 Cách 1: Setup với Docker (Đơn giản nhất - Khuyến nghị)

### Bước 1: Clone repository

```bash
# Clone dự án từ GitHub
git clone https://github.com/ykjob01/Plan_Intern_CS.git

# Di chuyển vào thư mục dự án
cd Plan_Intern_CS
```

### Bước 2: Khởi động toàn bộ hệ thống

```bash
# Khởi động tất cả services (database, API, frontend)
docker-compose up -d

# Xem logs để đảm bảo mọi thứ chạy OK
docker-compose logs -f
```

### Bước 3: Kiểm tra trạng thái

```bash
# Kiểm tra trạng thái các containers
docker-compose ps

# Kết quả mong đợi:
# task_mssql    - healthy
# task_api      - running
# task_frontend - running
```

### Bước 4: Truy cập ứng dụng

- **Frontend**: http://localhost:3000
- **API Swagger**: http://localhost:5001/swagger
- **SQL Server**: localhost:1433 (user: `sa`, pass: `@AAAaaa123123`)

### Tài khoản mặc định

**Admin:**
- Username: `admin`
- Password: `Admin123`

**User thường:**
- Username: `user`
- Password: `User123`

---

## 💻 Cách 2: Chạy Local (Không dùng Docker)

### Bước 1: Clone repository

```bash
git clone https://github.com/your-username/Plan_Intern_CS.git
cd Plan_Intern_CS
```

### Bước 2: Khởi động SQL Server

**Tùy chọn A: Dùng Docker chỉ cho SQL Server**
```bash
docker-compose up mssql -d
```

**Tùy chọn B: Dùng SQL Server local**
- Cài SQL Server hoặc SQL Server Express
- Cập nhật connection string trong `src/TaskApi/appsettings.Development.json`

### Bước 3: Chạy Backend API

```bash
# Di chuyển vào thư mục API
cd src/TaskApi

# Restore dependencies
dotnet restore

# Chạy migrations để tạo database
dotnet ef database update --project ../TaskInfrastructure

# Chạy API
dotnet run

# API sẽ chạy tại: http://localhost:5001
```

### Bước 4: Chạy Frontend

Mở terminal mới:

```bash
# Di chuyển vào thư mục frontend
cd frontend/task-frontend

# Cài dependencies
npm install

# Tạo file .env.local với nội dung:
echo "VITE_API_URL=http://localhost:5001/api" > .env.local

# Chạy dev server
npm run dev

# Frontend sẽ chạy tại: http://localhost:5173
```

---

## 🧪 Chạy Tests

```bash
# Chạy tất cả tests
cd tests/TaskApi.Tests
dotnet test

# Chạy với details
dotnet test --logger "console;verbosity=detailed"
```

---


## Sử dụng API

### Tài khoản mặc định

**Admin:**
- Username: admin
- Password: Admin123

**User thường:**
- Username: user
- Password: User123

### API 

Truy cập Swagger UI: http://localhost:5001/swagger

### Ví dụ sử dụng

**Đăng ký:**
```bash
curl -X POST http://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"test","email":"test@test.com","password":"Test123"}'
```

**Tạo công việc:**
```bash
curl -X POST http://localhost:5001/api/tasks \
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

## Bảo mật

- Mật khẩu được mã hóa bằng BCrypt
- Xác thực bằng JWT token (hết hạn sau 24h)
- Phân quyền dựa trên vai trò
- Validation dữ liệu đầu vào
- Ngăn chặn SQL injection
- CORS được cấu hình phù hợp

