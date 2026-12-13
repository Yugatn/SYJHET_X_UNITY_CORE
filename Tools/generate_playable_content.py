#!/usr/bin/env python3
"""Generates .meta (stable GUIDs), ScriptableObject .assets and the L01 scene
for Ambivalent Solipsism, so the iteration archive is Play-ready without
manual editor steps. GUID = md5('echo:' + project-relative path).
The 'echo:' seed is kept on purpose: existing asset GUIDs must not change."""
import hashlib, os, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

def guid_for(rel):
    return hashlib.md5(("echo:" + rel.replace(os.sep, "/")).encode("utf-8")).hexdigest()

def write(rel, text):
    path = os.path.join(ROOT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)
    return rel

def meta_script(rel):
    return ("fileFormatVersion: 2\nguid: %s\nMonoImporter:\n  externalObjects: {}\n"
            "  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n"
            "  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n" % guid_for(rel))

def meta_native(rel):
    return ("fileFormatVersion: 2\nguid: %s\nNativeFormatImporter:\n  externalObjects: {}\n"
            "  mainObjectFileID: 11400000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n" % guid_for(rel))

def meta_default(rel):
    return ("fileFormatVersion: 2\nguid: %s\nDefaultImporter:\n  externalObjects: {}\n"
            "  userData: \n  assetBundleName: \n  assetBundleVariant: \n" % guid_for(rel))

def meta_folder(rel):
    return ("fileFormatVersion: 2\nguid: %s\nfolderAsset: yes\nDefaultImporter:\n"
            "  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n" % guid_for(rel))

CS = {
    "ResourceDataSO": "Assets/_Project/Data/ResourceDataSO.cs",
    "BuildingDataSO": "Assets/_Project/Data/BuildingDataSO.cs",
    "DroneDataSO": "Assets/_Project/Data/DroneDataSO.cs",
    "WaveDataSO": "Assets/_Project/Data/WaveDataSO.cs",
    "DecreeDataSO": "Assets/_Project/Data/DecreeDataSO.cs",
    "SpeechDataSO": "Assets/_Project/Data/SpeechDataSO.cs",
    "EconomySettingsSO": "Assets/_Project/Data/EconomySettingsSO.cs",
    "StealthSettingsSO": "Assets/_Project/Data/StealthSettingsSO.cs",
    "StealthMissionDataSO": "Assets/_Project/Data/StealthMissionDataSO.cs",
    "CodexEntryDataSO": "Assets/_Project/Data/CodexEntryDataSO.cs",
    "FinaleSettingsSO": "Assets/_Project/Data/FinaleSettingsSO.cs",
    "RecipeDataSO": "Assets/_Project/Data/RecipeDataSO.cs",
    "GameDataCatalogSO": "Assets/_Project/Data/GameDataCatalogSO.cs",
    "ReformDataSO": "Assets/_Project/Data/ReformDataSO.cs",
    "ReformSettingsSO": "Assets/_Project/Data/ReformSettingsSO.cs",
    "DistortionSettingsSO": "Assets/_Project/Data/DistortionSettingsSO.cs",
    "FactionDataSO": "Assets/_Project/Data/FactionDataSO.cs",
    "FactionSettingsSO": "Assets/_Project/Data/FactionSettingsSO.cs",
}

def script_ref(cls):
    return "{fileID: 11500000, guid: %s, type: 3}" % guid_for(CS[cls])

def asset_ref(rel):
    return "{fileID: 11400000, guid: %s, type: 2}" % guid_for(rel)

def so_asset(rel, cls, name, fields):
    body = ("%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!114 &11400000\nMonoBehaviour:\n"
            "  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n"
            "  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n"
            "  m_GameObject: {fileID: 0}\n  m_Enabled: 1\n  m_EditorHideFlags: 0\n"
            "  m_Script: " + script_ref(cls) + "\n  m_Name: " + name + "\n  m_EditorClassIdentifier: \n" + fields)
    write(rel, body)
    write(rel + ".meta", meta_native(rel))
    return rel

def color(c):
    return "{r: %s, g: %s, b: %s, a: 1}" % c

def amounts(pairs):
    if not pairs:
        return " []\n"
    out = "\n"
    for res_rel, amount in pairs:
        out += "  - Resource: %s\n    Amount: %s\n" % (asset_ref(res_rel), amount)
    return out

def ref_list(rels):
    if not rels:
        return " []\n"
    out = "\n"
    for r in rels:
        out += "  - %s\n" % asset_ref(r)
    return out

R = "Assets/_Project/Data/Resources/"
B = "Assets/_Project/Data/Buildings/"
D = "Assets/_Project/Data/Drones/"
metal = R + "Resource_metal.asset"; food = R + "Resource_food.asset"
energy = R + "Resource_energy.asset"; word = R + "Resource_word.asset"; echo = R + "Resource_echo.asset"

resources = [
    (metal, "metal", "Металл", 120, 0, ("0.6", "0.6", "0.65")),
    (food, "food", "Еда", 60, 0, ("0.9", "0.7", "0.3")),
    (energy, "energy", "Энергия", 50, 0, ("0.4", "0.8", "0.9")),
    (word, "word", "Слово", 20, 0, ("0.9", "0.4", "0.6")),
    (echo, "echo", "Эхо", 0, 0, ("0.6", "0.3", "0.9")),
    (R + "Resource_oil.asset", "oil", "Нефть", 50, 0, ("0.25", "0.25", "0.3")),
    (R + "Resource_grain.asset", "grain", "Зерно", 30, 0, ("0.85", "0.75", "0.4")),
    (R + "Resource_flour.asset", "flour", "Мука", 0, 0, ("0.95", "0.9", "0.8")),
    (R + "Resource_parts.asset", "parts", "Детали", 0, 0, ("0.7", "0.7", "0.75")),
    (R + "Resource_plastic.asset", "plastic", "Пластик", 0, 0, ("0.4", "0.75", "0.85")),
]
for rel, rid, disp, start, cap, col in resources:
    so_asset(rel, "ResourceDataSO", "Resource_" + rid,
             "  Id: %s\n  DisplayName: %s\n  Description: \n  Color: %s\n  StartingAmount: %s\n  StorageCap: %s\n"
             % (rid, disp, color(col), start, cap))

oil = R + "Resource_oil.asset"; grain = R + "Resource_grain.asset"
flour = R + "Resource_flour.asset"; parts = R + "Resource_parts.asset"; plastic = R + "Resource_plastic.asset"

REC = "Assets/_Project/Data/Recipes/"
recipe_flour = REC + "Recipe_Flour.asset"; recipe_bread = REC + "Recipe_Bread.asset"
recipe_parts = REC + "Recipe_Parts.asset"; recipe_plastic = REC + "Recipe_Plastic.asset"
so_asset(recipe_flour, "RecipeDataSO", "Recipe_Flour",
    "  Id: flour\n  DisplayName: Мука\n  Inputs:" + amounts([(grain, 5)]) +
    "  Outputs:" + amounts([(flour, 5)]) + "  DurationSeconds: 6\n")
so_asset(recipe_bread, "RecipeDataSO", "Recipe_Bread",
    "  Id: bread\n  DisplayName: Хлеб\n  Inputs:" + amounts([(flour, 4)]) +
    "  Outputs:" + amounts([(food, 8)]) + "  DurationSeconds: 6\n")
so_asset(recipe_parts, "RecipeDataSO", "Recipe_Parts",
    "  Id: parts\n  DisplayName: Детали\n  Inputs:" + amounts([(metal, 8)]) +
    "  Outputs:" + amounts([(parts, 4)]) + "  DurationSeconds: 8\n")
so_asset(recipe_plastic, "RecipeDataSO", "Recipe_Plastic",
    "  Id: plastic\n  DisplayName: Пластик\n  Inputs:" + amounts([(oil, 6)]) +
    "  Outputs:" + amounts([(plastic, 4)]) + "  DurationSeconds: 8\n")

eco = "Assets/_Project/Data/Settings/EconomySettings.asset"
so_asset(eco, "EconomySettingsSO", "EconomySettings",
         "  TickIntervalSeconds: 1\n  GridWidth: 16\n  GridHeight: 12\n  PanicFoodShortagePerTick: 2\n"
         "  PanicDroneLeak: 8\n  PanicDecayPerTick: 0.5\n  PanicSpeechRelief: 10\n"
         "  BurnoutDecayPerSecond: 1\n  BurnoutEffectFloor: 0.4\n"
         "  StartingTaxRate: 30\n  TaxStep: 10\n  MaxTaxWordPerTick: 2\n  MaxTaxPanicPerTick: 1.2\n"
         "  AirNetworkLinkRange: 7\n  ExclusionSlowFactor: 0.6\n  ExclusionDamagePerSecond: 6\n"
         "  ExclusionEnergyPerTowerPerTick: 1\n  RiotPanicThreshold: 80\n  RiotIntervalSeconds: 20\n"
         "  RiotDisableSeconds: 15\n  RiotBuildingDamage: 25\n")

ste = "Assets/_Project/Data/Settings/StealthSettings.asset"
so_asset(ste, "StealthSettingsSO", "StealthSettings",
         "  WalkSpeed: 3\n  RunSpeed: 5.5\n  SneakSpeed: 1.6\n  CrouchSpeed: 1.8\n  RunNoiseRadius: 5\n"
         "  WalkNoiseRadius: 2\n  VisionRange: 5\n  VisionAngle: 70\n  DetectionFillSeconds: 1.2\n"
         "  DetectionDecayPerSecond: 0.5\n  PatrolSpeed: 1.8\n  ChaseSpeed: 3.4\n  MaxDistractionItems: 3\n"
         "  ReputationStart: 50\n  ReputationStealthPass: 5\n  ReputationZoneClear: 10\n  ReputationFight: -10\n"
         "  ReputationFlee: -20\n  ReputationDoubleBonusThreshold: 80\n  ReputationFailThreshold: 30\n")

def building(rel, name, fields):
    return so_asset(rel, "BuildingDataSO", name, fields)

hq = building(B + "Building_HQ.asset", "Building_HQ",
    "  Id: hq\n  DisplayName: Штаб\n  Description: \n  GridSize: {x: 2, y: 2}\n  BuildSeconds: 5\n  MaxHealth: 200\n"
    "  IsHeadquarters: 1\n  IsUnderground: 0\n  Recipe: {fileID: 0}\n  Costs: []\n  Production: []\n  Consumption: []\n"
    "  ProductionIntervalSeconds: 5\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.9", "0.85", "0.5")))

gather = building(B + "Building_GatheringCenter.asset", "Building_GatheringCenter",
    "  Id: gathering_center\n  DisplayName: Центр Сбора\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 4\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: {fileID: 0}\n  Costs:" + amounts([(metal, 20)]) +
    "  Production:" + amounts([(metal, 10)]) + "  Consumption: []\n"
    "  ProductionIntervalSeconds: 5\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.5", "0.7", "0.9")))

bakery = building(B + "Building_Bakery.asset", "Building_Bakery",
    "  Id: bakery\n  DisplayName: Пекарня\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 5\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: " + asset_ref(recipe_bread) + "\n  Costs:" + amounts([(metal, 25)]) +
    "  Production: []\n  Consumption: []\n"
    "  ProductionIntervalSeconds: 6\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.95", "0.75", "0.4")))

farm = building(B + "Building_Farm.asset", "Building_Farm",
    "  Id: farm\n  DisplayName: Ферма\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 4\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: {fileID: 0}\n  Costs:" + amounts([(metal, 20)]) +
    "  Production:" + amounts([(grain, 6)]) + "  Consumption: []\n"
    "  ProductionIntervalSeconds: 6\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.55", "0.85", "0.45")))

mill = building(B + "Building_Mill.asset", "Building_Mill",
    "  Id: mill\n  DisplayName: Мельница\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 5\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: " + asset_ref(recipe_flour) + "\n  Costs:" + amounts([(metal, 30)]) +
    "  Production: []\n  Consumption: []\n"
    "  ProductionIntervalSeconds: 6\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.85", "0.8", "0.6")))

generator_b = building(B + "Building_Generator.asset", "Building_Generator",
    "  Id: generator\n  DisplayName: Генератор\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 5\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: {fileID: 0}\n  Costs:" + amounts([(metal, 30)]) +
    "  Production:" + amounts([(energy, 6)]) + "  Consumption:" + amounts([(metal, 2)]) +
    "  ProductionIntervalSeconds: 8\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.95", "0.85", "0.35")))

oilwell = building(B + "Building_OilWell.asset", "Building_OilWell",
    "  Id: oil_well\n  DisplayName: Нефтевышка\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 6\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: {fileID: 0}\n  Costs:" + amounts([(metal, 35)]) +
    "  Production:" + amounts([(oil, 5)]) + "  Consumption: []\n"
    "  ProductionIntervalSeconds: 7\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.35", "0.35", "0.4")))

plastic_plant = building(B + "Building_PlasticPlant.asset", "Building_PlasticPlant",
    "  Id: plastic_plant\n  DisplayName: Цех пластика\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 6\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: " + asset_ref(recipe_plastic) + "\n  Costs:" + amounts([(metal, 40), (energy, 10)]) +
    "  Production: []\n  Consumption: []\n"
    "  ProductionIntervalSeconds: 8\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.4", "0.75", "0.85")))

workshop = building(B + "Building_Workshop.asset", "Building_Workshop",
    "  Id: workshop\n  DisplayName: Мастерская\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 6\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: " + asset_ref(recipe_parts) + "\n  Costs:" + amounts([(metal, 35), (energy, 10)]) +
    "  Production: []\n  Consumption: []\n"
    "  ProductionIntervalSeconds: 8\n  IsAirDefense: 0\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 1\n  Color: %s\n" % color(("0.6", "0.9", "0.6")))

pvo = building(B + "Building_AirDefense.asset", "Building_AirDefense",
    "  Id: air_defense\n  DisplayName: ПВО\n  Description: \n  GridSize: {x: 1, y: 1}\n  BuildSeconds: 5\n  MaxHealth: 100\n"
    "  IsHeadquarters: 0\n  IsUnderground: 0\n  Recipe: {fileID: 0}\n  Costs:" + amounts([(metal, 40), (energy, 10)]) +
    "  Production: []\n  Consumption: []\n"
    "  ProductionIntervalSeconds: 5\n  IsAirDefense: 1\n  AttackRange: 6\n  AttackDamage: 25\n"
    "  AttackIntervalSeconds: 0.8\n  Color: %s\n" % color(("0.9", "0.45", "0.45")))

scout = D + "Drone_Scout.asset"; kamikaze = D + "Drone_Kamikaze.asset"
so_asset(scout, "DroneDataSO", "Drone_Scout",
    "  Id: scout_drone\n  DisplayName: Дрон-разведчик\n  Kind: 0\n  MaxHealth: 30\n  Speed: 1.4\n  DamageToHQ: 10\n  DamageResistance: 0\n  BurnDps: 0\n  BurnDurationSeconds: 0\n  BuildingDamage: 0\n"
    "  Reward:" + amounts([(metal, 5)]) + "  Color: %s\n" % color(("0.9", "0.3", "0.3")))
so_asset(kamikaze, "DroneDataSO", "Drone_Kamikaze",
    "  Id: kamikaze_drone\n  DisplayName: Дрон-камикадзе\n  Kind: 1\n  MaxHealth: 20\n  Speed: 2.2\n  DamageToHQ: 25\n  DamageResistance: 0\n  BurnDps: 0\n  BurnDurationSeconds: 0\n  BuildingDamage: 15\n"
    "  Reward:" + amounts([(metal, 8)]) + "  Color: %s\n" % color(("1", "0.45", "0.2")))

flame = D + "Drone_Flame.asset"; skrebni = D + "Drone_Skrebni.asset"
so_asset(flame, "DroneDataSO", "Drone_Flame",
    "  Id: flame_drone\n  DisplayName: Дрон огнемётный\n  Kind: 2\n  MaxHealth: 60\n  Speed: 1\n  DamageToHQ: 15\n"
    "  DamageResistance: 0\n  BurnDps: 4\n  BurnDurationSeconds: 8\n  BuildingDamage: 10\n"
    "  Reward:" + amounts([(metal, 10)]) + "  Color: %s\n" % color(("1", "0.6", "0.15")))
so_asset(skrebni, "DroneDataSO", "Drone_Skrebni",
    "  Id: skrebni_drone\n  DisplayName: Скребень\n  Kind: 3\n  MaxHealth: 120\n  Speed: 0.9\n  DamageToHQ: 30\n"
    "  DamageResistance: 0.5\n  BurnDps: 0\n  BurnDurationSeconds: 0\n  BuildingDamage: 0\n"
    "  Reward:" + amounts([(metal, 15), (parts, 2)]) + "  Color: %s\n" % color(("0.75", "0.3", "0.85")))

wave = "Assets/_Project/Data/Waves/Wave_1.asset"
so_asset(wave, "WaveDataSO", "Wave_1",
    "  WaveNumber: 1\n  DelayBeforeWaveSeconds: 20\n  Entries:\n"
    "  - Drone: %s\n    Count: 4\n    SpawnIntervalSeconds: 3\n"
    "  - Drone: %s\n    Count: 3\n    SpawnIntervalSeconds: 4\n"
    "  - Drone: %s\n    Count: 2\n    SpawnIntervalSeconds: 5\n"
    "  - Drone: %s\n    Count: 1\n    SpawnIntervalSeconds: 6\n" % (asset_ref(scout), asset_ref(kamikaze), asset_ref(flame), asset_ref(skrebni)))

dec = "Assets/_Project/Data/Decrees/"
market_dec = dec + "Decree_FreeMarket.asset"; waste_dec = dec + "Decree_WasteSorting.asset"
so_asset(market_dec, "DecreeDataSO", "Decree_FreeMarket",
    "  Id: free_market\n  DisplayName: Свободный рынок\n  Description: \n  CostWord: 10\n  DurationSeconds: 120\n"
    "  ExclusiveGroup: economy\n  ProductionMultiplier: 1.25\n  PanicDelta: 0\n  LoyaltyDelta: 0\n  EcologyDelta: 0\n"
    "  HasMediaPlacement: 0\n  MediaPlacementNote: \n  DelayedEcologyPerMinute: 0\n  DelayedPanicPerMinute: 0\n  RiskEventId: \n")
so_asset(waste_dec, "DecreeDataSO", "Decree_WasteSorting",
    "  Id: waste_sorting_media\n  DisplayName: Раздельный сбор мусора + реформа СМИ\n"
    "  Description: По всем источникам информации запускается Product Placement раздельного выброса мусора.\n"
    "  CostWord: 15\n  DurationSeconds: 180\n  ExclusiveGroup: social\n  ProductionMultiplier: 1\n  PanicDelta: -5\n"
    "  LoyaltyDelta: 5\n  EcologyDelta: 10\n  HasMediaPlacement: 1\n"
    "  MediaPlacementNote: Product Placement - раздельный выброс мусора во всех медиа.\n  DelayedEcologyPerMinute: 10\n  DelayedPanicPerMinute: -1\n  RiskEventId: waste_sabotage\n")

subsidies_dec = dec + "Decree_Subsidies.asset"
so_asset(subsidies_dec, "DecreeDataSO", "Decree_Subsidies",
    "  Id: subsidies_housing\n  DisplayName: Субсидии на ЖКУ\n  Description: \n  CostWord: 8\n  DurationSeconds: 180\n"
    "  ExclusiveGroup: social\n  ProductionMultiplier: 0.95\n  PanicDelta: -8\n  LoyaltyDelta: 0\n  EcologyDelta: 0\n"
    "  HasMediaPlacement: 0\n  MediaPlacementNote: \n  DelayedEcologyPerMinute: 0\n  DelayedPanicPerMinute: -0.5\n  RiskEventId: \n")

speech = "Assets/_Project/Data/Speeches/Speech_Hope.asset"
so_asset(speech, "SpeechDataSO", "Speech_Hope",
    "  Id: hope\n  DisplayName: Надежда\n  Vector: 0\n  WordGain: 15\n  LoyaltyDelta: 5\n  PanicDelta: -10\n"
    "  CooldownSeconds: 30\n  BurnoutGain: 15\n")

reform_settings = "Assets/_Project/Data/Settings/ReformSettings.asset"
so_asset(reform_settings, "ReformSettingsSO", "ReformSettings",
    "  DissonanceReliefPerExplanation: 30\n  DissonanceDecayPerMinute: 1\n"
    "  DissonancePanicThreshold: 60\n  DissonancePanicPerTick: 1\n")

order_speech = "Assets/_Project/Data/Speeches/Speech_Order.asset"
so_asset(order_speech, "SpeechDataSO", "Speech_Order",
    "  Id: order\n  DisplayName: Порядок\n  Vector: 2\n  WordGain: 10\n  LoyaltyDelta: 3\n"
    "  PanicDelta: -6\n  CooldownSeconds: 30\n  BurnoutGain: 15\n")

REF = "Assets/_Project/Data/Reforms/"
ref_central = REF + "Reform_Centralization.asset"
ref_liberal = REF + "Reform_Liberalization.asset"
ref_word = REF + "Reform_WordInstitute.asset"

def reform(rel, name, fields):
    return so_asset(rel, "ReformDataSO", name, fields)

reform(ref_central, "Reform_Centralization",
    "  Id: reform_centralization\n  DisplayName: Жесткая централизация\n  Branch: 1\n  Philosophy: 0\n"
    "  Description: Власть собирается в одних руках ради скорости решений.\n"
    "  PhilosophyNote: Я не выбираю между двумя истинами. Я выбираю обе — и объясняю, почему это не безумие, а воля.\n"
    "  CostWord: 10\n  CostMetal: 0\n  EnactmentSeconds: 20\n  ProductionMultiplier: 1.15\n"
    "  PanicDelta: 5\n  DissonanceOnContradiction: 30\n  Explainability: 30\n  DissonanceDecayBonusPerMinute: 0\n"
    "  Requires: []\n  Contradicts:" + ref_list([ref_liberal]) +
    "  ExplanationVector: 2\n  ExplanationLines:\n"
    "  - Порядок это не клетка. Это позвоночник, на котором держится страна.\n"
    "  - Свобода без позвоночника расползается. Сначала встать.\n"
    "  FactionShifts:\n  - FactionId: loyalists\n    Delta: 10\n  - FactionId: radicals\n    Delta: -5\n")

reform(ref_liberal, "Reform_Liberalization",
    "  Id: reform_liberalization\n  DisplayName: Либерализация\n  Branch: 1\n  Philosophy: 2\n"
    "  Description: Инициатива спускается вниз, к улицам и мастерским.\n"
    "  PhilosophyNote: Одна рука держит, вторая отпускает. Страна — не кулак и не ладонь, а обе руки сразу.\n"
    "  CostWord: 10\n  CostMetal: 0\n  EnactmentSeconds: 20\n  ProductionMultiplier: 1.05\n"
    "  PanicDelta: -5\n  DissonanceOnContradiction: 30\n  Explainability: 30\n  DissonanceDecayBonusPerMinute: 0\n"
    "  Requires: []\n  Contradicts:" + ref_list([ref_central]) +
    "  ExplanationVector: 0\n  ExplanationLines:\n"
    "  - Мы держим страну одной рукой, чтобы второй она могла дышать.\n"
    "  - Надежда это когда приказ оставляет место человеку.\n"
    "  FactionShifts:\n  - FactionId: loyalists\n    Delta: -5\n  - FactionId: radicals\n    Delta: 10\n")

reform(ref_word, "Reform_WordInstitute",
    "  Id: reform_word_institute\n  DisplayName: Институт Слова\n  Branch: 2\n  Philosophy: 4\n"
    "  Description: Слово становится учреждением и учит общество держать противоречия.\n"
    "  PhilosophyNote: Институт учит страну говорить «и» вместо «или».\n"
    "  CostWord: 15\n  CostMetal: 0\n  EnactmentSeconds: 30\n  ProductionMultiplier: 1\n"
    "  PanicDelta: -3\n  DissonanceOnContradiction: 0\n  Explainability: 45\n  DissonanceDecayBonusPerMinute: 2\n"
    "  Requires: []\n  Contradicts: []\n"
    "  ExplanationVector: 0\n  ExplanationLines:\n"
    "  - Противоречие не ошибка. Ошибка это молчание о нём.\n"
    "  - Мы учимся говорить так, чтобы две правды не убивали друг друга.\n"
    "  FactionShifts:\n  - FactionId: technocrats\n    Delta: 5\n")

# IMP-002: речи объясняют конкретные реформы; амбивалентное обращение — два вектора.
so_asset(speech, "SpeechDataSO", "Speech_Hope",
    "  Id: hope\n  DisplayName: Надежда\n  Vector: 0\n  WordGain: 15\n  LoyaltyDelta: 5\n"
    "  PanicDelta: -10\n  CooldownSeconds: 30\n  BurnoutGain: 15\n"
    "  ExplainsReforms:" + ref_list([ref_liberal]) + "  IsAmbivalent: 0\n  SecondaryVector: 2\n")
so_asset(order_speech, "SpeechDataSO", "Speech_Order",
    "  Id: order\n  DisplayName: Порядок\n  Vector: 2\n  WordGain: 10\n  LoyaltyDelta: 3\n"
    "  PanicDelta: -6\n  CooldownSeconds: 30\n  BurnoutGain: 15\n"
    "  ExplainsReforms:" + ref_list([ref_central]) + "  IsAmbivalent: 0\n  SecondaryVector: 2\n")
ambivalent_speech = "Assets/_Project/Data/Speeches/Speech_Ambivalent.asset"
so_asset(ambivalent_speech, "SpeechDataSO", "Speech_Ambivalent",
    "  Id: ambivalent\n  DisplayName: Амбивалентное обращение\n  Vector: 0\n  WordGain: 12\n  LoyaltyDelta: 4\n"
    "  PanicDelta: -8\n  CooldownSeconds: 45\n  BurnoutGain: 25\n"
    "  ExplainsReforms: []\n  IsAmbivalent: 1\n  SecondaryVector: 2\n")

distortion_settings = "Assets/_Project/Data/Settings/DistortionSettings.asset"
so_asset(distortion_settings, "DistortionSettingsSO", "DistortionSettings",
    "  UiGlitchThreshold: 30\n  DuplicateThreshold: 50\n  PhantomThreshold: 70\n"
    "  UiJitterAmplitude: 2\n  UiJitterFrequency: 13\n  DuplicateIntervalSeconds: 2\n"
    "  DuplicateLifetimeSeconds: 1\n  PhantomSpawnIntervalSeconds: 4\n  PhantomLifetimeSeconds: 5\n")

faction_settings = "Assets/_Project/Data/Settings/FactionSettings.asset"
so_asset(faction_settings, "FactionSettingsSO", "FactionSettings",
    "  PhilosophyAlignmentBonus: 3\n")

FAC = "Assets/_Project/Data/Factions/"
fac_loyal = FAC + "Faction_Loyalists.asset"; fac_radical = FAC + "Faction_Radicals.asset"
fac_techno = FAC + "Faction_Technocrats.asset"; fac_old = FAC + "Faction_OldRegime.asset"
fac_street = FAC + "Faction_Street.asset"

def faction(rel, name, fid, disp, start, platform, philosophy):
    return so_asset(rel, "FactionDataSO", name,
        "  Id: %s\n  DisplayName: %s\n  StartingInfluence: %s\n  Platform: %s\n  Philosophy: %s\n"
        % (fid, disp, start, platform, philosophy))

faction(fac_loyal, "Faction_Loyalists", "loyalists", "Лоялисты", 50,
    "Порядок через веру в лидера. Одна воля, один голос, одна правда на всех.", 0)
faction(fac_radical, "Faction_Radicals", "radicals", "Радикалы", 35,
    "Гнев как очищение. Старый мир должен сгореть, чтобы новый мог начаться.", 1)
faction(fac_techno, "Faction_Technocrats", "technocrats", "Технократы", 45,
    "Реальность измеряется данными. Что не посчитано, того не существует.", 5)
faction(fac_old, "Faction_OldRegime", "oldregime", "Старорежимники", 30,
    "Прошлое — единственная истина. Всё новое — лишь порча проверенного.", 0)
faction(fac_street, "Faction_Street", "street", "Улица", 40,
    "Реальность — это то, что можно взять. Остальное — разговоры.", 3)

COD = "Assets/_Project/Data/Codex/"
codex_entries = [
    (COD + "Codex_TwoTruths.asset", "thesis_two_truths", "Две правды", 0,
     "Реальность дана мне только через моё восприятие. Но восприятие миллионов — тоже реальность. Я не выбираю между двумя истинами: я удерживаю обе."),
    (COD + "Codex_FirstReform.asset", "thesis_first_reform", "Слово становится делом", 1,
     "Реформа — это не описание мира. Это приказание миру стать другим. И мир слушается — пока страна верит голосу."),
    (COD + "Codex_PriceOfSilence.asset", "thesis_price_of_silence", "Цена молчания", 2,
     "Противоречие не разрушает государство. Его разрушает молчание о противоречии. Диссонанс — это счёт за невысказанное."),
    (COD + "Codex_Explanation.asset", "thesis_explanation", "Объяснение как власть", 3,
     "Объяснить — значит удержать две правды в одной рамке. Кто умеет объяснять, тому не нужно выбирать."),
    (COD + "Codex_TwoVoices.asset", "thesis_two_voices", "Два голоса", 4,
     "Сегодня я говорил двумя голосами сразу — и страна не распалась. Она выдохнула. Сложность утомляет, но лёгкая ложь убивает быстрее."),
    (COD + "Codex_StreetMirror.asset", "thesis_street_mirror", "Зеркало улицы", 5,
     "Сверху город — клетки и стрелки. Снизу — дворы, где мои указы превращаются в слухи. Обе карты настоящие."),
    (COD + "Codex_Crack.asset", "thesis_crack", "Трещина", 6,
     "Когда объяснений не хватает, реальность начинает двоиться. Аномалия — это не поломка мира. Это мир, в который перестали верить одинаково."),
]
codex_rels = []
for rel, cid, title, unlock, text in codex_entries:
    so_asset(rel, "CodexEntryDataSO", "Codex_" + cid,
             "  Id: %s\n  Title: %s\n  Text: %s\n  Unlock: %s\n" % (cid, title, text, unlock))
    codex_rels.append(rel)

finale_settings = "Assets/_Project/Data/Settings/FinaleSettings.asset"
so_asset(finale_settings, "FinaleSettingsSO", "FinaleSettings",
    "  DissonanceThreshold: 30\n"
    "  CreditsText: Амбивалентный Солипсизм не отвечает, какая из правд настоящая. Он спрашивает, умеешь ли ты жить, когда настоящих — две.\n"
    "  Choices:\n"
    "  - Id: symbiosis\n    Title: Симбиоз\n    Philosophy: 4\n"
    "    Description: Признать, что Аномалия — не ошибка мира, а другой взгляд на него. Две реальности учатся жить в одной стране.\n"
    "    Epilogue: Ты не стал спорить с Аномалией о том, чья реальность настоящая. Вы просто начали сверять карты. Диссонанс не исчез — он стал языком, на котором страна разговаривает с собой.\n"
    "    MinWord: 0\n    MinEcho: 0\n    MinCodexTheses: 3\n    DissonanceDelta: -20\n    WordDelta: 10\n    EchoDelta: 5\n"
    "  - Id: expansion\n    Title: Экспансия\n    Philosophy: 0\n"
    "    Description: Одна воля, одна правда, одна карта для всех. Противоречия не объясняют — их отменяют приказом и несут дальше.\n"
    "    Epilogue: Ты выбрал не удерживать две правды, а оставить одну. Стало тише. Стало ровнее. И где-то на краю карты реальность начала гудеть, как перегруженный генератор.\n"
    "    MinWord: 30\n    MinEcho: 0\n    MinCodexTheses: 0\n    DissonanceDelta: -40\n    WordDelta: -20\n    EchoDelta: 10\n"
    "  - Id: isolation\n    Title: Изоляция\n    Philosophy: 3\n"
    "    Description: Закрыть границы и перестать сверяться с чужими реальностями. Снаружи останется только то, о чём мы сами решили помнить.\n"
    "    Epilogue: Ты закрыл страну, как закрывают глаза. Мир снаружи не исчез — ты просто перестал проверять. Внутри одной правды тепло. Внутри одной правды тихо. Внутри одной правды — только ты.\n"
    "    MinWord: 0\n    MinEcho: 0\n    MinCodexTheses: 0\n    DissonanceDelta: -25\n    WordDelta: -10\n    EchoDelta: 0\n")

mission = "Assets/_Project/Data/Missions/Mission_UlyanovskMemory.asset"
so_asset(mission, "StealthMissionDataSO", "Mission_UlyanovskMemory",
    "  Id: ulyanovsk_memory\n  DisplayName: Ульяновск: Тени Прошлого\n  Target: 2\n"
    "  ResearchSpeedBonusPercent: 0\n  WordBonus: 20\n  LoyaltyBonusPercent: 0\n  GrantsFreeResearch: 0\n"
    "  BonusDescription: Воспоминание добыто в библиотеке. Слово усилено: город услышал себя.\n")

catalog = "Assets/_Project/Data/GameDataCatalog.asset"
so_asset(catalog, "GameDataCatalogSO", "GameDataCatalog",
    "  EconomySettings: %s\n  StealthSettings: %s\n  ReformSettings: %s\n  DistortionSettings: %s\n  FactionSettings: %s\n  FinaleSettings: %s\n  Resources:" % (asset_ref(eco), asset_ref(ste), asset_ref(reform_settings), asset_ref(distortion_settings), asset_ref(faction_settings), asset_ref(finale_settings)) +
    ref_list([metal, food, energy, word, echo, oil, grain, flour, parts, plastic]) +
    "  Buildings:" + ref_list([hq, gather, bakery, workshop, pvo, farm, mill, generator_b, oilwell, plastic_plant]) +
    "  Drones:" + ref_list([scout, kamikaze, flame, skrebni]) +
    "  Waves:" + ref_list([wave]) +
    "  Decrees:" + ref_list([market_dec, waste_dec, subsidies_dec]) +
    "  Speeches:" + ref_list([speech, order_speech, ambivalent_speech]) +
    "  Recipes:" + ref_list([recipe_flour, recipe_bread, recipe_parts, recipe_plastic]) +
    "  Ministers: []\n  Factions:" + ref_list([fac_loyal, fac_radical, fac_techno, fac_old, fac_street]) + "\n  StealthMissions:" + ref_list([mission]) + "  Reforms:" + ref_list([ref_central, ref_liberal, ref_word]) +
    "\n  Codex:" + ref_list(codex_rels))

# .meta for all C# scripts and folders under Assets
for dirpath, dirnames, filenames in os.walk(os.path.join(ROOT, "Assets")):
    rel_dir = os.path.relpath(dirpath, ROOT)
    if rel_dir != "Assets":
        write(rel_dir + ".meta", meta_folder(rel_dir))
    for fn in filenames:
        if fn.endswith(".cs"):
            rel = os.path.join(rel_dir, fn)
            write(rel + ".meta", meta_script(rel))

scene_rel = "Assets/_Project/Scenes/L01_Strategy_Revolution.unity"
bootstrap_guid = guid_for("Assets/_Project/Strategy/StrategyBootstrap.cs")
hud_guid = guid_for("Assets/_Project/UI/ResourceHUD.cs")
installer_guid = guid_for("Assets/_Project/Reforms/ReformModuleInstaller.cs")
distortion_guid = guid_for("Assets/_Project/Surreal/DissonanceDistortionService.cs")
faction_guid = guid_for("Assets/_Project/Meta/FactionModuleInstaller.cs")

scene = """%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!29 &1
OcclusionCullingSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 2
  m_OcclusionBakeSettings:
    smallestOccluder: 5
    smallestHole: 0.25
    backfaceThreshold: 100
  m_SceneGUID: 00000000000000000000000000000000
  m_OcclusionCullingData: {fileID: 0}
--- !u!104 &2
RenderSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 9
  m_Fog: 0
  m_FogColor: {r: 0.5, g: 0.5, b: 0.5, a: 1}
  m_FogMode: 3
  m_FogDensity: 0.01
  m_LinearFogStart: 0
  m_LinearFogEnd: 300
  m_AmbientSkyColor: {r: 0.212, g: 0.227, b: 0.259, a: 1}
  m_AmbientEquatorColor: {r: 0.114, g: 0.125, b: 0.133, a: 1}
  m_AmbientGroundColor: {r: 0.047, g: 0.043, b: 0.035, a: 1}
  m_AmbientIntensity: 1
  m_AmbientMode: 3
  m_SubtractiveShadowColor: {r: 0.42, g: 0.478, b: 0.627, a: 1}
  m_SkyboxMaterial: {fileID: 0}
  m_HaloStrength: 0.5
  m_FlareStrength: 1
  m_FlareFadeSpeed: 3
  m_TraceRayRegionSize: 0.0001
  m_HaloTexture: {fileID: 0}
  m_SpotCookie: {fileID: 10001, guid: 0000000000000000e000000000000000, type: 0}
  m_DefaultReflectionMode: 0
  m_DefaultReflectionResolution: 128
  m_ReflectionBounces: 1
  m_ReflectionIntensity: 1
  m_CustomReflection: {fileID: 0}
  m_Sun: {fileID: 0}
  m_UseRadianceAmbientProbe: 0
--- !u!157 &3
LightmapSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 12
  m_GIWorkflowMode: 1
  m_GISettings:
    serializedVersion: 2
    m_BounceScale: 1
    m_IndirectOutputScale: 1
    m_AlbedoBoost: 1
    m_TemporalCoherenceThreshold: 1
    m_EnvironmentLightingMode: 0
    m_EnableBakedLightmaps: 1
    m_EnableRealtimeLightmaps: 0
  m_LightmapEditorSettings:
    serializedVersion: 12
    m_Resolution: 2
    m_BakeResolution: 40
    m_AtlasSize: 1024
    m_AO: 0
    m_AOMaxDistance: 1
    m_CompAOExponent: 1
    m_CompAOExponentDirect: 0
    m_ExtractAmbientOcclusion: 0
    m_Padding: 2
    m_LightmapParameters: {fileID: 0}
    m_LightmapsBakeMode: 1
    m_TextureCompression: 1
    m_FinalGather: 0
    m_FinalGatherFiltering: 1
    m_FinalGatherRayCount: 256
    m_ReflectionCompression: 2
    m_MixedBakeMode: 2
    m_BakeBackend: 1
    m_PVRSampling: 1
    m_PVRDirectSampleCount: 32
    m_PVRSampleCount: 512
    m_PVRBounces: 2
    m_PVREnvironmentSampleCount: 256
    m_PVREnvironmentReferencePointCount: 2048
    m_PVRFilteringMode: 1
    m_PVRDenoiserTypeDirect: 1
    m_PVRDenoiserTypeIndirect: 1
    m_PVRDenoiserTypeAO: 1
    m_PVRFilterTypeDirect: 0
    m_PVRFilterTypeIndirect: 0
    m_PVRFilterTypeAO: 0
    m_PVREnvironmentMIS: 1
    m_PVRCulling: 1
    m_PVRGaussRadiusAO: 5
    m_PVRGaussRadiusDirect: 1
    m_PVRGaussRadiusIndirect: 5
    m_NumRaysToShootPerTexel: -1
    m_RespectSceneVisibility: 1
    m_DirectLightInLightProbes: 1
  m_LightingDataAsset: {fileID: 0}
  m_LightingSettings: {fileID: 0}
--- !u!196 &4
NavMeshSettings:
  m_ObjectHideFlags: 0
  serializedVersion: 3
  m_BuildSettings:
    serializedVersion: 3
    agentTypeID: 0
    agentRadius: 0.5
    agentHeight: 2
    agentSlope: 45
    agentClimb: 0.4
    cellSize: 0.16666667
    tileSize: 256
    minRegionArea: 2
    manualCellSize: 0
    manualTileSize: 0
    useAutoOffMeshLinkSampling: 1
    autoOffMeshLinkSamplingArea: 30
    debug:
      m_Flags: 0
  m_NavMeshData: {fileID: 0}
--- !u!1 &1001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 1002}
  - component: {fileID: 1003}
  - component: {fileID: 1004}
  m_Layer: 0
  m_Name: Main Camera
  m_TagString: MainCamera
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &1002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: -10}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!20 &1003
Camera:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1001}
  m_Enabled: 1
  serializedVersion: 2
  m_ClearFlags: 2
  m_BackGroundColor: {r: 0.047, g: 0.043, b: 0.055, a: 1}
  m_projectionMatrixMode: 1
  m_GateFitMode: 2
  m_FOVAxisMode: 0
  m_Iso: 200
  m_ShutterSpeed: 0.005
  m_Aperture: 16
  m_FocusDistance: 10
  m_FocalLength: 50
  m_BladeCount: 5
  m_Curvature: {x: 2, y: 11}
  m_BarrelClipping: 0.25
  m_Anamorphism: 0
  m_SensorSize: {x: 36, y: 24}
  m_LensShift: {x: 0, y: 0}
  m_NormalizedViewPortRect:
    serializedVersion: 2
    x: 0
    y: 0
    width: 1
    height: 1
  near clip plane: 0.3
  far clip plane: 1000
  field of view: 60
  orthographic: 1
  orthographic size: 7
  m_Depth: -1
  m_CullingMask:
    serializedVersion: 2
    m_Bits: 4294967295
  m_RenderingPath: -1
  m_TargetTexture: {fileID: 0}
  m_TargetDisplay: 0
  m_TargetEye: 3
  m_HDR: 1
  m_AllowMSAA: 1
  m_AllowDynamicResolution: 0
  m_ForceIntoRT: 0
  m_OcclusionCulling: 1
  m_StereoConvergence: 10
  m_StereoSeparation: 0.022
--- !u!81 &1004
AudioListener:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 1001}
  m_Enabled: 1
--- !u!1 &2001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 2002}
  - component: {fileID: 2003}
  m_Layer: 0
  m_Name: StrategyBootstrap
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &2002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 2001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &2003
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 2001}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: BOOTSTRAP_GUID, type: 3}
  m_Name:
  m_EditorClassIdentifier:
  _catalog: CATALOG_REF
  _camera: {fileID: 1003}
  _droneSpawnPoint: {x: -9, y: 6}
  _saveSlot: slot1
--- !u!1 &3001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 3002}
  - component: {fileID: 3003}
  m_Layer: 0
  m_Name: ResourceHUD
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &3002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 3001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &3003
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 3001}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: HUD_GUID, type: 3}
  m_Name:
  m_EditorClassIdentifier:
  _resourcesText: {fileID: 0}
  _hqText: {fileID: 0}
  _panicText: {fileID: 0}
  _statusText: {fileID: 0}
--- !u!1 &4001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 4002}
  - component: {fileID: 4003}
  m_Layer: 0
  m_Name: ReformModule
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &4002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 4001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &4003
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 4001}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: INSTALLER_GUID, type: 3}
  m_Name:
  m_EditorClassIdentifier:
--- !u!1 &5001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 5002}
  - component: {fileID: 5003}
  m_Layer: 0
  m_Name: DistortionModule
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &5002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 5001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &5003
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 5001}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: DISTORTION_GUID, type: 3}
  m_Name:
  m_EditorClassIdentifier:
--- !u!1 &6001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 6002}
  - component: {fileID: 6003}
  m_Layer: 0
  m_Name: FactionModule
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &6002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 6001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &6003
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 6001}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: FACTION_GUID, type: 3}
  m_Name:
  m_EditorClassIdentifier:
--- !u!1660057539 &9223372036854775807
SceneRoots:
  m_ObjectHideFlags: 0
  m_Roots:
  - {fileID: 1002}
  - {fileID: 2002}
  - {fileID: 3002}
  - {fileID: 4002}
  - {fileID: 5002}
  - {fileID: 6002}
"""
# --- L02: стелс «Ульяновск: Тени Прошлого» (уровень собирает StealthBootstrap) ---
stealth_scene_rel = "Assets/_Project/Scenes/L02_Stealth_Ulyanovsk.unity"
stealth_bootstrap_guid = guid_for("Assets/_Project/Stealth/StealthBootstrap.cs")
stealth_hud_guid = guid_for("Assets/_Project/UI/StealthHUD.cs")

stealth_scene = scene.replace("orthographic size: 7", "orthographic size: 5")
stealth_scene = stealth_scene.replace("m_BackGroundColor: {r: 0.047, g: 0.043, b: 0.055, a: 1}",
                                      "m_BackGroundColor: {r: 0.03, g: 0.03, b: 0.06, a: 1}")
stealth_scene = stealth_scene.replace("m_Name: StrategyBootstrap", "m_Name: StealthBootstrap")
stealth_scene = stealth_scene.replace("m_Script: {fileID: 11500000, guid: BOOTSTRAP_GUID, type: 3}",
                                      "m_Script: {fileID: 11500000, guid: STEALTH_BOOTSTRAP_GUID, type: 3}")
stealth_scene = stealth_scene.replace("  _catalog: CATALOG_REF\n  _camera: {fileID: 1003}\n  _droneSpawnPoint: {x: -9, y: 6}\n  _saveSlot: slot1",
                                      "  _catalog: CATALOG_REF\n  _camera: {fileID: 1003}\n  _missionId: ulyanovsk_memory")
stealth_scene = stealth_scene.replace("m_Name: ResourceHUD", "m_Name: StealthHUD")
stealth_scene = stealth_scene.replace("m_Script: {fileID: 11500000, guid: HUD_GUID, type: 3}",
                                      "m_Script: {fileID: 11500000, guid: STEALTH_HUD_GUID, type: 3}")
stealth_scene = stealth_scene.replace("  _resourcesText: {fileID: 0}\n  _hqText: {fileID: 0}\n  _panicText: {fileID: 0}\n  _statusText: {fileID: 0}",
                                      "  _zoneText: {fileID: 0}\n  _reputationText: {fileID: 0}\n  _detectionText: {fileID: 0}\n  _statusText: {fileID: 0}\n  _exitButton: {fileID: 0}\n  _exitButtonText: {fileID: 0}")
# В стелс-сцене модули стратегии/реформ/фракций не нужны: вырезаем три последних корня.
cut_start = stealth_scene.index("--- !u!1 &4001")
cut_end = stealth_scene.find("--- !u!1660057539", cut_start)
stealth_scene = stealth_scene[:cut_start] + stealth_scene[cut_end:]
stealth_scene = stealth_scene.replace("  - {fileID: 4002}\n  - {fileID: 5002}\n  - {fileID: 6002}\n", "")
stealth_scene = stealth_scene.replace("STEALTH_BOOTSTRAP_GUID", stealth_bootstrap_guid).replace("STEALTH_HUD_GUID", stealth_hud_guid)
stealth_scene = stealth_scene.replace("CATALOG_REF", asset_ref(catalog))
write(stealth_scene_rel, stealth_scene)
write(stealth_scene_rel + ".meta", meta_default(stealth_scene_rel))

scene = scene.replace("BOOTSTRAP_GUID", bootstrap_guid).replace("HUD_GUID", hud_guid).replace("INSTALLER_GUID", installer_guid).replace("DISTORTION_GUID", distortion_guid).replace("FACTION_GUID", faction_guid)
scene = scene.replace("CATALOG_REF", asset_ref(catalog))
mode_guid = guid_for("Assets/_Project/Meta/ModeModuleInstaller.cs")
mode_block = """--- !u!1 &7001
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: 7002}
  - component: {fileID: 7003}
  m_Layer: 0
  m_Name: ModeModule
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &7002
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 7001}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &7003
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: 7001}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: MODE_GUID, type: 3}
  m_Name:
  m_EditorClassIdentifier:
  _strategyScene: L01_Strategy_Revolution
  _stealthScene: L02_Stealth_Ulyanovsk
"""
mode_block = mode_block.replace("MODE_GUID", mode_guid)
codex_installer_guid = guid_for("Assets/_Project/Meta/CodexModuleInstaller.cs")
codex_panel_guid = guid_for("Assets/_Project/UI/CodexPanel.cs")

def module_block(anchor, name, script_guid, extra_fields):
    go_id = anchor + "1"
    tr_id = anchor + "2"
    mb_id = anchor + "3"
    block = """--- !u!1 &GO_ID
GameObject:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  serializedVersion: 6
  m_Component:
  - component: {fileID: TR_ID}
  - component: {fileID: MB_ID}
  m_Layer: 0
  m_Name: BLOCK_NAME
  m_TagString: Untagged
  m_Icon: {fileID: 0}
  m_NavMeshLayer: 0
  m_StaticEditorFlags: 0
  m_IsActive: 1
--- !u!4 &TR_ID
Transform:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: GO_ID}
  serializedVersion: 2
  m_LocalRotation: {x: 0, y: 0, z: 0, w: 1}
  m_LocalPosition: {x: 0, y: 0, z: 0}
  m_LocalScale: {x: 1, y: 1, z: 1}
  m_ConstrainProportionsScale: 0
  m_Children: []
  m_Father: {fileID: 0}
  m_LocalEulerAnglesHint: {x: 0, y: 0, z: 0}
--- !u!114 &MB_ID
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {fileID: 0}
  m_PrefabInstance: {fileID: 0}
  m_PrefabAsset: {fileID: 0}
  m_GameObject: {fileID: GO_ID}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {fileID: 11500000, guid: SCRIPT_GUID, type: 3}
  m_Name:
  m_EditorClassIdentifier:
EXTRA_FIELDS"""
    return (block.replace("GO_ID", go_id).replace("TR_ID", tr_id)
            .replace("MB_ID", mb_id).replace("BLOCK_NAME", name)
            .replace("SCRIPT_GUID", script_guid).replace("EXTRA_FIELDS", extra_fields))

codex_block = module_block("800", "CodexModule", codex_installer_guid, "")
panel_block = module_block("900", "CodexPanel", codex_panel_guid, "")
finale_installer_guid = guid_for("Assets/_Project/Meta/FinaleModuleInstaller.cs")
finale_panel_guid = guid_for("Assets/_Project/UI/FinalePanel.cs")
finale_block = module_block("1000", "FinaleModule", finale_installer_guid, "")
finale_panel_block = module_block("1100", "FinalePanel", finale_panel_guid, "")
roots_marker = "--- !u!1660057539 &9223372036854775807"
scene = scene.replace("  - {fileID: 6002}\n", "  - {fileID: 6002}\n  - {fileID: 7002}\n  - {fileID: 8002}\n  - {fileID: 9002}\n  - {fileID: 10002}\n  - {fileID: 11002}\n")
scene = scene.replace(roots_marker, mode_block + codex_block + panel_block + finale_block + finale_panel_block + roots_marker)
write(scene_rel, scene)
write(scene_rel + ".meta", meta_default(scene_rel))

# EditorBuildSettings with the entry scene
ebs = ("--- !u!1045 &1\nEditorBuildSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 2\n"
       "  m_Scenes:\n  - enabled: 1\n    path: %s\n    guid: %s\n  - enabled: 1\n    path: %s\n    guid: %s\n  m_configObjects: {}\n"
       % (scene_rel, guid_for(scene_rel), stealth_scene_rel, guid_for(stealth_scene_rel)))
write("ProjectSettings/EditorBuildSettings.asset", ebs)

print("generated assets + scene, catalog guid", guid_for(catalog))
