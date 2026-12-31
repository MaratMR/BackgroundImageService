# BackgroundImageService

[English](README.md) | **Русский**

![build](https://github.com/MaratMR/BackgroundImageService/actions/workflows/build.yml/badge.svg)

Утилита для Windows: скачивает случайные обои с [wallhaven.cc](https://wallhaven.cc) и меняет фон рабочего стола. Работает одним запуском: сменил обои — вышел. Можно менять обои из контекстного меню рабочего стола или запускать по расписанию Планировщиком задач.

## Требования

- Windows 10/11
- .NET 10 (не нужен при self-contained-публикации, см. [Сборка](#сборка))

## Быстрый старт

1. Получите API-ключ wallhaven: профиль на wallhaven.cc → раздел **API** → *API key*. Не обязателен, но увеличивает лимиты запросов.
2. Создайте файл `appsettings.local.json` рядом с `BackgroundImageService.exe`:

```json
{
  "GeneratedImagesDir": "C:\\Wallpapers",
  "ClearOldImages": true,
  "WallHaven": {
    "Tag": "nature",
    "Sorting": "random",
    "Resolution": "2560x1440",
    "Categories": { "general": true, "anime": false, "people": false },
    "Purity": { "sfw": true, "sketchy": true, "nsfw": false },
    "ApiKey": "***"
  }
}
```

3. Запустите `BackgroundImageService.exe` — обои сменятся сразу. Логи — в папке `logs` рядом с exe.

Внимание: `appsettings.local.json` перекрывает `appsettings.json`, переменные окружения и аргументы. Личные настройки (путь, ключ) держите в нём — файл в `.gitignore` и в репозиторий не попадает.

## Контекстное меню рабочего стола

```powershell
BackgroundImageService.exe install-menu    # добавить «Следующее фоновое изображение» в меню ПКМ по рабочему столу
BackgroundImageService.exe uninstall-menu  # убрать
```

Записи идут в `HKCU\Software\Classes\DesktopBackground\shell` — права администратора не нужны. Если перенесли exe в другую папку, выполните `install-menu` заново (в реестре запоминается путь).

## Расписание

Встроенного планировщика нет — приложение завершается сразу после смены обоев. Автоматизацию делает **Планировщик задач**: он по расписанию запускает `BackgroundImageService.exe`. Пример ниже меняет обои каждый час.

GUI (`taskschd.msc`):

1. Откройте **Планировщик задач** (`Win+R` → `taskschd.msc`) → справа **«Создать задачу…»** (не «создать простую задачу» — повторы настраиваются только в полной форме).
2. **Общие**: имя `WallpaperChanger`; оставьте «Только при входе пользователя в систему».
3. **Триггеры → Создать**: «Начать задачу»: **При входе в систему**; поставьте галку **«Повторять задачу каждые»** — 1 час, «в течение» — **бессрочно**.
4. **Действия → Создать**: «Запустить программу» → `C:\WallpaperService\BackgroundImageService.exe`; «Рабочая папка (рекомендуется)» — папка с exe.
5. **Условия**: снимите «Запускать задачу только при питании от электросети».
6. **Параметры**: оставьте «Не запускать новый экземпляр, если задача уже запущена»; «Остановить задачу, если она выполняется дольше: 1 час»; по желанию «Перезапускать при сбое: 3 раза с интервалом 1 минута».
7. OK. Проверка: ПКМ по задаче → **«Выполнить»** — обои сменятся сразу, а в папке `logs` появится запись.

Командная строка (та же настройка «каждый час»):

```cmd
schtasks /Create /TN WallpaperChanger /TR "C:\WallpaperService\BackgroundImageService.exe" /SC HOURLY /MO 1 /F
schtasks /Run /TN WallpaperChanger            :: проверка запуском
schtasks /Delete /TN WallpaperChanger /F      :: удалить задачу
```

Важно: задача должна работать в интерактивном сеансе пользователя — из фонового/сервисного аккаунта (Session 0) обои не меняются.

## Конфигурация

| Ключ | По умолчанию | Описание |
|---|---|---|
| `GeneratedImagesDir` | `Wallpapers` | Куда сохранять обои |
| `ClearOldImages` | `true` | Перед сохранением новых обоев удалять из `GeneratedImagesDir` старые `jpg`/`jpeg`/`png` (другие файлы не удаляются; путь-корень диска запрещён) |
| `WallHaven:Tag` | *(пусто)* | Тег поиска на wallhaven |
| `WallHaven:Sorting` | `random` | `random`, `date_add`, `top` и т.д. — см. [API wallhaven](https://wallhaven.cc/help/api) |
| `WallHaven:Order` | `desc` | `asc` / `desc` |
| `WallHaven:TopRange` | `1M` | Период для `Sorting: top`: `1d`, `1w`, `1M`, `3M`, `6M`, `1y` |
| `WallHaven:Resolution` | *(пусто)* | Например `2560x1440` |
| `WallHaven:Ratio` | `16x9` | Например `16x9` |
| `WallHaven:Categories` | `general=true` | Флаги `general` / `anime` / `people` |
| `WallHaven:Purity` | `sfw+sketchy` | Флаги `sfw` / `sketchy` / `nsfw` |
| `WallHaven:ApiKey` | *(пусто)* | **Необязателен — всё работает и без него.** Отправляется заголовком `X-Api-Key`; с ключом выше лимиты запросов и доступнее выборка |
| `WallHaven:RandomizeSeed` | `false` | Каждый запрос — новая случайная выборка (иначе wallhaven отдаёт закэшированный набор) |
| `Logging:File:Path` | `logs\log-.txt` | Файл лога (Serilog); относительный путь считается от папки с exe |
| `Logging:File:RollingInterval` | `Day` | Интервал ротации логов |
| `Logging:File:RetainedFileCountLimit` | `14` | Сколько файлов логов хранить |

## Сборка

```powershell
dotnet build BackgroundImageService.sln -c Release

# самодостаточный exe одним файлом:
dotnet publish BackgroundImageService/BackgroundImageService.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o C:\WallpaperService
```

## Как это работает

Программа запрашивает у wallhaven первую страницу поиска по настроенным фильтрам, выбирает случайное изображение, скачивает его в `GeneratedImagesDir` и применяет через `SystemParametersInfo`. Запись в реестр — только через `install-menu`/`uninstall-menu`.
