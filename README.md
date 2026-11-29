# WPF-Kit
Переиспользуемый набор для нативных Windows-приложений на C# / WPF / .NET 10.

## v0.1.1 preview
- Core: четыре темы (Graphite, Light, Industrial, Glass), кнопки и поля ввода, сегментированный прогресс, LED-индикатор, навигация, локальный JSON, журнал диагностики.
- Gallery: интерактивное переключение тем и элементов, реальный компонент WPF UI.
- Starter: минимальный проект с подключением Core.
- Build: повторно используемый workflow Windows x64, NuGet-пакет Core, portable EXE, тесты и запуск перед публикацией.

[Actions](https://github.com/Saitama21/WPF-Kit/actions) · [Releases](https://github.com/Saitama21/WPF-Kit/releases)

## Запуск
Скачайте WpfKit.Gallery.exe из предварительного релиза. Не требуется установка .NET, EXE не подписан. Windows x64. Системная рамка окна используется намеренно; Glass — визуальная имитация, не системный Acrylic.

## Разработка
На Windows с .NET 10 SDK: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/New-Icon.ps1`, затем `dotnet run --project src/WpfKit.Gallery`.
Подключение к новому проекту: используйте src/WpfKit.Starter как образец, добавьте ссылку на Core или локальный nupkg. Пакет пока не публикуется на NuGet.org.
Тема применяется через ThemeManager.Apply(Application.Current.Resources, Theme.Graphite).
Внешние зависимости не требуются для Core; Gallery отдельно использует WPF-UI 4.3.0.

## Политика
Сначала проверяем реальный upstream и лицензию, затем выбираем модуль. Не копируем весь репозиторий, не смешиваем UI-фреймворки без необходимости. Выпуск блокируется при ошибке сборки, регрессионных тестов или запуска Gallery/Starter.
См. docs/UPSTREAM.md и THIRD-PARTY-NOTICES.txt. Лицензия на собственный код пока не выбрана владельцем; публичность репозитория не равна разрешению на произвольное распространение.

## Resource keys
`Kit.Brush.*` — только кисти; `Kit.Style.*` — только стили. Например `Kit.Brush.Input` и `Kit.Style.Input` теперь независимые ключи. v0.1.1 исправляет коллизию ресурсов, обнаруженную тестом запуска Gallery; добавлена проверка типов ресурсов во всех темах.
