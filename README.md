# UniversityIdentityApp

ASP.NET Core Identity арқылы тіркелу, кіру, шығу және Admin / Student рөлдік рұқсаттары (5-апта үй тапсырмасы).

**Студент:** Нурлаева Әсем, ИСК243, Абай университеті

## Қолданылған нұсқалар

- .NET 10 (ASP.NET Core MVC)
- Entity Framework Core 10.0.15
- Дерекқор: SQLite (`app.db` файлы репозиторийге қосылмайды)

## Жобаны іске қосу қадамдары

1. Репозиторийді жүктеп алыңыз:
   ```
   git clone https://github.com/asem-2007/UniversityIdentityApp.git
   cd UniversityIdentityApp
   ```
2. Admin пайдаланушының деректерін user-secrets арқылы беріңіз (құпия мәндер кодта және репозиторийде сақталмайды):
   ```
   dotnet user-secrets init
   dotnet user-secrets set "SeedAdmin:Email" "admin@univ.kz"
   dotnet user-secrets set "SeedAdmin:Password" "<өз құпиясөзіңіз>"
   ```
   Құпиясөз талаптары: кемінде 8 таңба, бір сан, бір бас әріп және бір арнайы таңба (мысалы, `!`).
3. `dotnet-ef` құралын орнатыңыз (егер жоқ болса):
   ```
   dotnet tool install --global dotnet-ef --version 10.0.15
   ```
4. Дерекқорды жаңартыңыз (миграциялар `Migrations` папкасында):
   ```
   dotnet ef database update
   ```
5. Қосымшаны іске қосыңыз:
   ```
   dotnet run
   ```
   Содан кейін браузерде консольда көрсетілген мекенжайды ашыңыз (мысалы, http://localhost:5005).

## Жоба құрылымы

| Файл | Міндеті |
|---|---|
| `Models/ApplicationUser.cs` | `IdentityUser` класынан мұраланған, `FirstName`, `LastName` өрістері бар |
| `Data/AppDbContext.cs` | `IdentityDbContext<ApplicationUser>`, `Students` кестесі |
| `Data/SeedData.cs` | Іске қосылғанда Admin және Student рөлдерін, Admin пайдаланушыны және тест студенттерді құрады |
| `Controllers/AccountController.cs` | Register, Login, Logout (POST + `[ValidateAntiForgeryToken]`), AccessDenied |
| `Controllers/StudentsController.cs` | Тізім `[Authorize]`, жою `[Authorize(Roles = "Admin")]` |
| `ViewModels/` | `RegisterViewModel`, `LoginViewModel` (серверлік валидация) |

## Рөлдер мен рұқсаттар

- Жаңа пайдаланушы тіркелгенде серверде автоматты түрде **Student** рөлін алады (рөл формадан қабылданбайды).
- Жүйеге кірмеген пайдаланушы `/Students` бетіне өте алмайды, ол Login бетіне бағытталады.
- **Student:** студенттер тізімін көреді, жоя алмайды (батырма көрінбейді, ал тікелей POST сұрауы `AccessDenied` қайтарады).
- **Admin:** тізімді көреді және студентті жоя алады.

## Қауіпсіздік

- Құпиясөз ашық түрде сақталмайды, Identity оны хэштейді.
- Құпиясөз талаптары: 8 таңба, сан, бас әріп, арнайы таңба.
- Email бірегей болуы керек (`RequireUniqueEmail`); қайталанса түсінікті қате көрсетіледі.
- Admin құпиясөзі кодқа жазылмайды, `dotnet user-secrets` арқылы беріледі.
- POST әрекеттерінде `[ValidateAntiForgeryToken]` қолданылған.
- `.gitignore` ішінде `*.db` файлдары бар, құпия мәндер репозиторийге жарияланбайды.

## Тестілеу нәтижелері (скриншоттар)

`screenshots/` папкасында:

| Файл | Сипаттамасы |
|---|---|
| `1-register.png` | Тіркелу: валидация қателері (қате email, әлсіз құпиясөз, құпиясөздер сәйкес емес) |
| `2-login.png` | Кіру: Admin жүйеге кірді |
| `3-student.png` | Student: тізімді көреді, «Жою» батырмасы жоқ |
| `4-admin.png` | Admin: тізімде «Жою» батырмалары бар |
| `5-login-error.png` | Қате құпиясөзбен кіру әрекеті: «Email немесе құпиясөз қате» |

## Қысқа қорытынды

**Мәселе:** `/Account/Register` және `/Account/Login` беттері 404 қатесін берді, ал `/Account/Register` бетінің өзі бос болып шықты.

**Шешім:** `AccountController` класы `Controller` базалық класынан мұраланбаған екен (`class AccountController : Controller` болуы керек), сондықтан ASP.NET Core оны контроллер деп танымады. Класты дұрыс жазып, қосымшаны қайта іске қосқаннан кейін 404 жоғалды. Бос бет `Register.cshtml` файлында код болмағандықтан болды, форманы толтырып шештім.

**Қосымша мәселе:** `dotnet add package` командасы 11.0.0 нұсқасын таңдады, ол net10.0 жобасымен үйлеспейді (NU1202). Шешімі: `--version "10.0.*"` параметрімен 10.x нұсқасын орнату.
