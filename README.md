# Green Hell VR — Русский перевод / Russian Translation

> BepInEx 5 (Mono) плагин для полного русского перевода текста **Green Hell VR** (Steam PCVR).

> BepInEx 5 (Mono) plugin that provides a full Russian text translation for **Green Hell VR** (Steam PCVR).

**Автор / Author:** PnsNsrl  
**Репозиторий / Repo:** https://github.com/PnsNsrl/Green-Hell-VR-Rus

---

## 🇷🇺 Русский

### Что это

Плагин перехватывает `TranslationAsset.GetTranslation` (Harmony postfix) и подменяет текст по ключу из JSON-файла. Если ключа нет или значение пустое — игра показывает оригинальный текст.

- Переведено: **2097** строк локализации (интерфейс, диалоги, заметки, предметы, туториалы).
- Основа: машинный перевод + ручная редактура (род персонажей, термины Green Hell, восстановление повреждённых записок).
- Видео не переводятся.

### Требования

- Green Hell VR (Steam PCVR)
- Unity 2022.3.62f3 (Mono)
- Уже установленный **BepInEx 5 (Mono)**

### Установка

1. Скачайте архив из [Releases](https://github.com/PnsNsrl/Green-Hell-VR-Rus/releases).
2. Распакуйте папку `BepInEx` из архива в корень игры (поверх уже установленного BepInEx 5).
3. Запустите игру.

Путь к игре (Steam):  
`C:\Program Files (x86)\Steam\steamapps\common\Green Hell VR`

В итоге должны лежать:
- `Green Hell VR\BepInEx\plugins\GreenHellVR_RU.dll`
- `Green Hell VR\BepInEx\config\GreenHellVR_RU.json`

### Состав релиза

```text
BepInEx/
  config/
    GreenHellVR_RU.json      # RU-локализация (key -> text)
  plugins/
    GreenHellVR_RU.dll       # Плагин-патч
src/
  GreenHellVR_RU/            # Исходники плагина
README.md
RELEASE.md
```

### Как это работает

- Плагин загружает плоский JSON `key -> translated string` из `BepInEx/config/GreenHellVR_RU.json`.
- Через Harmony делается postfix-патч `TranslationAsset.GetTranslation`.
- Непереведённые/пустые ключи не заменяются (fallback на оригинал).
- Ключи, которых нет в JSON, записываются в `BepInEx/config/GreenHellVR_RU.missing.txt` (для отладки).

### Сборка из исходников

Требования: .NET SDK / MSBuild, установленная игра с BepInEx 5.

```bash
dotnet build src/GreenHellVR_RU/GreenHellVR_RU.csproj -c Release
```

Путь к игре задаётся в `.csproj` свойством `GameDir` (по умолчанию Steam-путь). При необходимости переопределите:

```bash
dotnet build src/GreenHellVR_RU/GreenHellVR_RU.csproj -c Release -p:GameDir="D:\Games\Green Hell VR"
```

### Известные ограничения

- Переводится только игровой текст, извлекаемый через `TranslationAsset` (видео/озвучка не переводятся).
- Это машинный перевод с ручной правкой; возможны неточности — сообщайте в Issues.

---

## 🇬🇧 English

### What it is

The plugin hooks `TranslationAsset.GetTranslation` (Harmony postfix) and replaces text by key using a JSON file. Missing or empty keys fall back to the original game text.

- Translated: **2097** localization entries (UI, dialogues, notes, items, tutorials).
- Base: machine translation + manual editing (character gender, Green Hell terminology, restored damaged notes).
- Videos are not translated.

### Requirements

- Green Hell VR (Steam PCVR)
- Unity 2022.3.62f3 (Mono)
- **BepInEx 5 (Mono)** already installed

### Installation

1. Download the archive from [Releases](https://github.com/PnsNsrl/Green-Hell-VR-Rus/releases).
2. Extract the `BepInEx` folder into the game root (over your existing BepInEx 5 installation).
3. Launch the game.

Steam game path:  
`C:\Program Files (x86)\Steam\steamapps\common\Green Hell VR`

Expected files:
- `Green Hell VR\BepInEx\plugins\GreenHellVR_RU.dll`
- `Green Hell VR\BepInEx\config\GreenHellVR_RU.json`

### Build from source

```bash
dotnet build src/GreenHellVR_RU/GreenHellVR_RU.csproj -c Release -p:GameDir="D:\Games\Green Hell VR"
```

### Notes

- Only text returned by `TranslationAsset` is translated (videos/voice are not).
- Translation is machine-made with manual fixes; reports are welcome in Issues.

---

## Лицензия / License

MIT © PnsNsrl
