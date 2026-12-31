**English** | [Русский ниже](#версия-на-русском)

First release.

A Windows utility that downloads random wallpapers from wallhaven.cc and sets them as your desktop background. It runs one shot: change a wallpaper, then exit.

## Features

- Run `BackgroundImageService.exe` — the wallpaper changes immediately on startup.
- "Next background image" entry in the desktop right-click menu: `BackgroundImageService.exe install-menu` (remove with `uninstall-menu`, no administrator rights required).
- Scheduling via Task Scheduler: the app exits right after changing the wallpaper, so you set the cadence in the task triggers.
- Flexible wallhaven filters: tag, sorting (including `random`), order, resolution, aspect ratio, categories, purity, and a random seed for a fresh selection per request.
- The wallhaven API key is sent as the `X-Api-Key` header (it never appears in URLs).
- Serilog file logs next to the exe, daily rotation.

## Installation

1. Extract the archive to a permanent folder (e.g. `C:\WallpaperService`).
2. Create `appsettings.local.json` next to the exe — example and a full settings table in the [English README](https://github.com/MaratMR/BackgroundImageService/blob/master/README.md#configuration) / [Русский README](https://github.com/MaratMR/BackgroundImageService/blob/master/README.ru.md#конфигурация).
3. Run `BackgroundImageService.exe` — the wallpaper changes immediately.

The archive is self-contained: no .NET installation required.

## Fixes and improvements in this release

- Microsoft.Extensions.* packages updated to 10.0.16 (matching .NET 10).
- `ClearOldImages` now deletes only `jpg`/`jpeg`/`png` and refuses to run when `GeneratedImagesDir` points at a drive root.
- Fixed `RandomStringGenerator`: the internal buffer was hardcoded to 6 characters and crashed for any other length.
- Configuration and relative log paths now resolve against the exe folder instead of the working directory (important when launched from the context menu).
- `appsettings.local.json` correctly overrides other configuration sources; environment variables and command-line arguments work again.
- Added a test project (xUnit, 30 tests) and CI: `-warnaserror` build plus tests on every push/PR.

## Known limitations

- The context-menu entry stores the exe path in the registry — run `install-menu` again after moving the file.
- Wallpaper switching works only in an interactive user session (running as a Windows Service in Session 0 will not change your visible wallpaper).

---

<a id="версия-на-русском"></a>

## Версия на русском

Первый релиз.

Утилита для Windows: скачивает случайные обои с wallhaven.cc и меняет фон рабочего стола. Работает одним запуском: сменил обои — вышел.

## Возможности

- Смена обоев запуском `BackgroundImageService.exe` — сразу после старта приложения.
- Пункт «Следующее фоновое изображение» в контекстном меню рабочего стола: `BackgroundImageService.exe install-menu` (убрать — `uninstall-menu`, права администратора не нужны).
- Расписание — через Планировщик задач: приложение завершается сразу после смены обоев, периодичность задаёте в триггерах.
- Гибкие фильтры wallhaven: тег, сортировка (включая `random`), порядок, разрешение, соотношение сторон, категории, purity, случайный seed для новой выборки при каждом запросе.
- API-ключ wallhaven передаётся заголовком `X-Api-Key` (не светится в URL).
- Логи Serilog в папку рядом с exe, ротация по дням.

## Установка

1. Распакуйте архив в постоянную папку (например `C:\WallpaperService`).
2. Создайте `appsettings.local.json` рядом с exe — пример и таблица всех настроек в [README](https://github.com/MaratMR/BackgroundImageService/blob/master/README.ru.md#конфигурация).
3. Запустите `BackgroundImageService.exe` — обои сменятся сразу.

Архив self-contained: .NET на машине не нужен.

## Исправления и улучшения в этой версии

- Обновлены пакеты Microsoft.Extensions.* до 10.0.16 (в тон .NET 10).
- Очистка папки обоев (`ClearOldImages`) удаляет только `jpg`/`jpeg`/`png` и отказывается работать, если `GeneratedImagesDir` указан как корень диска.
- Исправлен `RandomStringGenerator`: внутренний буфер был захардкожен на 6 символов — генератор seed падал при любой другой длине.
- Конфигурация и относительные пути логов разрешаются относительно папки с exe: поведение больше не зависит от рабочей директории (важно при запуске из контекстного меню).
- `appsettings.local.json` корректно перекрывает остальные источники настроек, переменные окружения и аргументы снова работают.
- Добавлен тест-проект (xUnit, 30 тестов) и CI: сборка с `-warnaserror` + прогон тестов на каждый push/PR.

## Известные ограничения

- Контекстное меню хранит путь к exe в реестре — после переноса файла выполните `install-menu` повторно.
- Смена обоев работает только в пользовательском сеансе (запуск из Windows Service в Session 0 обои не поменяет).
