# Библиотека. Учебные проекты на C#

В первой работе программа выдаёт книгу и возвращает её на полку. Для второго практикума есть три отдельных примера. В третьем показано, как проходят выдача, бронирование и возврат. В четвёртом сравниваются две версии расчёта платы за просрочку.

Для сборки нужен .NET SDK 8. Для проверки схемы и покрытия нужен Python 3.10 или новее. Выполняйте команды из корня репозитория.

```sh
dotnet run --project Lab01/Library.Cli -c Release
dotnet build Lab02/Lab02.sln -c Release
dotnet test Lab02/Lab02.sln -c Release --no-build
python Lab03/check_model.py
dotnet build Lab04/Lab04.sln -c Release
dotnet test Lab04/Lab04.sln -c Release --no-build --collect:"XPlat Code Coverage" --results-directory artifacts/lab04
python tools/verify_coverage.py artifacts/lab04
dotnet run --project Lab04/Benchmark -c Release --no-build
```

Команда проверки покрытия ожидает один XML в папке результатов. Для нового замера укажите пустую папку в обеих командах. В истории Git исходный вариант расчёта находится в коммите db4eada, переработанный в ed1a3f6.

- [Структура решения и схема SQLite](Lab01)
- [Интерфейсы, репозиторий и сервис пользователей](Lab02)
- [Диаграммы и проверка ограничений](Lab03)
- [Расчёт просрочки и тесты](Lab04)

Данные в примерах вымышлены. Сервис пользователей предназначен для локального запуска. Документы для сдачи в репозиторий не входят.
