# BaiTapBuoi3

Bài tập **ASP.NET Core MVC — Buổi 3**: Form Login, Quản lý sách, Validation, Middleware.

---

## Mục lục

1. [Chạy project](#chạy-project)
2. [Cấu trúc thư mục](#cấu-trúc-thư-mục)
3. [Mô hình MVC](#mô-hình-mvc)
4. [Bài 4 – Form Login](#bài-4--form-login)
5. [Bài 5 – Quản lý sách](#bài-5--quản-lý-sách)
6. [Bài 6 – Validation](#bài-6--validation)
7. [Bài 7 – Middleware](#bài-7--middleware)
8. [Routing (đường dẫn URL)](#routing-đường-dẫn-url)
9. [Ghi chú kỹ thuật](#ghi-chú-kỹ-thuật)
10. [Câu hỏi báo cáo (Bài 7)](#câu-hỏi-báo-cáo-bài-7)

---

## Chạy project

```bash
cd BaiTapBuoi3
dotnet run
```

Mở trình duyệt theo địa chỉ hiển thị (ví dụ `https://localhost:7xxx`).

**Yêu cầu:** .NET SDK (project dùng `net10.0`), có internet để tải Bootstrap/jQuery từ CDN.

---

## Cấu trúc thư mục

```
BaiTapBuoi3/
├── Controllers/          # Xử lý request, logic điều hướng
│   ├── HomeController.cs
│   ├── AccountController.cs   # Bài 4 – Login
│   └── BookController.cs      # Bài 5, 6 – Sách
├── Middlewares/          # Bài 7 – Middleware
│   └── RequestLoggingMiddleware.cs
├── Models/               # Class dữ liệu + ViewModel
│   ├── Book.cs
│   ├── LoginViewModel.cs
│   └── AddBookViewModel.cs
├── Views/                # Giao diện HTML (Razor)
│   ├── Home/
│   ├── Account/Login.cshtml
│   ├── Book/Index, Detail, Add.cshtml
│   └── Shared/_Layout.cshtml
├── wwwroot/              # File tĩnh (CSS, JS)
├── Program.cs            # Cấu hình ứng dụng
└── appsettings.json
```

| Thành phần | Vai trò |
|------------|---------|
| **Model** | Dữ liệu (Book) hoặc dữ liệu form (LoginViewModel, AddBookViewModel) |
| **View** | Hiển thị HTML cho người dùng |
| **Controller** | Nhận request, xử lý, trả về View hoặc redirect |

---

## Mô hình MVC

Luồng xử lý một request điển hình:

```
Trình duyệt  →  URL (/Book/Index)
      ↓
Routing (Program.cs)  →  chọn BookController.Index()
      ↓
Controller  →  lấy dữ liệu, gọi return View(...)
      ↓
View (.cshtml)  →  render HTML  →  trả về trình duyệt
```

**`Program.cs`** đăng ký MVC và route mặc định:

```csharp
builder.Services.AddControllersWithViews();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

- `{controller}`: tên controller (bỏ hậu tố `Controller`) → `Book`
- `{action}`: tên method → `Index`, `Detail`, `Add`...
- `{id?}`: tham số tùy chọn → dùng cho `/Book/Detail/1`

---

## Bài 4 – Form Login

### Mục tiêu

- Nhận dữ liệu từ form (GET hiển thị form, POST gửi dữ liệu)
- **Model Binding**: ASP.NET tự gán `Username`, `Password` vào `LoginViewModel`

### File liên quan

| File | Mô tả |
|------|--------|
| `Models/LoginViewModel.cs` | Property `Username`, `Password` |
| `Controllers/AccountController.cs` | Action `Login` GET và POST |
| `Views/Account/Login.cshtml` | Form đăng nhập |

### `AccountController.cs`

```csharp
[HttpGet]
public IActionResult Login()
{
    return View();  // Hiển thị form trống
}

[HttpPost]
public IActionResult Login(LoginViewModel model)
{
    if (model.Username == "admin" && model.Password == "123")
        ViewBag.Message = "Login success";
    else
        ViewBag.Message = "Login failed";

    return View(model);  // Trả lại view + thông báo
}
```

- **`[HttpGet]`**: chỉ xử lý khi mở trang (không gửi form).
- **`[HttpPost]`**: xử lý khi bấm nút Login (`method="post"`).
- **`LoginViewModel model`**: framework đọc `Username`, `Password` từ form và gán vào object.
- **`ViewBag.Message`**: truyền chuỗi thông báo sang View (không cần khai báo trong Model).

### `Login.cshtml`

```html
<form asp-action="Login" method="post">
    <input asp-for="Username" />
    <input asp-for="Password" type="password" />
    <button type="submit">Login</button>
</form>
```

- **`asp-action="Login"`**: POST về cùng action `Login`.
- **`asp-for="Username"`**: tạo `name="Username"` khớp property trong ViewModel.

### Tài khoản thử

| Username | Password | Kết quả |
|----------|----------|---------|
| `admin` | `123` | Login success |
| Khác | Khác | Login failed |

**URL:** `/Account/Login`

---

## Bài 5 – Quản lý sách

### Mục tiêu

Áp dụng **Controller + View + Routing**: danh sách sách, chi tiết, thêm sách.

### Model `Book`

```csharp
public class Book
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

### Dữ liệu mẫu (trong `BookController`)

```csharp
private static readonly List<Book> Books = [
    new Book { Id = 1, Name = "Clean Code", Price = 20 },
    new Book { Id = 2, Name = "ASP.NET MVC", Price = 15 },
    new Book { Id = 3, Name = "Design Pattern", Price = 25 }
];
```

Danh sách `static` lưu trong bộ nhớ — khi tắt app dữ liệu thêm mới sẽ mất (phù hợp bài tập, chưa dùng database).

### Chức năng 1 – Danh sách sách

**Action:** `BookController.Index()`

```csharp
public IActionResult Index()
{
    return View(Books);  // Truyền List<Book> sang View
}
```

**View:** `Views/Book/Index.cshtml` — `@model IEnumerable<Book>`, vòng lặp `@foreach` in bảng Id | Name | Price.

**URL:** `/Book/Index`

### Chức năng 2 – Chi tiết sách

**Action:** `BookController.Detail(int id)`

```csharp
var book = Books.FirstOrDefault(b => b.Id == id);
if (book == null) return NotFound();
return View(book);
```

- Tham số `id` lấy từ URL: `/Book/Detail/1` → `id = 1`.
- **`NotFound()`**: trả HTTP 404 nếu không có sách.

**View:** `Views/Book/Detail.cshtml` — hiển thị Id, Name, Price.

### Chức năng 3 – Thêm sách

**GET** `Add()`: trả form trống (`AddBookViewModel`).

**POST** `Add(AddBookViewModel model)`:

1. Kiểm tra `ModelState.IsValid` (Bài 6).
2. Tạo `Id` mới = max(Id) + 1.
3. Thêm vào `Books`.
4. Gán `ViewBag.SuccessMessage` và `ViewBag.AddedBook` để hiển thị **đầy đủ thông tin sách vừa thêm** (Id, Tên, Giá).

```csharp
ViewBag.SuccessMessage = "Thêm sách thành công!";
ViewBag.AddedBook = newBook;
return View(new AddBookViewModel());
```

**URL:** `/Book/Add`

---

## Bài 6 – Validation

### Mục tiêu

Kiểm tra dữ liệu form thêm sách bằng **Data Annotation** và **`ModelState`**.

### `AddBookViewModel.cs`

```csharp
[Required(ErrorMessage = "Không được để trống")]
[Display(Name = "Tên sách")]
public string Name { get; set; }

[Required(ErrorMessage = "Giá phải lớn hơn 0")]
[Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
[Display(Name = "Giá")]
public decimal? Price { get; set; }
```

| Rule | Ý nghĩa |
|------|---------|
| `[Required]` | Không được để trống |
| `[Range(0.01, ...)]` | Giá phải > 0 |
| `[Display]` | Nhãn hiển thị trên form |
| `decimal?` | Phân biệt “chưa nhập” (null) và giá = 0 |

### Trong Controller

```csharp
if (!ModelState.IsValid)
{
    return View(model);  // Trả lại form kèm lỗi
}
```

ASP.NET tự validate theo attribute trên Model trước khi vào logic thêm sách.

### Trong View `Add.cshtml`

```html
<span asp-validation-for="Name" class="text-danger"></span>
<div asp-validation-summary="All"></div>
```

```html
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

- **`asp-validation-for`**: hiển thị lỗi từng field.
- **`asp-validation-summary`**: tóm tắt lỗi.
- **jQuery Validation** (CDN): kiểm tra phía client trước khi submit.

### Quy tắc hiển thị

| Lỗi | Thông báo |
|-----|-----------|
| Tên rỗng | Không được để trống |
| Giá ≤ 0 hoặc trống | Giá phải lớn hơn 0 |

---

## Bài 7 – Middleware

### Mục tiêu

- Hiểu **middleware** xử lý request trước/sau khi vào Controller.
- Ghi log request ra **Console**.
- Chặn một số URL không hợp lệ trước khi vào `BookController`.

### Middleware là gì?

Middleware là các thành phần xếp thành **pipeline** (chuỗi xử lý). Mỗi request đi qua từng middleware theo thứ tự. Middleware có thể:

- Xử lý **trước** Controller (ghi log, kiểm tra URL…)
- Gọi `await _next(context)` để chuyển request tiếp
- Xử lý **sau** khi Controller trả lời (ghi status code)

```
Request → Middleware 1 → Middleware 2 → Routing → Controller → View
                ↑                                              ↓
                └──────────── quay lại pipeline ───────────────┘
```

### File `Middlewares/RequestLoggingMiddleware.cs`

```csharp
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. TRƯỚC _next: ghi log request
        var time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? "";

        Console.WriteLine($"[{time}] Method: {method} - Path: {path}");

        // 2. Chặn URL id không hợp lệ
        if (path.Equals("/Book/Detail/0", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/Book/Detail/-1", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("Book id không hợp lệ");
            return;  // Không gọi _next → không vào Controller
        }

        // 3. Chuyển request tiếp trong pipeline
        await _next(context);

        // 4. SAU _next: ghi status code
        Console.WriteLine($"Status Code: {context.Response.StatusCode}");
    }
}
```

### Chức năng 1 – Ghi log request

Mỗi lần truy cập, Console in:

```
[2026-06-02 10:30:15] Method: GET - Path: /Book/Index
[2026-06-02 10:31:02] Method: GET - Path: /Book/Detail/1
[2026-06-02 10:32:10] Method: POST - Path: /Book/Add
```

### Chức năng 2 – Ghi log status code

Sau `await _next(context)`, in mã HTTP trả về:

```
Status Code: 200
Status Code: 404
Status Code: 400
```

### Chức năng 3 – Chặn URL không hợp lệ

| URL truy cập | Kết quả |
|--------------|---------|
| `/Book/Detail/0` | Status **400**, nội dung: `Book id không hợp lệ` |
| `/Book/Detail/-1` | Status **400**, nội dung: `Book id không hợp lệ` |
| `/Book/Detail/1` | Đi tiếp vào Controller bình thường |

### Chức năng 4 – Đăng ký trong `Program.cs`

Middleware phải đặt **trước** `MapControllerRoute`:

```csharp
using BaiTapBuoi3.Middlewares;

app.UseAuthorization();

app.UseMiddleware<RequestLoggingMiddleware>();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

### Cách kiểm tra (quay video minh chứng)

1. Chạy `dotnet run`, mở terminal xem Console.
2. Truy cập `/Book/Index`, `/Book/Detail/1` → thấy log Method + Path + Status 200.
3. Truy cập `/Book/Detail/0` → trang hiện `Book id không hợp lệ`, Console có Status 400.
4. Submit form thêm sách (POST `/Book/Add`) → thấy log Method: POST.

> **Lưu ý:** Project dùng action `Add` thay vì `Create` trong đề mẫu — chức năng tương đương.

---

## Routing (đường dẫn URL)

| URL | Controller.Action | Mô tả |
|-----|-------------------|--------|
| `/` hoặc `/Home/Index` | Home.Index | Trang chủ |
| `/Account/Login` | Account.Login | Form login |
| `/Book/Index` | Book.Index | Danh sách sách |
| `/Book/Detail/1` | Book.Detail(id=1) | Chi tiết sách id=1 |
| `/Book/Add` | Book.Add | Form thêm sách |

Link trong View dùng Tag Helper:

```html
<a asp-controller="Book" asp-action="Detail" asp-route-id="@book.Id">Chi tiết</a>
```

---

## Ghi chú kỹ thuật

### Layout chung

`Views/Shared/_Layout.cshtml` — menu, Bootstrap (CDN), `@RenderBody()` chèn nội dung từng trang.

`_ViewStart.cshtml` gán layout mặc định cho mọi View.

`_ViewImports.cshtml` import namespace Models và bật Tag Helpers.

### ViewBag vs Model

| Cách | Dùng khi |
|------|----------|
| **Model** (`@model Book`) | Dữ liệu chính, có kiểu, validation |
| **ViewBag** | Dữ liệu phụ (thông báo, sách vừa thêm) — không strongly-typed |

### Repo gọn cho GitHub (dưới 100 file)

Khi đẩy lên GitHub, chỉ commit **source code** (~30 file), không gồm `bin/`, `obj/`, `.vs/`:

```bash
git add .
git status   # kiểm tra — không thấy bin/, obj/, .vs/
```

- `.gitignore` loại bỏ thư mục build và file tạm.
- Bootstrap/jQuery dùng **CDN** (không có `wwwroot/lib`).
- Tắt `ScopedCssEnabled` để không sinh thêm file CSS build.

**Trước khi push**, có thể xóa thư mục build trên máy:

```bash
# PowerShell
Remove-Item -Recurse -Force BaiTapBuoi3\bin, BaiTapBuoi3\obj, .vs -ErrorAction SilentlyContinue
```

### Hạn chế bài tập

- Chưa dùng database (Entity Framework).
- Login chưa lưu session — chỉ hiển thị thông báo trên cùng trang.
- Dữ liệu sách mất khi restart ứng dụng.

---

## Tóm tắt kiến thức trọng tâm

| Khái niệm | Ví dụ trong project |
|-----------|---------------------|
| **HttpGet / HttpPost** | Login, Add sách |
| **Model Binding** | `Login(LoginViewModel model)`, `Add(AddBookViewModel model)` |
| **Data Annotation** | `[Required]`, `[Range]` trên AddBookViewModel |
| **ModelState** | `if (!ModelState.IsValid)` |
| **Routing** | `{controller}/{action}/{id?}` |
| **Tag Helpers** | `asp-for`, `asp-action`, `asp-validation-for` |
| **Middleware** | `RequestLoggingMiddleware`, `UseMiddleware<>()` |

---

## Câu hỏi báo cáo (Bài 7)

**1. Middleware trong ASP.NET Core dùng để làm gì?**

Dùng để xử lý HTTP request/response theo chuỗi pipeline: ghi log, xác thực, nén dữ liệu, chặn request… trước hoặc sau khi vào Controller.

**2. Middleware khác Controller ở điểm nào?**

- Middleware chạy cho **mọi request** phù hợp với vị trí trong pipeline, không gắn với một URL/action cụ thể như Controller.
- Controller xử lý theo **routing** (action cụ thể), trả View hoặc dữ liệu.
- Middleware thường là logic **tầng ngang** (cross-cutting); Controller là logic **nghiệp vụ** từng chức năng.

**3. Dòng `await _next(context);` có ý nghĩa gì?**

Gọi middleware **tiếp theo** trong pipeline (hoặc endpoint/Controller). Sau khi phần sau xử lý xong, code phía dưới dòng này mới chạy (xử lý “sau” request).

**4. Vì sao `return;` thì request không vào Controller?**

Vì không gọi `_next(context)` — pipeline dừng tại middleware hiện tại. Response đã được ghi (ví dụ 400) nên request không được chuyển xuống Controller.

**5. Đặt middleware sau `MapControllerRoute` thì sao?**

Request có thể **không đi qua** middleware đó (endpoint đã được map trước), nên log/chặn URL **không hoạt động** đúng như mong muốn.

**6. Thêm middleware khác viết thế nào?**

Tạo class middleware mới, rồi đăng ký theo thứ tự trong `Program.cs`:

```csharp
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<TenMiddlewareKhac>();
app.MapControllerRoute(...);
```

Hoặc dùng extension: `app.UseMyMiddleware();`
