# BackgroundImageService

Windows-сервис, который по расписанию скачивает случайные обои с [wallhaven.cc](https://wallhaven.cc) и меняет фон рабочего стола.

## Требования

- Windows 10/11
- .NET 10 (или self-contained-публикация, см. [Сборка](#сборка))

## Быстрый старт

1. Получите API-ключ wallhaven: профиль на wallhaven.cc → раздел **API** → *API key*. Он не обязателен, но увеличивает лимиты запросов.
2. Создайте файл `appsettings.local.json` рядом с `BackgroundImageService.exe`:

```json
{
  "Cron": "0 0 9 * * ?",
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

3. Запустите `BackgroundImageService.exe`. Логи пишутся в папку `logs` рядом с exe.

Внимание: `appsettings.local.json` перекрывает `appsettings.json`, переменные окружения и аргументы командной строки. Личные настройки (путь, ключ) держите в нём — в репозиторий он не попадает (в `.gitignore`).

## Конфигурация

| Ключ | По умолчанию | Описание |
|---|---|---|
| `Cron` | `0 0 9 * * ?` | Cron-расписание [Quartz](https://www.quartz-scheduler.net/). В DEBUG-сборке игнорируется: джоба выполняется один раз сразу после запуска |
| `GeneratedImagesDir` | `Wallpapers` | Куда сохранять обои |
| `ClearOldImages` | `true` | Перед сохранением новых обоев удалять из `GeneratedImagesDir` старые файлы `jpg`/`jpeg`/`png` (другие файлы не удаляются; запуск с путём-корнем диска запрещён) |
| `WallHaven:Tag` | *(пусто)* | Тег поиска на wallhaven |
| `WallHaven:Sorting` | `random` | `random`, `date_add`, `top` и т.д. — см. [API wallhaven](https://wallhaven.cc/api) |
| `WallHaven:Resolution` | *(пусто)* | Например `2560x1440` |
| `WallHaven:Ratio` | *(пусто)* | Например `16x9` |
| `WallHaven:Categories` | `general=true` | Флаги `general` / `anime` / `people` |
| `WallHaven:Purity` | `sfw+sketchy` | Флаги `sfw` / `sketchy` / `nsfw` |
| `WallHaven:ApiKey` | *(пусто)* | Отправляется заголовком `X-Api-Key` |
| `Logging:File:Path` | `logs\log-.txt` | Файл лога (Serilog, ротация по дням) |
| `Logging:File:RollingInterval` | `Day` | Интервал ротации логов |
| `Logging:File:RetainedFileCountLimit` | `14` | Сколько файлов логов хранить |

## Установка

Смена обоев (`SystemParametersInfo`) работает только в пользовательском сеансе, поэтому рекомендуемый вариант — **Планировщик задач**:

1. Соберите exe (см. [Сборка](#сборка)) и положите в постоянную папку, например `C:\WallpaperService`.
2. Создайте задачу: триггер «При входе в систему», действие «Запустить программу» → `C:\WallpaperService\BackgroundImageService.exe`. Приложение остаётся висеть фоном и само меняет обои по `Cron` — поэтому на вкладке *Общие* оставьте политику «Не запускать новый экземпляр, если задача уже запущена», а само расписание задайте в конфиге, а не в триггерах.

Вариант с **Windows Service** поддерживается на уровне кода (`UseWindowsService`, `sc create ... binPath= "C:\WallpaperService\BackgroundImageService.exe" start= auto`), но служба работает в Session 0 и может не менять обои видимого рабочего стола — используйте, только если понимаете, зачем он вам.

## Сборка

```powershell
dotnet build BackgroundImageService.sln -c Release

# самодостаточный exe одной файлом:
dotnet publish BackgroundImageService/BackgroundImageService.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o C:\WallpaperService
```

## Как это работает

Quartz по расписанию запускает `WallpaperJob`: он запрашивает у wallhaven первую страницу поиска по настроенным фильтрам, выбирает случайное изображение, скачивает его в `GeneratedImagesDir` и применяет через `SystemParametersInfo`.
