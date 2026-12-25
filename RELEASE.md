# 🚀 Green Hell VR Rus v1.0.0

Первый публичный релиз русского текстового перевода для **Green Hell VR** (Steam PCVR).

First public release of the Russian text translation for **Green Hell VR** (Steam PCVR).

**Дата / Date:** 2026-04-10  
**Автор / Author:** PnsNsrl

---

## 🇷🇺 Что входит

- Полный русский перевод текста игры: **2097** строк (UI, диалоги, субтитры, заметки/лор, предметы, рецепты, туториалы).
- BepInEx 5 (Mono) плагин с Harmony-патчем `TranslationAsset.GetTranslation` — без переупаковки игровых ассетов.
- Конфиг перевода: `BepInEx/config/GreenHellVR_RU.json` (плоский `key -> text`, fallback на оригинал для пустых/отсутствующих ключей).

## ✍️ Ручная редактура

- Исправлен род реплик/обращений: Джейк (муж.), Миа (жен.), корректные обращения по контексту.
- Унифицирована терминология Green Hell: ябахуака/вараха, аяуаска, Млечник голубой, молинерия, хоста, маниока, пекари, кайман-альбинос и др.
- Исправлены UI/радио формулировки (рация «Приём», «Диспетчерская вышка Манауса», «Блокнот/Записи», «Сохранить игру» и т.п.).
- Восстановлены повреждённые/обрезанные записи и служебные тексты (заметки/документы, список груза, рецепты, описания сложности и др.).

## ⚠️ Ограничения

- Видео и озвучка не переводятся.
- Перевод машинный с ручными правками; возможны точечные неточности.

## 📦 Файлы релиза

| Файл | Назначение |
|---|---|
| `BepInEx/plugins/GreenHellVR_RU.dll` | Плагин |
| `BepInEx/config/GreenHellVR_RU.json` | Русский перевод (2097 ключей) |
| `src/GreenHellVR_RU/` | Исходники |

---

## 🇬🇧 What's included

- Full Russian text translation: **2097** entries (UI, dialogues, subtitles, notes/lore, items, recipes, tutorials).
- BepInEx 5 (Mono) plugin using a Harmony patch on `TranslationAsset.GetTranslation` (no game asset repacking).
- Translation config: `BepInEx/config/GreenHellVR_RU.json` (flat `key -> text`, original fallback for missing/empty keys).

## Notes

- Manual pass: character gender, Green Hell terminology, radio/UI wording, restored damaged/truncated entries.
- Videos/voice are not translated.
- Machine translation with manual fixes; minor issues may remain.
