# Амбивалентный Солипсизм — Unity-проект

Гибрид экономической RTS (вид сверху) и стелс-приключения (вид сбоку).
Unity 6000.0.x, URP 2D, PC (Windows/Linux). Интерфейс и контент — русский.

## Быстрый старт
1. Открыть папку проекта в Unity Hub (версия из `ProjectSettings/ProjectVersion.txt`).
2. Дождаться импорта пакетов из `Packages/manifest.json` (URP, 2D, InputSystem, TMP).
3. Меню **Эхо → Слой 1 → Создать данные по умолчанию** — создаст ScriptableObject
   баланса в `Assets/_Project/Data` (ресурсы, здания, дроны, волна, указ, речь, настройки).
4. Меню **Эхо → Слой 1 → Создать сцену стратегии (MVP)** — создаст
   `Assets/_Project/Scenes/L01_Strategy_Revolution.unity` с камерой и `StrategyBootstrap`.
5. Открыть сцену, нажать Play. HUD: ресурсы сверху; строительство — кнопки
   зданий и клик по клетке; указ и речь — кнопки справа; F5 — сохранить, F9 — загрузить.
6. Тесты: Window → General → Test Runner → EditMode → Run All.

Баланс меняется только в ScriptableObject (`Assets/_Project/Data`), без перекомпиляции логики.

## Документы
- `Docs/AUDIT.md` — аудит: что было (ничего), что добавлено, риски среды.
- `Docs/ARCHITECTURE.md` — слои, asmdef, правила зависимостей.
- `Docs/GDD.md` — геймдизайн-документ.
- `Docs/ROADMAP.md` — итерации Слоя 1 и дальнейшие слои.

## Карта модулей
CORE (EventBus/ServiceLocator/Save/Pool) · DATA (ScriptableObject) ·
STRATEGY (экономика/строительство/оборона/указы/речи/паника) ·
STEALTH (игрок/патрули/обнаружение/шум/репутация) ·
META (режимы, петля кризиса) · UI · AUDIO · SURREAL.

STRATEGY и STEALTH не ссылаются друг на друга — только через CORE и META.
