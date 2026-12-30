# OSiO_labs

Монорепозиторий с лабораторными работами по дисциплине ОСиО (Windows Forms, C#).

## Состав репозитория

| Каталог | Решение | Проекты | Платформа |
| --- | --- | --- | --- |
| `OSiO_3` | `OSiO_3/OSiO_3.sln` | `1`, `2`, `3`, `KeyboardTrainer`, `MazeSolver` | .NET 8 |
| `OSiO_4` | `OSiO_4/OSiO_4.sln` | `Clipboard`, `FileOps`, `Memory` | .NET 8 |
| `OSiO_5` | `OSiO_5/OSiO_5.sln` | `1`, `2`, `3`, `4` | .NET 8 |
| `OSiO_6` | `OSiO_6/OSiO_6.sln` | `OSiO_6` | .NET 8 |
| `OSiO_7` | `OSiO_7/OSiO_7.sln` | `OSiO_7` | .NET 8 |
| `OSiO_8` | `OSiO_8/OSiO_8.sln` | `OSiO_8` | .NET 8 |
| `OSiO_9` | `OSiO_9/OSiO_9.sln` | `OSiO_9` | .NET 9 |
| `OSiO_11` | `OSiO_11/PE11.sln` | `PE11` — анализатор PE-файлов | .NET Framework 4.8 |

## Сборка

Требования: Windows, .NET SDK 8 и 9, .NET Framework 4.8 Developer Pack для `OSiO_11`.
Все решения можно открыть в Visual Studio 2022.

Проекты на .NET 8 и .NET 9:

```powershell
dotnet build OSiO_3/OSiO_3.sln -c Release
dotnet build OSiO_4/OSiO_4.sln -c Release
dotnet build OSiO_5/OSiO_5.sln -c Release
dotnet build OSiO_6/OSiO_6.sln -c Release
dotnet build OSiO_7/OSiO_7.sln -c Release
dotnet build OSiO_8/OSiO_8.sln -c Release
dotnet build OSiO_9/OSiO_9.sln -c Release
```

`OSiO_11` (через MSBuild из Visual Studio Developer Command Prompt):

```powershell
msbuild OSiO_11/PE11.sln /p:Configuration=Release
```

Готовый файл появится в `OSiO_11/bin/Release/PE11.exe`. Описание работы программы и проверки — в `OSiO_11/README.txt`.

## Соглашения

- Результаты сборки (`bin`, `obj`), кэш Visual Studio (`.vs`) и пользовательские файлы (`*.user`) исключены через `.gitignore`.
- Текстовые файлы нормализуются через `.gitattributes`, изображения считаются бинарными.
