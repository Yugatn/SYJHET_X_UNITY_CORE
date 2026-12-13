# Архитектура — «Амбивалентный Солипсизм»

## Слои и asmdef

| asmdef | Папка | Зависит от | Назначение |
|---|---|---|---|
| `AmbivalentSolipsism.Core` | Assets/_Project/Core | — | EventBus, ServiceLocator, контракты, Save, Pool, SceneLoader, DissonanceMath |
| `AmbivalentSolipsism.Data` | Assets/_Project/Data | Core | ScriptableObject-данные, каталог, настройки баланса |
| `AmbivalentSolipsism.Strategy` | Assets/_Project/Strategy | Core, Data | Экономика, строительство, оборона, указы, речи, паника |
| `AmbivalentSolipsism.Reforms` | Assets/_Project/Reforms | Core, Data | Древо реформ, противоречия, когнитивный диссонанс |
| `AmbivalentSolipsism.Stealth` | Assets/_Project/Stealth | Core, Data | Игрок, патрули, обнаружение, шум, драка, репутация |
| `AmbivalentSolipsism.Meta` | Assets/_Project/Meta | Core, Data | Режимы игры, петля кризиса, прогрессия |
| `AmbivalentSolipsism.UI` | Assets/_Project/UI | Core, Data | HUD и панели; только подписка на события и вызовы интерфейсов |
| `AmbivalentSolipsism.Audio` | Assets/_Project/Audio | Core | Звук по событиям EventBus |
| `AmbivalentSolipsism.Surreal` | Assets/_Project/Surreal | Core, Data, URP | Аномалии, пост-эффекты |
| `AmbivalentSolipsism.Editor` | Assets/_Project/Editor | Core, Data, Strategy, Reforms, UI, Audio, URP | Генератор данных/сцен (только редактор) |
| `AmbivalentSolipsism.Tests` | Assets/_Project/Tests/EditMode | Core, Data, Strategy, Stealth, Reforms | NUnit EditMode-тесты |

## Правила зависимостей

- STRATEGY и STEALTH не ссылаются друг на друга. Связь — только META + EventBus.
- REFORMS не ссылается на STRATEGY/STEALTH. Общение — через контракты CORE
  (`IReformService`, `ICognitiveDissonanceService`) и события EventBus.
  Модуль сам регистрирует сервисы (`ReformModuleInstaller`, объект ReformModule в сцене) —
  модуль можно отключить, просто убрав объект со сцены.
- Контракты живут в CORE и оперируют строками-ID и примитивами, поэтому CORE
  не зависит от DATA. Вектор речи в `TryExplainSpeech` — строка, а не SpeechVector.
- UI не содержит игровой логики: читает сервисы через ServiceLocator,
  реагирует на события EventBus.
- Все числа баланса — в ScriptableObject (`Assets/_Project/Data`). 
- Сохранение — только DTO (`SaveData`, Version 2), JsonUtility.
- События — структуры в `AmbivalentSolipsism.Core.Events`, публикуются через `IEventBus`.

## Поток стратегии (L01)

`StrategyBootstrap` (сцена) → создаёт EventBus и сервисы стратегии →
`ReformModuleInstaller.Start` регистрирует IReformService/ICognitiveDissonanceService →
`Update` тикает экономику/строительство/волны/ПВО/речи/панику/реформы →
сервисы публикуют события → UI и Audio обновляются → SaveService пишет JSON.

Связки реформ без прямых ссылок: множитель производства реформ Bootstrap
выставляет в EconomyService/RecipeService каждый кадр; диссонанс выше порога
из ReformSettingsSO добавляет панику; речь после успеха вызывает
`IReformService.TryExplainSpeech(vector)`.

## Расширение слоями

Новый модуль = новый сервис за интерфейсом CORE + данные в DATA + подписка UI.
Отключение модуля = не регистрировать сервис; потребители обязаны
проверять `ServiceLocator.TryGet`.
