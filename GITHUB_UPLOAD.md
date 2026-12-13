# Загрузка в GitHub: SYJHET_X_UNITY_CORE

Архив: AS_ITER_IMP007_finale.zip

## Шаги загрузки (Mac / zsh, без строк-комментариев)
cd ~
unzip -o ~/Downloads/AS_ITER_IMP007_finale.zip -d ~/SYJHET_X_UNITY_CORE
cd ~/SYJHET_X_UNITY_CORE
git status --short
git add Assets Packages ProjectSettings Docs Tools
git add README_UNITY_PROJECT.md README_IMPORT.md CHANGELOG.md MANIFEST.md BUILD_INFO.json GITHUB_UPLOAD.md
git commit -m "AS_ITER_IMP007: Act III finale choice"
git push origin main

## После загрузки — в Unity
Открыть корень клона в Unity Hub (6000.0.58f2, лучше 6000.0.65f1+),
сцена Assets/_Project/Scenes/L01_Strategy_Revolution.unity, Play.
«Финал» открывается после первого удержанного противоречия (диссонанс 30).

## Проверка перед пушем (выполнена в среде сборки)
74 C#-файла: скобки OK; asmdef/JSON валидны; 181 GUID, висячих ссылок нет;
изоляция слоёв чиста; 30 EditMode-тестов. Компиляция в Unity не проверялась
(нет Editor в среде) — пришлите первый лог компиляции.
