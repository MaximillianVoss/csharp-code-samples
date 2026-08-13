# Base CSharp

<!-- repo-metadata:start -->
<!-- repo-target-name: csharp-code-samples -->
<!-- repo-topics: csharp, type-lab, learning, dotnet -->
<!-- repo-description-ru: Учебный набор базовых C#/.NET Framework 4.8 заготовок: консольные утилиты, WinForms/WPF окна и контролы, WebForms-примеры, Excel/CSV parser, logger, text analyzer и вспомогательная работа с БД. -->
<!-- repo-description-en: Learning-oriented C#/.NET Framework 4.8 sample collection with console helpers, WinForms/WPF windows and controls, WebForms examples, Excel/CSV parsing, logging, text analysis, and database utility code. -->
<!-- repo-metadata:end -->

## Описание

Учебный набор базовых C#/.NET Framework 4.8 заготовок: консольные утилиты, WinForms/WPF окна и контролы, WebForms-примеры, Excel/CSV parser, logger, text analyzer и вспомогательная работа с БД.

Цель репозитория - хранить небольшие переиспользуемые классы, контролы и примеры, которые можно быстро брать для учебных задач, лабораторных работ и мелких прикладных проектов.

## Description

Learning-oriented C#/.NET Framework 4.8 sample collection with console helpers, WinForms/WPF windows and controls, WebForms examples, Excel/CSV parsing, logging, text analysis, and database utility code.

The repository is intended as a compact toolbox of reusable classes, controls, and examples for coursework, labs, and small applied projects.

## Состав

- `Console` - базовые консольные ввод/вывод helpers.
- `Logger` - простая библиотека сообщений с табличным представлением и флагом изменений.
- `TextAnalyzer` - подсчет слов, нормализация словоформ и табличный вывод результатов.
- `Excel Reader` - чтение CSV/XLSX в объектную модель и SQL script helpers.
- `Custom DB` - заготовки для Entity Framework 6 и строк подключения.
- `Custom Controls WF` / `Custom Controls WPF` - набор учебных WinForms/WPF контролов.
- `Windows WF`, `Windows WPF`, `Windows ASP.NET` - примеры оконных и WebForms-приложений.
- `Base Libraries.Tests` и legacy test projects - тесты для базовых библиотек, контролов и Excel reader.
- `Legacy/GornerScheme2015` - C#/XAML-приложение 2015 года со схемой Горнера, точным архивом и современным тестируемым ядром.

## Contents

- `Console` - basic console input/output helpers.
- `Logger` - simple message log library with table projection and change tracking.
- `TextAnalyzer` - word counting, word-form normalization, and tabular result output.
- `Excel Reader` - CSV/XLSX parsing into an object model and SQL script helpers.
- `Custom DB` - Entity Framework 6 and connection string helper templates.
- `Custom Controls WF` / `Custom Controls WPF` - educational WinForms/WPF control samples.
- `Windows WF`, `Windows WPF`, `Windows ASP.NET` - WinForms, WPF, and WebForms application examples.
- `Base Libraries.Tests` and legacy test projects - tests for base libraries, controls, and Excel reader.
- `Legacy/GornerScheme2015` - a preserved 2015 C#/XAML Horner-scheme app with a modern tested core.

## Сборка / Build

Основной сценарий рассчитан на последнюю установленную Visual Studio/MSBuild. В текущей рабочей среде используется Visual Studio 18 / MSBuild из:

The primary build path uses the latest installed Visual Studio/MSBuild. In the current environment this is Visual Studio 18 / MSBuild:

```powershell
C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe
```

Полная проверка / full verification:

```powershell
.\scripts\test.ps1
```

Скрипт находит latest Visual Studio через `vswhere`, выполняет `MSBuild /restore` и запускает тестовые сборки по одной.

The script locates the latest Visual Studio through `vswhere`, runs `MSBuild /restore`, and executes test assemblies one by one.

Раздельный запуск тестовых DLL нужен, потому что комбинированный запуск нескольких legacy MSTest DLL в VS 18 может конфликтовать на уровне test adapter discovery.

Running test DLLs separately is intentional: combined execution of several legacy MSTest assemblies can conflict during test adapter discovery in VS 18.

## GitHub

Каноническое имя репозитория после cleanup/rename pass: `csharp-code-samples`.

Canonical repository name after the cleanup/rename pass: `csharp-code-samples`.

Topics: `csharp`, `type-lab`, `learning`, `dotnet`.
