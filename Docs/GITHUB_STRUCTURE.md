# Структура GitHub-репозитория SYJHET_X_UNITY_CORE

Вердикт аудита (2026-12-13): каркас репозитория хороший (.gitignore уже
Unity-совместим, есть архитектурный скелет 00–07), но Unity-проекта в нём
нет: 32 файла документации, 0 строк кода, технический профиль не утверждён.

## Принятое улучшение структуры (минимальное, без разрушения каркаса)
- Корень репозитория = корень Unity-проекта: добавлены Assets/, Packages/,
  ProjectSettings/. Клон репозитория открывается в Unity Hub напрямую —
  это и есть «загрузка в Unity» после разработки на GitHub.
- Папки 00_ARCHITECTURE … 07_UNITY_EXPORT НЕ трогаем: это документационный
  слой владельца. Код в 01_CORE/02_GAMEPLAY не переносим — это сломало бы
  asmdef-граф, GUID сцены и утверждённую слоистую архитектуру.
- .gitignore репозитория уже игнорирует Library/, Temp/, Builds/, obj/ —
  локальные стейджи архивов в git не попадут. Свой .gitignore не добавляем.

## Соответствие модулей репозитория и слоёв проекта
| Репозиторий | Проект (asmdef) |
|---|---|
| 01_CORE (EventSystem, SaveSystem) | AmbivalentSolipsism.Core (EventBus, SaveService) |
| 02_GAMEPLAY (Economy и др.) | AmbivalentSolipsism.Strategy + .Reforms |
| 03_STORY | AmbivalentSolipsism.Meta + Data (миссии, речи) |
| 04_AI | AmbivalentSolipsism.Stealth (патрули) + Strategy Defense |
| 05_DATA | AmbivalentSolipsism.Data (ScriptableObject) |
| 06_TESTS | AmbivalentSolipsism.Tests (21 EditMode-тест) |
| 07_UNITY_EXPORT | Итерационные ZIP (AS_ITER_*) + этот документ |

## Технический профиль (закрывает «Этап 0» их роадмапа)
Unity 6 LTS 6000.0.58f2 (рекомендуется 6000.0.65f1+), URP 17 (2D Renderer),
новый Input System, Cinemachine, Addressables, 2D Tilemap, UI — uGUI.
Предложить владельцу отметить эти пункты в 00_ARCHITECTURE/DEVELOPMENT_ROADMAP.md.
