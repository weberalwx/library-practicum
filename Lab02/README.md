# Лабораторная работа 2. Интерфейсы, репозиторий и JSON

Выполняйте команды из каталога `Lab02`. Нужен .NET SDK 8.0. При первой сборке необходим доступ к NuGet. SQLite входит в зависимости проектов.

```sh
dotnet restore Lab02.sln
dotnet build Lab02.sln -c Release --no-restore
dotnet test Lab02.sln -c Release --no-build
```

## 1. Интерфейсы

```sh
dotnet run --project Interfaces
```

Метод Move сдвигает точку на заданный вектор. Draw выводит текстовое представление фигуры. Для куба GetArea возвращает площадь всей поверхности, GetPerimeter суммирует длины 12 рёбер. Пример с лишними методами расположен в Legacy.cs, его переработка в Devices.cs. Оплата имитируется. FileLogger дописывает две строки в work.log в рабочем каталоге программы.

## 2. Каталог библиотеки

```sh
dotnet run --project LibraryDemo
```

Library представляет собой отдельную библиотеку классов. Для повторного использования подключите Library.csproj через ProjectReference, создайте LibraryDb с настройками SQLite и передайте его в UnitOfWork. Контекст закрывает вызывающий код. Каждый экземпляр UnitOfWork использует один контекст, изменения сохраняются вызовом Save или SaveAsync. GenericRepository рассчитан на сущности с одиночным ключом int.

У одной книги бывает несколько авторов. В BookAuthors пара (BookId, AuthorId) служит первичным ключом, оба столбца ссылаются на соответствующие Id в Books и Authors. Пример использует SQLite в памяти и заканчивается удалением книги. Оба автора остаются в базе до закрытия соединения. Для файловой базы достаточно передать в UseSqlite строку `Data Source=library.db` вместо открытого соединения.

## 3. Сервис пользователей

```sh
dotnet run --project UserApi
```

Сервис слушает http://127.0.0.1:5082 и создаёт файл users.db в рабочем каталоге приложения. Остановка по Ctrl+C. В POST и PUT передавайте JSON с полями Login и PassHash. Логин содержит от 3 до 32 латинских букв, цифр или знаков подчёркивания. Сравнение логинов не учитывает регистр. PassHash содержит 64 шестнадцатеричные цифры SHA-256. Сервер проверяет формат и сохраняет результат дополнительного хеширования через ASP.NET Core Identity PasswordHasher с индивидуальной солью. В ответах хеш отсутствует.

Пример для второго окна PowerShell 7.2 или новее. Используется случайное тестовое значение.

```powershell
$uri = 'http://127.0.0.1:5082/user'
$bytes = [Security.Cryptography.RandomNumberGenerator]::GetBytes(32)
$hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes))
$data = @{ Login = 'reader'; PassHash = $hash }
$params = @{ ContentType = 'application/json'; NoProxy = $true }
$user = Invoke-RestMethod @params -Method Post -Uri $uri -Body ($data | ConvertTo-Json)
$item = "$uri/$($user.id)"
Invoke-RestMethod -NoProxy -Uri $item
$data.Login = 'reader_2'
Invoke-RestMethod @params -Method Put -Uri $item -Body ($data | ConvertTo-Json)
Invoke-RestMethod -NoProxy -Method Delete -Uri $item
```

| Запрос | Успех | Ошибки |
| --- | --- | --- |
| POST /user | 201, id и login | 400, 409 |
| GET /user/{id} | 200, id и login | 404 |
| PUT /user/{id} | 200, id и login | 400, 404, 409 |
| DELETE /user/{id} | 200, deleted | 404 |

400 означает ошибку данных, 404 относится к отсутствующей записи, 409 означает занятый логин. Пример предназначен только для локальных испытаний с искусственными данными. У сервиса нет авторизации и TLS. Клиентский хеш можно повторно отправить, поэтому его также нужно считать секретом.

## Проверки

Lab02.Tests содержит пять тестов интерфейсов, три теста репозиториев и один сценарий с 14 HTTP-запросами. Тест API запускает Kestrel на свободном локальном порту с временной базой и не требует отдельно работающего сервиса. Для вывода тел ответов выполните

```sh
dotnet test Lab02.sln --logger "console;verbosity=detailed"
```
