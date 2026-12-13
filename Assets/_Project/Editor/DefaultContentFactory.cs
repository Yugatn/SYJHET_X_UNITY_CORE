#if UNITY_EDITOR
using System.Collections.Generic;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Strategy;
using AmbivalentSolipsism.Reforms;
using AmbivalentSolipsism.Surreal;
using AmbivalentSolipsism.Meta;
using AmbivalentSolipsism.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AmbivalentSolipsism.EditorTools
{
    // Генератор стартового контента Слоя 1. Все числа баланса живут здесь
    // один раз — при создании ScriptableObject-ассетов; дальше баланс
    // правится в инспекторе без перекомпиляции.
    public static class DefaultContentFactory
    {
        private const string Root = "Assets/_Project/Data";

        [MenuItem("Амбивалентный Солипсизм/Слой 1/Создать данные по умолчанию")]
        public static void CreateDefaultData()
        {
            EnsureFolder(Root + "/Resources");
            EnsureFolder(Root + "/Buildings");
            EnsureFolder(Root + "/Drones");
            EnsureFolder(Root + "/Waves");
            EnsureFolder(Root + "/Decrees");
            EnsureFolder(Root + "/Speeches");
            EnsureFolder(Root + "/Recipes");
            EnsureFolder(Root + "/Settings");
            EnsureFolder(Root + "/Reforms");

            ResourceDataSO metal = CreateResource("metal", "Металл", 120f, 0f, new Color(0.6f, 0.6f, 0.65f));
            ResourceDataSO food = CreateResource("food", "Еда", 60f, 0f, new Color(0.9f, 0.7f, 0.3f));
            ResourceDataSO energy = CreateResource("energy", "Энергия", 50f, 0f, new Color(0.4f, 0.8f, 0.9f));
            ResourceDataSO word = CreateResource("word", "Слово", 20f, 0f, new Color(0.9f, 0.4f, 0.6f));
            ResourceDataSO echo = CreateResource("echo", "Эхо", 0f, 0f, new Color(0.6f, 0.3f, 0.9f));

            EconomySettingsSO economy = CreateAsset<EconomySettingsSO>(Root + "/Settings/EconomySettings.asset");
            StealthSettingsSO stealth = CreateAsset<StealthSettingsSO>(Root + "/Settings/StealthSettings.asset");

            BuildingDataSO hq = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_HQ.asset");
            hq.Id = "hq"; hq.DisplayName = "Штаб"; hq.IsHeadquarters = true;
            hq.MaxHealth = 200f; hq.GridSize = new Vector2Int(2, 2); hq.Color = new Color(0.9f, 0.85f, 0.5f);
            EditorUtility.SetDirty(hq);

            BuildingDataSO gather = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_GatheringCenter.asset");
            gather.Id = "gathering_center"; gather.DisplayName = "Центр Сбора";
            gather.BuildSeconds = 4f; gather.ProductionIntervalSeconds = 5f;
            gather.Costs = new List<ResourceAmount> { Amt(metal, 20f) };
            gather.Production = new List<ResourceAmount> { Amt(metal, 10f) };
            gather.Color = new Color(0.5f, 0.7f, 0.9f);
            EditorUtility.SetDirty(gather);

            BuildingDataSO bakery = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_Bakery.asset");
            bakery.Id = "bakery"; bakery.DisplayName = "Пекарня";
            bakery.BuildSeconds = 5f; bakery.ProductionIntervalSeconds = 6f;
            bakery.Costs = new List<ResourceAmount> { Amt(metal, 25f) };
            bakery.Production = new List<ResourceAmount> { Amt(food, 8f) };
            bakery.Color = new Color(0.95f, 0.75f, 0.4f);
            EditorUtility.SetDirty(bakery);

            BuildingDataSO workshop = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_Workshop.asset");
            workshop.Id = "workshop"; workshop.DisplayName = "Мастерская";
            workshop.BuildSeconds = 6f; workshop.ProductionIntervalSeconds = 8f;
            workshop.Costs = new List<ResourceAmount> { Amt(metal, 35f), Amt(energy, 10f) };
            workshop.Production = new List<ResourceAmount> { Amt(energy, 6f) };
            workshop.Color = new Color(0.6f, 0.9f, 0.6f);
            EditorUtility.SetDirty(workshop);

            BuildingDataSO pvo = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_AirDefense.asset");
            pvo.Id = "air_defense"; pvo.DisplayName = "ПВО";
            pvo.BuildSeconds = 5f; pvo.IsAirDefense = true;
            pvo.AttackRange = 6f; pvo.AttackDamage = 25f; pvo.AttackIntervalSeconds = 0.8f;
            pvo.Costs = new List<ResourceAmount> { Amt(metal, 40f), Amt(energy, 10f) };
            pvo.Color = new Color(0.9f, 0.45f, 0.45f);
            EditorUtility.SetDirty(pvo);

            DroneDataSO scout = CreateAsset<DroneDataSO>(Root + "/Drones/Drone_Scout.asset");
            scout.Id = "scout_drone"; scout.DisplayName = "Дрон-разведчик";
            scout.MaxHealth = 30f; scout.Speed = 1.4f; scout.DamageToHQ = 10f;
            scout.Reward = new List<ResourceAmount> { Amt(metal, 5f) };
            scout.Color = new Color(0.9f, 0.3f, 0.3f);
            EditorUtility.SetDirty(scout);

            DroneDataSO kamikaze = CreateAsset<DroneDataSO>(Root + "/Drones/Drone_Kamikaze.asset");
            kamikaze.Id = "kamikaze_drone"; kamikaze.DisplayName = "Дрон-камикадзе";
            kamikaze.MaxHealth = 20f; kamikaze.Speed = 2.2f; kamikaze.DamageToHQ = 25f;
            kamikaze.Reward = new List<ResourceAmount> { Amt(metal, 8f) };
            kamikaze.Color = new Color(1f, 0.45f, 0.2f);
            EditorUtility.SetDirty(kamikaze);


            DroneDataSO flame = CreateAsset<DroneDataSO>(Root + "/Drones/Drone_Flame.asset");
            flame.Id = "flame_drone"; flame.DisplayName = "Дрон огнемётный"; flame.Kind = DroneKind.Flame;
            flame.MaxHealth = 60f; flame.Speed = 1f; flame.DamageToHQ = 15f;
            flame.BurnDps = 4f; flame.BurnDurationSeconds = 8f; flame.BuildingDamage = 10f;
            flame.Reward = new List<ResourceAmount> { Amt(metal, 10f) };
            flame.Color = new Color(1f, 0.6f, 0.15f);
            EditorUtility.SetDirty(flame);

            DroneDataSO skrebni = CreateAsset<DroneDataSO>(Root + "/Drones/Drone_Skrebni.asset");
            skrebni.Id = "skrebni_drone"; skrebni.DisplayName = "Скребень"; skrebni.Kind = DroneKind.Skrebni;
            skrebni.MaxHealth = 120f; skrebni.Speed = 0.9f; skrebni.DamageToHQ = 30f;
            skrebni.DamageResistance = 0.5f;
            skrebni.Reward = new List<ResourceAmount> { Amt(metal, 15f) };
            skrebni.Color = new Color(0.75f, 0.3f, 0.85f);
            EditorUtility.SetDirty(skrebni);

            scout.Kind = DroneKind.Scout; EditorUtility.SetDirty(scout);
            kamikaze.Kind = DroneKind.Kamikaze; kamikaze.BuildingDamage = 15f; EditorUtility.SetDirty(kamikaze);

            WaveDataSO wave = CreateAsset<WaveDataSO>(Root + "/Waves/Wave_1.asset");
            wave.WaveNumber = 1; wave.DelayBeforeWaveSeconds = 20f;
            wave.Entries = new List<WaveEntry>
            {
                new WaveEntry { Drone = scout, Count = 4, SpawnIntervalSeconds = 3f },
                new WaveEntry { Drone = kamikaze, Count = 3, SpawnIntervalSeconds = 4f },
                new WaveEntry { Drone = flame, Count = 2, SpawnIntervalSeconds = 5f },
                new WaveEntry { Drone = skrebni, Count = 1, SpawnIntervalSeconds = 6f }
            };
            EditorUtility.SetDirty(wave);

            DecreeDataSO market = CreateAsset<DecreeDataSO>(Root + "/Decrees/Decree_FreeMarket.asset");
            market.Id = "free_market"; market.DisplayName = "Свободный рынок";
            market.CostWord = 10f; market.DurationSeconds = 120f;
            market.ExclusiveGroup = "economy"; market.ProductionMultiplier = 1.25f;
            EditorUtility.SetDirty(market);

            DecreeDataSO waste = CreateAsset<DecreeDataSO>(Root + "/Decrees/Decree_WasteSorting.asset");
            waste.Id = "waste_sorting_media"; waste.DisplayName = "Раздельный сбор мусора + реформа СМИ";
            waste.Description = "По всем источникам информации запускается Product Placement раздельного выброса мусора.";
            waste.CostWord = 15f; waste.DurationSeconds = 180f;
            waste.ExclusiveGroup = "social"; waste.ProductionMultiplier = 1f;
            waste.EcologyDelta = 10f; waste.PanicDelta = -5f; waste.LoyaltyDelta = 5f;
            waste.HasMediaPlacement = true;
            waste.MediaPlacementNote = "Product Placement: раздельный выброс мусора во всех медиа.";
            waste.RiskEventId = "waste_sabotage";
            EditorUtility.SetDirty(waste);

            SpeechDataSO hope = CreateAsset<SpeechDataSO>(Root + "/Speeches/Speech_Hope.asset");
            hope.Id = "hope"; hope.DisplayName = "Надежда"; hope.Vector = SpeechVector.Hope;
            hope.WordGain = 15f; hope.PanicDelta = -10f; hope.CooldownSeconds = 30f; hope.BurnoutGain = 15f;
            EditorUtility.SetDirty(hope);


            // --- Слой 2: ресурсы и цепочки ---
            ResourceDataSO oil = CreateResource("oil", "Нефть", 50f, 0f, new Color(0.25f, 0.25f, 0.3f));
            ResourceDataSO grain = CreateResource("grain", "Зерно", 30f, 0f, new Color(0.85f, 0.75f, 0.4f));
            ResourceDataSO flour = CreateResource("flour", "Мука", 0f, 0f, new Color(0.95f, 0.9f, 0.8f));
            ResourceDataSO parts = CreateResource("parts", "Детали", 0f, 0f, new Color(0.7f, 0.7f, 0.75f));
            ResourceDataSO plastic = CreateResource("plastic", "Пластик", 0f, 0f, new Color(0.4f, 0.75f, 0.85f));

            RecipeDataSO recipeFlour = CreateAsset<RecipeDataSO>(Root + "/Recipes/Recipe_Flour.asset");
            recipeFlour.Id = "flour"; recipeFlour.DisplayName = "Мука"; recipeFlour.DurationSeconds = 6f;
            recipeFlour.Inputs = new List<ResourceAmount> { Amt(grain, 5f) };
            recipeFlour.Outputs = new List<ResourceAmount> { Amt(flour, 5f) };
            EditorUtility.SetDirty(recipeFlour);

            RecipeDataSO recipeBread = CreateAsset<RecipeDataSO>(Root + "/Recipes/Recipe_Bread.asset");
            recipeBread.Id = "bread"; recipeBread.DisplayName = "Хлеб"; recipeBread.DurationSeconds = 6f;
            recipeBread.Inputs = new List<ResourceAmount> { Amt(flour, 4f) };
            recipeBread.Outputs = new List<ResourceAmount> { Amt(food, 8f) };
            EditorUtility.SetDirty(recipeBread);

            RecipeDataSO recipeParts = CreateAsset<RecipeDataSO>(Root + "/Recipes/Recipe_Parts.asset");
            recipeParts.Id = "parts"; recipeParts.DisplayName = "Детали"; recipeParts.DurationSeconds = 8f;
            recipeParts.Inputs = new List<ResourceAmount> { Amt(metal, 8f) };
            recipeParts.Outputs = new List<ResourceAmount> { Amt(parts, 4f) };
            EditorUtility.SetDirty(recipeParts);

            RecipeDataSO recipePlastic = CreateAsset<RecipeDataSO>(Root + "/Recipes/Recipe_Plastic.asset");
            recipePlastic.Id = "plastic"; recipePlastic.DisplayName = "Пластик"; recipePlastic.DurationSeconds = 8f;
            recipePlastic.Inputs = new List<ResourceAmount> { Amt(oil, 6f) };
            recipePlastic.Outputs = new List<ResourceAmount> { Amt(plastic, 4f) };
            EditorUtility.SetDirty(recipePlastic);

            bakery.Recipe = recipeBread;
            bakery.Production = new List<ResourceAmount>();
            EditorUtility.SetDirty(bakery);
            workshop.Recipe = recipeParts;
            workshop.Production = new List<ResourceAmount>();
            EditorUtility.SetDirty(workshop);

            BuildingDataSO farm = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_Farm.asset");
            farm.Id = "farm"; farm.DisplayName = "Ферма"; farm.BuildSeconds = 4f; farm.ProductionIntervalSeconds = 6f;
            farm.Costs = new List<ResourceAmount> { Amt(metal, 20f) };
            farm.Production = new List<ResourceAmount> { Amt(grain, 6f) };
            farm.Color = new Color(0.55f, 0.85f, 0.45f);
            EditorUtility.SetDirty(farm);

            BuildingDataSO mill = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_Mill.asset");
            mill.Id = "mill"; mill.DisplayName = "Мельница"; mill.BuildSeconds = 5f; mill.Recipe = recipeFlour;
            mill.Costs = new List<ResourceAmount> { Amt(metal, 30f) };
            mill.Color = new Color(0.85f, 0.8f, 0.6f);
            EditorUtility.SetDirty(mill);

            BuildingDataSO generator = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_Generator.asset");
            generator.Id = "generator"; generator.DisplayName = "Генератор"; generator.BuildSeconds = 5f; generator.ProductionIntervalSeconds = 8f;
            generator.Costs = new List<ResourceAmount> { Amt(metal, 30f) };
            generator.Production = new List<ResourceAmount> { Amt(energy, 6f) };
            generator.Consumption = new List<ResourceAmount> { Amt(metal, 2f) };
            generator.Color = new Color(0.95f, 0.85f, 0.35f);
            EditorUtility.SetDirty(generator);

            BuildingDataSO oilWell = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_OilWell.asset");
            oilWell.Id = "oil_well"; oilWell.DisplayName = "Нефтевышка"; oilWell.BuildSeconds = 6f; oilWell.ProductionIntervalSeconds = 7f;
            oilWell.Costs = new List<ResourceAmount> { Amt(metal, 35f) };
            oilWell.Production = new List<ResourceAmount> { Amt(oil, 5f) };
            oilWell.Color = new Color(0.35f, 0.35f, 0.4f);
            EditorUtility.SetDirty(oilWell);

            BuildingDataSO plasticPlant = CreateAsset<BuildingDataSO>(Root + "/Buildings/Building_PlasticPlant.asset");
            plasticPlant.Id = "plastic_plant"; plasticPlant.DisplayName = "Цех пластика"; plasticPlant.BuildSeconds = 6f; plasticPlant.Recipe = recipePlastic;
            plasticPlant.Costs = new List<ResourceAmount> { Amt(metal, 40f), Amt(energy, 10f) };
            plasticPlant.Color = new Color(0.4f, 0.75f, 0.85f);
            EditorUtility.SetDirty(plasticPlant);

            DecreeDataSO subsidies = CreateAsset<DecreeDataSO>(Root + "/Decrees/Decree_Subsidies.asset");
            subsidies.Id = "subsidies_housing"; subsidies.DisplayName = "Субсидии на ЖКУ";
            subsidies.CostWord = 8f; subsidies.DurationSeconds = 180f;
            subsidies.ExclusiveGroup = "social"; subsidies.ProductionMultiplier = 0.95f;
            subsidies.PanicDelta = -8f; subsidies.DelayedPanicPerMinute = -0.5f;
            EditorUtility.SetDirty(subsidies);

            waste.DelayedEcologyPerMinute = 10f; waste.DelayedPanicPerMinute = -1f;
            EditorUtility.SetDirty(waste);

            // --- Реформы (AS_ITER_001): противоречия, диссонанс, «Слово» ---
            ReformSettingsSO reformSettings = CreateAsset<ReformSettingsSO>(Root + "/Settings/ReformSettings.asset");
            DistortionSettingsSO distortionSettings = CreateAsset<DistortionSettingsSO>(Root + "/Settings/DistortionSettings.asset");
            EditorUtility.SetDirty(distortionSettings);
            EditorUtility.SetDirty(reformSettings);

            SpeechDataSO order = CreateAsset<SpeechDataSO>(Root + "/Speeches/Speech_Order.asset");
            order.Id = "order"; order.DisplayName = "Порядок"; order.Vector = SpeechVector.Order;
            order.WordGain = 10f; order.PanicDelta = -6f; order.CooldownSeconds = 30f; order.BurnoutGain = 15f;
            EditorUtility.SetDirty(order);

            ReformDataSO central = CreateAsset<ReformDataSO>(Root + "/Reforms/Reform_Centralization.asset");
            ReformDataSO liberal = CreateAsset<ReformDataSO>(Root + "/Reforms/Reform_Liberalization.asset");
            ReformDataSO wordInstitute = CreateAsset<ReformDataSO>(Root + "/Reforms/Reform_WordInstitute.asset");
            central.Id = "reform_centralization"; central.DisplayName = "Жесткая централизация";
            central.Branch = ReformBranch.Political; central.CostWord = 10f; central.EnactmentSeconds = 20f;
            central.ProductionMultiplier = 1.15f; central.DissonanceOnContradiction = 30f;
            central.ExplanationVector = SpeechVector.Order; central.Philosophy = PhilosophyLine.Order; central.Explainability = 30f; central.Contradicts = new List<ReformDataSO> { liberal };
            central.ExplanationLines = new List<string> { "Порядок это не клетка. Это позвоночник, на котором держится страна.", "Свобода без позвоночника расползается. Сначала встать." };
            liberal.Id = "reform_liberalization"; liberal.DisplayName = "Либерализация";
            liberal.Branch = ReformBranch.Political; liberal.CostWord = 10f; liberal.EnactmentSeconds = 20f;
            liberal.ProductionMultiplier = 1.05f; liberal.DissonanceOnContradiction = 30f;
            liberal.ExplanationVector = SpeechVector.Hope; liberal.Philosophy = PhilosophyLine.Hope; liberal.Explainability = 30f; liberal.Contradicts = new List<ReformDataSO> { central };
            liberal.ExplanationLines = new List<string> { "Мы держим страну одной рукой, чтобы второй она могла дышать.", "Надежда это когда приказ оставляет место человеку." };
            wordInstitute.Id = "reform_word_institute"; wordInstitute.DisplayName = "Институт Слова";
            wordInstitute.Branch = ReformBranch.Ideological; wordInstitute.CostWord = 15f; wordInstitute.EnactmentSeconds = 30f;
            wordInstitute.DissonanceDecayBonusPerMinute = 2f; wordInstitute.Philosophy = PhilosophyLine.Ambivalence; wordInstitute.Explainability = 45f;
            wordInstitute.ExplanationLines = new List<string> { "Противоречие не ошибка. Ошибка это молчание о нём.", "Мы учимся говорить так, чтобы две правды не убивали друг друга." };
            EditorUtility.SetDirty(central); EditorUtility.SetDirty(liberal); EditorUtility.SetDirty(wordInstitute);
            hope.ExplainsReforms = new List<ReformDataSO> { liberal }; EditorUtility.SetDirty(hope);
            order.ExplainsReforms = new List<ReformDataSO> { central }; EditorUtility.SetDirty(order);
            SpeechDataSO ambivalent = CreateAsset<SpeechDataSO>(Root + "/Speeches/Speech_Ambivalent.asset");
            ambivalent.Id = "ambivalent"; ambivalent.DisplayName = "Амбивалентное обращение";
            ambivalent.IsAmbivalent = true; ambivalent.SecondaryVector = SpeechVector.Order;
            ambivalent.WordGain = 12f; ambivalent.PanicDelta = -8f; ambivalent.CooldownSeconds = 45f; ambivalent.BurnoutGain = 25f;
            EditorUtility.SetDirty(ambivalent);

            // --- Фракции-философии (IMP-004) ---
            EnsureFolder(Root + "/Factions");
            FactionSettingsSO factionSettings = CreateAsset<FactionSettingsSO>(Root + "/Settings/FactionSettings.asset");
            EditorUtility.SetDirty(factionSettings);
            FactionDataSO facLoyal = CreateFaction("loyalists", "Лоялисты", 50f, PhilosophyLine.Order, "Порядок через веру в лидера. Одна воля, один голос, одна правда на всех.");
            FactionDataSO facRadical = CreateFaction("radicals", "Радикалы", 35f, PhilosophyLine.Chaos, "Гнев как очищение. Старый мир должен сгореть, чтобы новый мог начаться.");
            FactionDataSO facTechno = CreateFaction("technocrats", "Технократы", 45f, PhilosophyLine.Rational, "Реальность измеряется данными. Что не посчитано, того не существует.");
            FactionDataSO facOld = CreateFaction("oldregime", "Старорежимники", 30f, PhilosophyLine.Order, "Прошлое — единственная истина. Всё новое — лишь порча проверенного.");
            FactionDataSO facStreet = CreateFaction("street", "Улица", 40f, PhilosophyLine.Survival, "Реальность — это то, что можно взять. Остальное — разговоры.");

            GameDataCatalogSO catalog = CreateAsset<GameDataCatalogSO>(Root + "/GameDataCatalog.asset");
            catalog.EconomySettings = economy;
            catalog.StealthSettings = stealth;
            catalog.Resources = new List<ResourceDataSO> { metal, food, energy, word, echo, oil, grain, flour, parts, plastic };
            catalog.Buildings = new List<BuildingDataSO> { hq, gather, bakery, workshop, pvo, farm, mill, generator, oilWell, plasticPlant };
            catalog.Drones = new List<DroneDataSO> { scout, kamikaze, flame, skrebni };
            catalog.Waves = new List<WaveDataSO> { wave };
            catalog.Decrees = new List<DecreeDataSO> { market, waste, subsidies };
            catalog.Recipes = new List<RecipeDataSO> { recipeFlour, recipeBread, recipeParts, recipePlastic };
            catalog.Speeches = new List<SpeechDataSO> { hope, order, ambivalent };
            catalog.ReformSettings = reformSettings;
            catalog.DistortionSettings = distortionSettings;
            catalog.FactionSettings = factionSettings;
            catalog.Factions = new List<FactionDataSO> { facLoyal, facRadical, facTechno, facOld, facStreet };
            EnsureFolder(Root + "/Missions");
            StealthMissionDataSO ulyanovsk = CreateAsset<StealthMissionDataSO>(Root + "/Missions/Mission_UlyanovskMemory.asset");
            ulyanovsk.Id = "ulyanovsk_memory"; ulyanovsk.DisplayName = "Ульяновск: Тени Прошлого";
            ulyanovsk.Target = StealthTarget.Library; ulyanovsk.WordBonus = 20f;
            ulyanovsk.BonusDescription = "Воспоминание добыто в библиотеке. Слово усилено: город услышал себя.";
            EditorUtility.SetDirty(ulyanovsk);
            catalog.StealthMissions = new List<StealthMissionDataSO> { ulyanovsk };

            // --- Финал Акта III (IMP-007) ---
            FinaleSettingsSO finaleSettings = CreateAsset<FinaleSettingsSO>(Root + "/Settings/FinaleSettings.asset");
            finaleSettings.DissonanceThreshold = 30f;
            finaleSettings.CreditsText = "Амбивалентный Солипсизм не отвечает, какая из правд настоящая. Он спрашивает, умеешь ли ты жить, когда настоящих — две.";
            finaleSettings.Choices = new List<FinalChoiceData>
            {
                new FinalChoiceData { Id = "symbiosis", Title = "Симбиоз", Philosophy = PhilosophyLine.Ambivalence,
                    Description = "Признать, что Аномалия — не ошибка мира, а другой взгляд на него. Две реальности учатся жить в одной стране.",
                    Epilogue = "Ты не стал спорить с Аномалией о том, чья реальность настоящая. Вы просто начали сверять карты. Диссонанс не исчез — он стал языком, на котором страна разговаривает с собой.",
                    MinCodexTheses = 3, DissonanceDelta = -20f, WordDelta = 10f, EchoDelta = 5f },
                new FinalChoiceData { Id = "expansion", Title = "Экспансия", Philosophy = PhilosophyLine.Order,
                    Description = "Одна воля, одна правда, одна карта для всех. Противоречия не объясняют — их отменяют приказом и несут дальше.",
                    Epilogue = "Ты выбрал не удерживать две правды, а оставить одну. Стало тише. Стало ровнее. И где-то на краю карты реальность начала гудеть, как перегруженный генератор.",
                    MinWord = 30f, DissonanceDelta = -40f, WordDelta = -20f, EchoDelta = 10f },
                new FinalChoiceData { Id = "isolation", Title = "Изоляция", Philosophy = PhilosophyLine.Survival,
                    Description = "Закрыть границы и перестать сверяться с чужими реальностями. Снаружи останется только то, о чём мы сами решили помнить.",
                    Epilogue = "Ты закрыл страну, как закрывают глаза. Мир снаружи не исчез — ты просто перестал проверять. Внутри одной правды тепло. Внутри одной правды тихо. Внутри одной правды — только ты.",
                    DissonanceDelta = -25f, WordDelta = -10f },
            };
            EditorUtility.SetDirty(finaleSettings);
            catalog.FinaleSettings = finaleSettings;

            // --- Кодекс Амбивалентности (IMP-006) ---
            EnsureFolder(Root + "/Codex");
            catalog.Codex = new List<CodexEntryDataSO>
            {
                CreateCodex("thesis_two_truths", "Две правды", CodexUnlock.OnStart,
                    "Реальность дана мне только через моё восприятие. Но восприятие миллионов — тоже реальность. Я не выбираю между двумя истинами: я удерживаю обе."),
                CreateCodex("thesis_first_reform", "Слово становится делом", CodexUnlock.FirstReform,
                    "Реформа — это не описание мира. Это приказание миру стать другим. И мир слушается — пока страна верит голосу."),
                CreateCodex("thesis_price_of_silence", "Цена молчания", CodexUnlock.FirstContradiction,
                    "Противоречие не разрушает государство. Его разрушает молчание о противоречии. Диссонанс — это счёт за невысказанное."),
                CreateCodex("thesis_explanation", "Объяснение как власть", CodexUnlock.FirstExplanation,
                    "Объяснить — значит удержать две правды в одной рамке. Кто умеет объяснять, тому не нужно выбирать."),
                CreateCodex("thesis_two_voices", "Два голоса", CodexUnlock.AmbivalentSpeech,
                    "Сегодня я говорил двумя голосами сразу — и страна не распалась. Она выдохнула. Сложность утомляет, но лёгкая ложь убивает быстрее."),
                CreateCodex("thesis_street_mirror", "Зеркало улицы", CodexUnlock.StealthComplete,
                    "Сверху город — клетки и стрелки. Снизу — дворы, где мои указы превращаются в слухи. Обе карты настоящие."),
                CreateCodex("thesis_crack", "Трещина", CodexUnlock.HighDissonance,
                    "Когда объяснений не хватает, реальность начинает двоиться. Аномалия — это не поломка мира. Это мир, в который перестали верить одинаково."),
            };
            central.PhilosophyNote = "Я не выбираю между двумя истинами. Я выбираю обе — и объясняю, почему это не безумие, а воля.";
            liberal.PhilosophyNote = "Одна рука держит, вторая отпускает. Страна — не кулак и не ладонь, а обе руки сразу.";
            wordInstitute.PhilosophyNote = "Институт учит страну говорить «и» вместо «или».";
            EditorUtility.SetDirty(central); EditorUtility.SetDirty(liberal); EditorUtility.SetDirty(wordInstitute);
            catalog.Reforms = new List<ReformDataSO> { central, liberal, wordInstitute };
            EditorUtility.SetDirty(catalog);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = catalog;
            Debug.Log("Амбивалентный Солипсизм: данные Слоя 1 созданы в Assets/_Project/Data. Каталог: GameDataCatalog.");
        }

        [MenuItem("Амбивалентный Солипсизм/Слой 1/Создать сцену стратегии (MVP)")]
        public static void CreateStrategyScene()
        {
            GameDataCatalogSO catalog = AssetDatabase.LoadAssetAtPath<GameDataCatalogSO>(Root + "/GameDataCatalog.asset");
            if (catalog == null)
            {
                Debug.LogError("Амбивалентный Солипсизм: сначала создайте данные (Эхо → Слой 1 → Создать данные по умолчанию).");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            Camera camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 7f;
            camera.backgroundColor = new Color(0.12f, 0.11f, 0.14f);
            cameraGo.transform.position = new Vector3(0f, 0f, -10f);
            cameraGo.AddComponent<AudioListener>();

            GameObject root = new GameObject("StrategyBootstrap");
            StrategyBootstrap bootstrap = root.AddComponent<StrategyBootstrap>();
            SerializedObject so = new SerializedObject(bootstrap);
            so.FindProperty("_catalog").objectReferenceValue = catalog;
            so.FindProperty("_camera").objectReferenceValue = camera;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();

            GameObject canvasGo = new GameObject("Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject hudGo = new GameObject("ResourceHUD");
            hudGo.transform.SetParent(canvasGo.transform, false);
            ResourceHUD hud = hudGo.AddComponent<ResourceHUD>();

            Text resourcesText = CreateUiText(canvasGo.transform, "ResourcesText", new Vector2(0f, -20f), font);
            Text hqText = CreateUiText(canvasGo.transform, "HQText", new Vector2(0f, -50f), font);
            Text panicText = CreateUiText(canvasGo.transform, "PanicText", new Vector2(0f, -80f), font);
            Text statusText = CreateUiText(canvasGo.transform, "StatusText", new Vector2(0f, -110f), font);
            Text dissonanceText = CreateUiText(canvasGo.transform, "DissonanceText", new Vector2(0f, -140f), font);

            SerializedObject hudSo = new SerializedObject(hud);
            hudSo.FindProperty("_resourcesText").objectReferenceValue = resourcesText;
            hudSo.FindProperty("_hqText").objectReferenceValue = hqText;
            hudSo.FindProperty("_panicText").objectReferenceValue = panicText;
            hudSo.FindProperty("_statusText").objectReferenceValue = statusText;
            hudSo.FindProperty("_dissonanceText").objectReferenceValue = dissonanceText;
            hudSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject panelGo = new GameObject("StrategyPanel");
            panelGo.transform.SetParent(canvasGo.transform, false);
            StrategyPanel panel = panelGo.AddComponent<StrategyPanel>();

            CreateButton(canvasGo.transform, "Центр Сбора", new Vector2(-320f, 40f), font, StrategyButtonAction.SelectBuilding, "gathering_center");
            CreateButton(canvasGo.transform, "Пекарня", new Vector2(-200f, 40f), font, StrategyButtonAction.SelectBuilding, "bakery");
            CreateButton(canvasGo.transform, "Мастерская", new Vector2(-80f, 40f), font, StrategyButtonAction.SelectBuilding, "workshop");
            CreateButton(canvasGo.transform, "ПВО", new Vector2(40f, 40f), font, StrategyButtonAction.SelectBuilding, "air_defense");
            CreateButton(canvasGo.transform, "Указ: Рынок", new Vector2(180f, 40f), font, StrategyButtonAction.ActivateDecree, null);
            CreateButton(canvasGo.transform, "Речь: Надежда", new Vector2(320f, 40f), font, StrategyButtonAction.PerformSpeech, null);
            CreateButton(canvasGo.transform, "Сохранить", new Vector2(180f, 90f), font, StrategyButtonAction.Save, null);
            CreateButton(canvasGo.transform, "Загрузить", new Vector2(320f, 90f), font, StrategyButtonAction.Load, null);

            GameObject factionModuleGo = new GameObject("FactionModule");
            factionModuleGo.AddComponent<FactionModuleInstaller>();

            GameObject distortionModuleGo = new GameObject("DistortionModule");
            distortionModuleGo.AddComponent<DissonanceDistortionService>();

            GameObject reformModuleGo = new GameObject("ReformModule");
            reformModuleGo.AddComponent<ReformModuleInstaller>();

            GameObject modeModuleGo = new GameObject("ModeModule");
            modeModuleGo.AddComponent<ModeModuleInstaller>();

            GameObject codexModuleGo = new GameObject("CodexModule");
            codexModuleGo.AddComponent<CodexModuleInstaller>();

            GameObject codexPanelGo = new GameObject("CodexPanel");
            codexPanelGo.AddComponent<CodexPanel>();

            GameObject finaleModuleGo = new GameObject("FinaleModule");
            finaleModuleGo.AddComponent<FinaleModuleInstaller>();

            GameObject finalePanelGo = new GameObject("FinalePanel");
            finalePanelGo.AddComponent<FinalePanel>();

            EnsureFolder("Assets/_Project/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/L01_Strategy_Revolution.unity");
            Debug.Log("Амбивалентный Солипсизм: сцена Assets/_Project/Scenes/L01_Strategy_Revolution.unity создана. Откройте её и нажмите Play.");
        }

        [MenuItem("Амбивалентный Солипсизм/Слой 5/Создать сцену стелса (Ульяновск)")]
        public static void CreateStealthScene()
        {
            GameDataCatalogSO catalog = AssetDatabase.LoadAssetAtPath<GameDataCatalogSO>(Root + "/GameDataCatalog.asset");
            if (catalog == null)
            {
                Debug.LogError("Амбивалентный Солипсизм: сначала создайте данные (Слой 1 → Создать данные по умолчанию).");
                return;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            Camera camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.backgroundColor = new Color(0.03f, 0.03f, 0.06f);
            cameraGo.transform.position = new Vector3(0f, 0f, -10f);
            cameraGo.AddComponent<AudioListener>();

            GameObject root = new GameObject("StealthBootstrap");
            AmbivalentSolipsism.Stealth.StealthBootstrap bootstrap = root.AddComponent<AmbivalentSolipsism.Stealth.StealthBootstrap>();
            SerializedObject so = new SerializedObject(bootstrap);
            so.FindProperty("_catalog").objectReferenceValue = catalog;
            so.FindProperty("_camera").objectReferenceValue = camera;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject hudGo = new GameObject("StealthHUD");
            hudGo.AddComponent<StealthHUD>();

            EnsureFolder("Assets/_Project/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/_Project/Scenes/L02_Stealth_Ulyanovsk.unity");
            Debug.Log("Амбивалентный Солипсизм: сцена стелса L02_Stealth_Ulyanovsk создана. Уровень соберёт StealthBootstrap при запуске.");
        }

        private static CodexEntryDataSO CreateCodex(string id, string title, CodexUnlock unlock, string text)
        {
            CodexEntryDataSO asset = CreateAsset<CodexEntryDataSO>(Root + "/Codex/Codex_" + id + ".asset");
            asset.Id = id; asset.Title = title; asset.Unlock = unlock; asset.Text = text;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static ResourceAmount Amt(ResourceDataSO resource, float amount)
        {
            return new ResourceAmount { Resource = resource, Amount = amount };
        }

        private static FactionDataSO CreateFaction(string id, string displayName, float influence, PhilosophyLine philosophy, string platform)
        {
            FactionDataSO asset = CreateAsset<FactionDataSO>(Root + "/Factions/Faction_" + id + ".asset");
            asset.Id = id; asset.DisplayName = displayName; asset.StartingInfluence = influence;
            asset.Philosophy = philosophy; asset.Platform = platform;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static ResourceDataSO CreateResource(string id, string displayName, float start, float cap, Color color)
        {
            ResourceDataSO asset = CreateAsset<ResourceDataSO>(Root + "/Resources/Resource_" + id + ".asset");
            asset.Id = id; asset.DisplayName = displayName;
            asset.StartingAmount = start; asset.StorageCap = cap; asset.Color = color;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static T CreateAsset<T>(string path) where T : ScriptableObject
        {
            T existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            T asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        private static Text CreateUiText(Transform parent, string name, Vector2 anchoredPos, Font font)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(900f, 30f);
            Text text = go.AddComponent<Text>();
            text.font = font;
            text.fontSize = 20;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = name;
            return text;
        }

        private static void CreateButton(Transform parent, string label, Vector2 anchoredPos, Font legacyFont, StrategyButtonAction action, string buildingId)
        {
            GameObject go = new GameObject("Btn_" + label);
            go.transform.SetParent(parent, false);
            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(110f, 36f);
            Image image = go.AddComponent<Image>();
            image.color = new Color(0.2f, 0.22f, 0.28f, 0.95f);
            Button button = go.AddComponent<Button>();
            button.targetGraphic = image;
            StrategyButton strategyButton = go.AddComponent<StrategyButton>();
            SerializedObject buttonSo = new SerializedObject(strategyButton);
            buttonSo.FindProperty("_action").enumValueIndex = (int)action;
            buttonSo.FindProperty("_buildingId").stringValue = buildingId;
            buttonSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
            Text text = textGo.AddComponent<Text>();
            text.font = legacyFont;
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.fontSize = 13;
        }
    }
}
#endif
