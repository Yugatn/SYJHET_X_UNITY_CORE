# Загрузка в GitHub: SYJHET_X_UNITY_CORE

## Что внутри архива
Assets/, Packages/, ProjectSettings/ — Unity-проект (корень = корень репозитория).
Docs/, Tools/ — документация и генератор контента. README_UNITY_PROJECT.md —
быстрый старт проекта (README.md репозитория не перезаписываем).

## Шаги загрузки
1. git clone https://github.com/Yugatn/SYJHET_X_UNITY_CORE.git
2. Распаковать этот архив в корень клона (там, где 00_ARCHITECTURE/).
   Существующие папки 00–07 не трогаются и не перезаписываются.
3. git add Assets Packages ProjectSettings Docs Tools README_UNITY_PROJECT.md
   git add README_IMPORT.md CHANGELOG.md MANIFEST.md BUILD_INFO.json GITHUB_UPLOAD.md
4. git commit -m "AS_ITER_IMP002: Unity project overlay (Ambivalent Solipsism, layers 1-3 + Reforms + IMP-001/002)"
5. git push

## После загрузки — в Unity
Открыть корень клона в Unity Hub (6000.0.58f2+, лучше 6000.0.65f1+),
открыть Assets/_Project/Scenes/L01_Strategy_Revolution.unity, Play.
Library/ сгенерируется локально и в git не попадёт (.gitignore уже настроен).

## Проверка перед пушем (выполнена в среде сборки)
57 C#-файлов: скобки OK; asmdef/JSON валидны; 146 GUID, дублей и висячих
ссылок нет; изоляция слоёв чиста; 21 тест. Компиляция в Unity не проверялась
(нет Editor в среде) — первый пуш должен сопровождаться локальным открытием.
