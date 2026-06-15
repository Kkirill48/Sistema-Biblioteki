# Система управления библиотекой

Приложение для учёта книг, читателей и выдачи, построенное на C# / Windows Forms / .NET 10.

## Возможности

- Управление фондом книг (добавление, редактирование, удаление, поиск)
- Управление читателями
- Выдача и возврат книг
- Панель "Склад / фонд" с полной информацией по каждому экземпляру
- Главный экран со статистикой (всего книг, на полке, выдано, читателей, активных выдач)
- Автоматическое сохранение данных в SQLite

## Технологии

- C# / .NET 10
- Windows Forms
- Entity Framework Core (SQLite)
- Code-first подход с seed-данными

## Запуск

1. Клонируйте репозиторий
2. Откройте `LibrarySystem.csproj` в Visual Studio
3. Нажмите F5

## Структура проекта

```
LibrarySystem/
  Models/          - Book, Reader, Loan
  Data/            - LibraryDbContext (EF Core + SQLite)
  Services/        - BookService, ReaderService, LoanService
  FormControls/    - DashboardPanel, BooksPanel, ReadersPanel, LoansPanel, WarehousePanel
  Forms/           - AddBookForm, AddReaderForm, IssueBookForm
```

## Скриншоты

Главный экран со статистикой, управление книгами, читателями и выдачами.
