# Green Hell VR — Русский перевод / Russian Translation

> BepInEx 5 (Mono) плагин для полного русского перевода текста **Green Hell VR** (Steam PCVR).

---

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
      GreenHellVR_RU.json      # RU-локализация (key → text)
    plugins/
      GreenHellVR_RU.dll       # Мод
winhttp.dll                  # Прокси-загрузчик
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

- Переводится только игровой текст, извлекаемый через `TranslationAsset` (видео/озвучка и некоторые UI-элементы не переводятся).
- Это машинный перевод с ручной правкой; возможны неточности — сообщайте в Issues.

---

## Буду рад, если вы подпишетесь на мой [Телеграм канал](https://t.me/pnsnsrl)
