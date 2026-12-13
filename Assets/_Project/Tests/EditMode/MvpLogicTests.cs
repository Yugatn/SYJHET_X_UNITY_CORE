using System.Collections.Generic;
using AmbivalentSolipsism.Core;
using AmbivalentSolipsism.Core.Save;
using AmbivalentSolipsism.Core.Services;
using AmbivalentSolipsism.Data;
using AmbivalentSolipsism.Stealth.Combat;
using AmbivalentSolipsism.Stealth.Detection;
using AmbivalentSolipsism.Reforms;
using AmbivalentSolipsism.Surreal;
using AmbivalentSolipsism.Meta;
using AmbivalentSolipsism.Strategy.Economy;
using AmbivalentSolipsism.Strategy.Decrees;
using AmbivalentSolipsism.Strategy.Defense;
using AmbivalentSolipsism.Strategy.Speeches;
using NUnit.Framework;
using UnityEngine;

namespace AmbivalentSolipsism.Tests
{
    public sealed class MvpLogicTests
    {
        private ResourceDataSO _resource;
        private StealthSettingsSO _stealth;
        private EconomySettingsSO _economy;

        [SetUp]
        public void SetUp()
        {
            _resource = ScriptableObject.CreateInstance<ResourceDataSO>();
            _resource.Id = "metal";
            _resource.StartingAmount = 50f;
            _resource.StorageCap = 100f;
            _stealth = ScriptableObject.CreateInstance<StealthSettingsSO>();
            _economy = ScriptableObject.CreateInstance<EconomySettingsSO>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_resource);
            Object.DestroyImmediate(_stealth);
            Object.DestroyImmediate(_economy);
        }

        [Test]
        public void Wallet_Add_ClampsToCap()
        {
            ResourceWallet wallet = new ResourceWallet(new EventBus(), new[] { _resource });
            wallet.Add("metal", 80f);
            Assert.AreEqual(100f, wallet.Get("metal"));
        }

        [Test]
        public void Wallet_Spend_FailsWhenInsufficient()
        {
            ResourceWallet wallet = new ResourceWallet(new EventBus(), new[] { _resource });
            Assert.IsFalse(wallet.Spend("metal", 999f));
            Assert.AreEqual(50f, wallet.Get("metal"));
        }

        [Test]
        public void Wallet_SpendCosts_SpendsAllOrNothing()
        {
            ResourceWallet wallet = new ResourceWallet(new EventBus(), new[] { _resource });
            List<ResourceAmount> costs = new List<ResourceAmount>
            {
                new ResourceAmount { Resource = _resource, Amount = 20f }
            };
            Assert.IsTrue(wallet.Spend(costs));
            Assert.AreEqual(30f, wallet.Get("metal"));
        }

        [Test]
        public void Panic_RisesWithoutFood_AndClamps()
        {
            float panic = PanicCalculator.Calculate(0f, 1f, _economy);
            Assert.Greater(panic, 0f);
            Assert.AreEqual(100f, PanicCalculator.Clamp(150f));
            Assert.AreEqual(0f, PanicCalculator.Clamp(-5f));
        }

        [Test]
        public void Reputation_BonusMultiplier_Thresholds()
        {
            Assert.AreEqual(2f, ReputationCalculator.BonusMultiplier(80, _stealth));
            Assert.AreEqual(1f, ReputationCalculator.BonusMultiplier(50, _stealth));
            Assert.AreEqual(0f, ReputationCalculator.BonusMultiplier(29, _stealth));
        }

        [Test]
        public void Detection_FillsWhenVisible_DecaysWhenHidden()
        {
            float visible = DetectionCalculator.UpdateMeter(0f, _stealth.DetectionFillSeconds, true, _stealth);
            Assert.AreEqual(1f, visible, 0.001f);
            float hidden = DetectionCalculator.UpdateMeter(1f, 1f, false, _stealth);
            Assert.Less(hidden, 1f);
        }

        [Test]
        public void Vision_RejectsTargetBehind()
        {
            bool seen = DetectionCalculator.IsInVision(Vector2.zero, Vector2.right, new Vector2(-3f, 0f), _stealth);
            Assert.IsFalse(seen);
        }

        [Test]
        public void DistractionInventory_RespectsMax()
        {
            DistractionInventory inventory = new DistractionInventory(2);
            Assert.IsTrue(inventory.TryPickup());
            Assert.IsTrue(inventory.TryPickup());
            Assert.IsFalse(inventory.TryPickup());
            Assert.IsTrue(inventory.TryThrow());
        }

        [Test]
        public void Fight_QteWindow()
        {
            Assert.IsTrue(FightResolver.IsQteSuccess(0.5f, 0.4f, 0.6f));
            Assert.IsFalse(FightResolver.IsQteSuccess(0.7f, 0.4f, 0.6f));
        }

        [Test]
        public void Tax_ZeroRate_NoWordNoPanic_FullRate_Max()
        {
            Assert.AreEqual(0f, TaxCalculator.WordPerTick(0f, _economy));
            Assert.AreEqual(0f, TaxCalculator.PanicPerTick(0f, _economy));
            Assert.AreEqual(_economy.MaxTaxWordPerTick, TaxCalculator.WordPerTick(100f, _economy), 0.001f);
            Assert.AreEqual(_economy.MaxTaxPanicPerTick, TaxCalculator.PanicPerTick(100f, _economy), 0.001f);
        }

        [Test]
        public void Recipe_CanProcess_RequiresAllInputs()
        {
            ResourceWallet wallet = new ResourceWallet(new EventBus(), new[] { _resource });
            RecipeDataSO recipe = ScriptableObject.CreateInstance<RecipeDataSO>();
            recipe.Inputs = new System.Collections.Generic.List<ResourceAmount>
            {
                new ResourceAmount { Resource = _resource, Amount = 20f }
            };
            Assert.IsTrue(RecipeService.CanProcess(wallet, recipe));
            wallet.Spend("metal", 40f);
            Assert.IsFalse(RecipeService.CanProcess(wallet, recipe));
            Object.DestroyImmediate(recipe);
        }

        [Test]
        public void AirNetwork_CountsOnlyLinkedGroups()
        {
            System.Collections.Generic.List<UnityEngine.Vector2> towers = new System.Collections.Generic.List<UnityEngine.Vector2>
            {
                new UnityEngine.Vector2(0f, 0f), new UnityEngine.Vector2(5f, 0f), new UnityEngine.Vector2(20f, 0f)
            };
            Assert.AreEqual(2, AirNetworkCalculator.CountNetworkedTowers(towers, 7f));
            Assert.AreEqual(0, AirNetworkCalculator.CountNetworkedTowers(towers, 3f));
        }

        [Test]
        public void Riot_TriggersAtThreshold_AndFocusIgnoresResistance()
        {
            Assert.IsFalse(RiotCalculator.ShouldRiot(79f, _economy));
            Assert.IsTrue(RiotCalculator.ShouldRiot(80f, _economy));
            Assert.AreEqual(10f, DroneDamageCalculator.EffectiveDamage(20f, 0.5f, false));
            Assert.AreEqual(20f, DroneDamageCalculator.EffectiveDamage(20f, 0.5f, true));
        }

        [Test]
        public void SaveData_JsonRoundtrip()
        {
            SaveData data = new SaveData { HQHealth = 123f, Reputation = 77, Dissonance = 42f };
            data.ActiveReforms.Add("reform_centralization");
            data.Resources.Add(new ResourceEntry { Id = "metal", Amount = 42f });
            data.Buildings.Add(new BuildingEntry { DataId = "hq", GridX = 8, GridY = 6, Constructed = true });
            SaveData restored = SaveService.Deserialize(SaveService.Serialize(data));
            Assert.AreEqual(123f, restored.HQHealth);
            Assert.AreEqual(77, restored.Reputation);
            Assert.AreEqual(42f, restored.Dissonance);
            Assert.AreEqual("reform_centralization", restored.ActiveReforms[0]);
            Assert.AreEqual("metal", restored.Resources[0].Id);
            Assert.AreEqual("hq", restored.Buildings[0].DataId);
        }

        [Test]
        public void EventBus_PublishReachesSubscriber()
        {
            EventBus bus = new EventBus();
            int received = -1;
            bus.Subscribe<AmbivalentSolipsism.Core.Events.ReputationChangedEvent>(e => received = e.Reputation);
            bus.Publish(new AmbivalentSolipsism.Core.Events.ReputationChangedEvent(66, 5));
            Assert.AreEqual(66, received);
        }
        private AmbivalentSolipsism.Data.ReformDataSO MakeReform(string id, float prodMult)
        {
            AmbivalentSolipsism.Data.ReformDataSO reform = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.ReformDataSO>();
            reform.Id = id; reform.CostWord = 5f; reform.EnactmentSeconds = 0f;
            reform.ProductionMultiplier = prodMult; reform.DissonanceOnContradiction = 30f;
            return reform;
        }

        [Test]
        public void Reform_Contradiction_RaisesDissonance_ExplanationLowersIt()
        {
            ResourceDataSO wordRes = ScriptableObject.CreateInstance<ResourceDataSO>();
            wordRes.Id = "word"; wordRes.StartingAmount = 100f;
            ResourceWallet wallet = new ResourceWallet(new EventBus(), new[] { wordRes });
            AmbivalentSolipsism.Data.ReformSettingsSO settings = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.ReformSettingsSO>();
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.ReformDataSO a = MakeReform("reform_a", 1f);
            AmbivalentSolipsism.Data.ReformDataSO b = MakeReform("reform_b", 1f);
            b.ExplanationVector = AmbivalentSolipsism.Data.SpeechVector.Order;
            a.Contradicts.Add(b); b.Contradicts.Add(a);
            catalog.Reforms = new System.Collections.Generic.List<AmbivalentSolipsism.Data.ReformDataSO> { a, b };
            EventBus bus = new EventBus();
            CognitiveDissonanceService dissonance = new CognitiveDissonanceService(bus);
            ReformService reforms = new ReformService(wallet, catalog, bus, dissonance, settings);
            Assert.IsTrue(reforms.EnactReform("reform_a"));
            Assert.AreEqual(0f, dissonance.Dissonance);
            Assert.IsTrue(reforms.EnactReform("reform_b"));
            Assert.AreEqual(30f, dissonance.Dissonance, 0.001f);
            Assert.AreEqual(1, reforms.UnexplainedContradictions);
            Assert.IsFalse(reforms.TryExplainSpeech("Hope"));
            Assert.IsTrue(reforms.TryExplainSpeech("Order"));
            Assert.AreEqual(0f, dissonance.Dissonance, 0.001f);
            Assert.AreEqual(0, reforms.UnexplainedContradictions);
            Object.DestroyImmediate(a); Object.DestroyImmediate(b);
            Object.DestroyImmediate(catalog); Object.DestroyImmediate(settings); Object.DestroyImmediate(wordRes);
        }

        [Test]
        public void Reform_Prerequisite_Blocks_AndMultiplierCombines()
        {
            ResourceDataSO wordRes = ScriptableObject.CreateInstance<ResourceDataSO>();
            wordRes.Id = "word"; wordRes.StartingAmount = 100f;
            ResourceWallet wallet = new ResourceWallet(new EventBus(), new[] { wordRes });
            AmbivalentSolipsism.Data.ReformSettingsSO settings = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.ReformSettingsSO>();
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.ReformDataSO a = MakeReform("reform_a", 1.5f);
            AmbivalentSolipsism.Data.ReformDataSO b = MakeReform("reform_b", 2f);
            b.Requires.Add(a);
            catalog.Reforms = new System.Collections.Generic.List<AmbivalentSolipsism.Data.ReformDataSO> { a, b };
            EventBus bus = new EventBus();
            ReformService reforms = new ReformService(wallet, catalog, bus, new CognitiveDissonanceService(bus), settings);
            Assert.IsFalse(reforms.EnactReform("reform_b"));
            Assert.IsTrue(reforms.EnactReform("reform_a"));
            Assert.IsTrue(reforms.EnactReform("reform_b"));
            Assert.AreEqual(3f, reforms.ProductionMultiplier, 0.001f);
            Object.DestroyImmediate(a); Object.DestroyImmediate(b);
            Object.DestroyImmediate(catalog); Object.DestroyImmediate(settings); Object.DestroyImmediate(wordRes);
        }


        [Test]
        public void Reform_PerReformExplainability_OverridesGlobalRelief()
        {
            ResourceDataSO wordRes = ScriptableObject.CreateInstance<ResourceDataSO>();
            wordRes.Id = "word"; wordRes.StartingAmount = 100f;
            ResourceWallet wallet = new ResourceWallet(new EventBus(), new[] { wordRes });
            AmbivalentSolipsism.Data.ReformSettingsSO settings = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.ReformSettingsSO>();
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.ReformDataSO a = MakeReform("reform_a", 1f);
            AmbivalentSolipsism.Data.ReformDataSO b = MakeReform("reform_b", 1f);
            b.ExplanationVector = AmbivalentSolipsism.Data.SpeechVector.Order;
            b.Explainability = 10f;
            b.Philosophy = AmbivalentSolipsism.Data.PhilosophyLine.Order;
            a.Contradicts.Add(b); b.Contradicts.Add(a);
            catalog.Reforms = new System.Collections.Generic.List<AmbivalentSolipsism.Data.ReformDataSO> { a, b };
            EventBus bus = new EventBus();
            CognitiveDissonanceService dissonance = new CognitiveDissonanceService(bus);
            ReformService reforms = new ReformService(wallet, catalog, bus, dissonance, settings);
            Assert.IsTrue(reforms.EnactReform("reform_a"));
            Assert.IsTrue(reforms.EnactReform("reform_b"));
            Assert.AreEqual(30f, dissonance.Dissonance, 0.001f);
            Assert.IsTrue(reforms.TryExplainSpeech("Order"));
            Assert.AreEqual(20f, dissonance.Dissonance, 0.001f);
            Object.DestroyImmediate(a); Object.DestroyImmediate(b);
            Object.DestroyImmediate(catalog); Object.DestroyImmediate(settings); Object.DestroyImmediate(wordRes);
        }


        [Test]
        public void Reform_ExplainSpeechFor_ListedReform_BypassesVector()
        {
            ResourceDataSO wordRes = ScriptableObject.CreateInstance<ResourceDataSO>();
            wordRes.Id = "word"; wordRes.StartingAmount = 100f;
            ResourceWallet wallet = new ResourceWallet(new EventBus(), new[] { wordRes });
            AmbivalentSolipsism.Data.ReformSettingsSO settings = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.ReformSettingsSO>();
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.ReformDataSO a = MakeReform("reform_a", 1f);
            AmbivalentSolipsism.Data.ReformDataSO b = MakeReform("reform_b", 1f);
            b.ExplanationVector = AmbivalentSolipsism.Data.SpeechVector.Order;
            a.Contradicts.Add(b); b.Contradicts.Add(a);
            catalog.Reforms = new System.Collections.Generic.List<AmbivalentSolipsism.Data.ReformDataSO> { a, b };
            EventBus bus = new EventBus();
            CognitiveDissonanceService dissonance = new CognitiveDissonanceService(bus);
            ReformService reforms = new ReformService(wallet, catalog, bus, dissonance, settings);
            Assert.IsTrue(reforms.EnactReform("reform_a"));
            Assert.IsTrue(reforms.EnactReform("reform_b"));
            Assert.IsFalse(reforms.TryExplainSpeechFor("Hope", new[] { "reform_unknown" }));
            Assert.IsTrue(reforms.TryExplainSpeechFor("Hope", new[] { "reform_b" }));
            Assert.AreEqual(0f, dissonance.Dissonance, 0.001f);
            Object.DestroyImmediate(a); Object.DestroyImmediate(b);
            Object.DestroyImmediate(catalog); Object.DestroyImmediate(settings); Object.DestroyImmediate(wordRes);
        }

        [Test]
        public void AmbivalentSpeech_ExplainsTwoPairs_AndBurnsOutMore()
        {
            ResourceDataSO wordRes = ScriptableObject.CreateInstance<ResourceDataSO>();
            wordRes.Id = "word"; wordRes.StartingAmount = 200f;
            EventBus bus = new EventBus();
            ResourceWallet wallet = new ResourceWallet(bus, new[] { wordRes });
            AmbivalentSolipsism.Data.ReformSettingsSO settings = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.ReformSettingsSO>();
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.ReformDataSO a = MakeReform("reform_a", 1f);
            AmbivalentSolipsism.Data.ReformDataSO b = MakeReform("reform_b", 1f);
            AmbivalentSolipsism.Data.ReformDataSO c = MakeReform("reform_c", 1f);
            AmbivalentSolipsism.Data.ReformDataSO d = MakeReform("reform_d", 1f);
            b.ExplanationVector = AmbivalentSolipsism.Data.SpeechVector.Order;
            d.ExplanationVector = AmbivalentSolipsism.Data.SpeechVector.Hope;
            a.Contradicts.Add(b); b.Contradicts.Add(a);
            c.Contradicts.Add(d); d.Contradicts.Add(c);
            AmbivalentSolipsism.Data.SpeechDataSO amb = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.SpeechDataSO>();
            amb.Id = "ambivalent"; amb.IsAmbivalent = true;
            amb.Vector = AmbivalentSolipsism.Data.SpeechVector.Hope;
            amb.SecondaryVector = AmbivalentSolipsism.Data.SpeechVector.Order;
            amb.BurnoutGain = 25f; amb.WordGain = 12f;
            catalog.Reforms = new System.Collections.Generic.List<AmbivalentSolipsism.Data.ReformDataSO> { a, b, c, d };
            catalog.Speeches = new System.Collections.Generic.List<AmbivalentSolipsism.Data.SpeechDataSO> { amb };
            CognitiveDissonanceService dissonance = new CognitiveDissonanceService(bus);
            ReformService reforms = new ReformService(wallet, catalog, bus, dissonance, settings);
            reforms.EnactReform("reform_a"); reforms.EnactReform("reform_b");
            reforms.EnactReform("reform_c"); reforms.EnactReform("reform_d");
            Assert.AreEqual(60f, dissonance.Dissonance, 0.001f);
            Assert.AreEqual(2, reforms.UnexplainedContradictions);
            try
            {
                ServiceLocator.Register<AmbivalentSolipsism.Core.Services.IReformService>(reforms);
                PanicService panic = new PanicService(bus, wallet, _economy);
                SpeechService speeches = new SpeechService(wallet, catalog, bus, panic, _economy);
                Assert.IsTrue(speeches.PerformSpeech("ambivalent"));
                Assert.AreEqual(0, reforms.UnexplainedContradictions);
                Assert.AreEqual(0f, dissonance.Dissonance, 0.001f);
                Assert.AreEqual(25f, speeches.Burnout, 0.001f);
            }
            finally { ServiceLocator.Clear(); }
            Object.DestroyImmediate(a); Object.DestroyImmediate(b);
            Object.DestroyImmediate(c); Object.DestroyImmediate(d); Object.DestroyImmediate(amb);
            Object.DestroyImmediate(catalog); Object.DestroyImmediate(settings); Object.DestroyImmediate(wordRes);
        }


        [Test]
        public void Distortion_Level_Thresholds_AndReversible()
        {
            AmbivalentSolipsism.Data.DistortionSettingsSO settings = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.DistortionSettingsSO>();
            Assert.AreEqual(0, DistortionCalculator.Level(0f, settings));
            Assert.AreEqual(0, DistortionCalculator.Level(29f, settings));
            Assert.AreEqual(1, DistortionCalculator.Level(30f, settings));
            Assert.AreEqual(2, DistortionCalculator.Level(50f, settings));
            Assert.AreEqual(3, DistortionCalculator.Level(70f, settings));
            Assert.AreEqual(3, DistortionCalculator.Level(100f, settings));
            // Обратимость: снижение диссонанса возвращает норму без остатка.
            Assert.AreEqual(0, DistortionCalculator.Level(10f, settings));
            Object.DestroyImmediate(settings);
        }


        private AmbivalentSolipsism.Data.FactionDataSO MakeFaction(string id, float start, AmbivalentSolipsism.Data.PhilosophyLine philosophy)
        {
            AmbivalentSolipsism.Data.FactionDataSO faction = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.FactionDataSO>();
            faction.Id = id; faction.StartingInfluence = start; faction.Philosophy = philosophy;
            return faction;
        }

        [Test]
        public void Faction_ReformShifts_AndPhilosophyAlignment()
        {
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.FactionSettingsSO settings = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.FactionSettingsSO>();
            AmbivalentSolipsism.Data.FactionDataSO loyal = MakeFaction("loyalists", 50f, AmbivalentSolipsism.Data.PhilosophyLine.Order);
            AmbivalentSolipsism.Data.FactionDataSO street = MakeFaction("street", 40f, AmbivalentSolipsism.Data.PhilosophyLine.Survival);
            AmbivalentSolipsism.Data.ReformDataSO reform = MakeReform("reform_a", 1f);
            reform.Philosophy = AmbivalentSolipsism.Data.PhilosophyLine.Order;
            reform.FactionShifts.Add(new AmbivalentSolipsism.Data.ReformFactionShift { FactionId = "loyalists", Delta = 10f });
            catalog.Factions = new System.Collections.Generic.List<AmbivalentSolipsism.Data.FactionDataSO> { loyal, street };
            catalog.Reforms = new System.Collections.Generic.List<AmbivalentSolipsism.Data.ReformDataSO> { reform };
            EventBus bus = new EventBus();
            FactionService factions = new FactionService(bus, catalog, settings);
            bus.Publish(new AmbivalentSolipsism.Core.Events.ReformEnactedEvent("reform_a"));
            // Интересы +10 и близость философии +3 (Порядок == Порядок).
            Assert.AreEqual(63f, factions.GetInfluence("loyalists"), 0.001f);
            Assert.AreEqual(40f, factions.GetInfluence("street"), 0.001f);
            Object.DestroyImmediate(loyal); Object.DestroyImmediate(street); Object.DestroyImmediate(reform);
            Object.DestroyImmediate(catalog); Object.DestroyImmediate(settings);
        }

        [Test]
        public void Faction_Clamp_AndSaveRoundtrip()
        {
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.FactionDataSO loyal = MakeFaction("loyalists", 95f, AmbivalentSolipsism.Data.PhilosophyLine.Order);
            catalog.Factions = new System.Collections.Generic.List<AmbivalentSolipsism.Data.FactionDataSO> { loyal };
            EventBus bus = new EventBus();
            FactionService factions = new FactionService(bus, catalog, null);
            factions.ApplyShift("loyalists", 20f);
            Assert.AreEqual(100f, factions.GetInfluence("loyalists"), 0.001f);
            System.Collections.Generic.List<AmbivalentSolipsism.Core.Save.FactionEntry> saved = factions.CaptureEntries();
            factions.ApplyShift("loyalists", -60f);
            Assert.AreEqual(40f, factions.GetInfluence("loyalists"), 0.001f);
            factions.Restore(saved);
            Assert.AreEqual(100f, factions.GetInfluence("loyalists"), 0.001f);
            Object.DestroyImmediate(loyal); Object.DestroyImmediate(catalog);
        }

        [Test]
        public void Dissonance_AboveThreshold_FeedsPanic()
        {
            Assert.AreEqual(0f, AmbivalentSolipsism.Core.DissonanceMath.PanicPerTick(60f, 60f, 1f));
            Assert.AreEqual(1f, AmbivalentSolipsism.Core.DissonanceMath.PanicPerTick(61f, 60f, 1f));
            Assert.AreEqual(100f, AmbivalentSolipsism.Core.DissonanceMath.Clamp(140f));
        }

        private static AmbivalentSolipsism.Data.CodexEntryDataSO MakeCodex(string id, AmbivalentSolipsism.Data.CodexUnlock unlock)
        {
            AmbivalentSolipsism.Data.CodexEntryDataSO entry = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.CodexEntryDataSO>();
            entry.Id = id;
            entry.Title = id;
            entry.Text = "text";
            entry.Unlock = unlock;
            return entry;
        }

        [Test]
        public void Codex_Unlocks_ByEvents_AndRestores()
        {
            EventBus bus = new EventBus();
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.CodexEntryDataSO eStart = MakeCodex("thesis_start", AmbivalentSolipsism.Data.CodexUnlock.OnStart);
            AmbivalentSolipsism.Data.CodexEntryDataSO eReform = MakeCodex("thesis_reform", AmbivalentSolipsism.Data.CodexUnlock.FirstReform);
            AmbivalentSolipsism.Data.CodexEntryDataSO eContr = MakeCodex("thesis_contradiction", AmbivalentSolipsism.Data.CodexUnlock.FirstContradiction);
            AmbivalentSolipsism.Data.CodexEntryDataSO eExpl = MakeCodex("thesis_explanation", AmbivalentSolipsism.Data.CodexUnlock.FirstExplanation);
            AmbivalentSolipsism.Data.CodexEntryDataSO eAmb = MakeCodex("thesis_ambivalent", AmbivalentSolipsism.Data.CodexUnlock.AmbivalentSpeech);
            AmbivalentSolipsism.Data.CodexEntryDataSO eStealth = MakeCodex("thesis_stealth", AmbivalentSolipsism.Data.CodexUnlock.StealthComplete);
            AmbivalentSolipsism.Data.CodexEntryDataSO eHigh = MakeCodex("thesis_crack", AmbivalentSolipsism.Data.CodexUnlock.HighDissonance);
            catalog.Codex = new System.Collections.Generic.List<AmbivalentSolipsism.Data.CodexEntryDataSO> { eStart, eReform, eContr, eExpl, eAmb, eStealth, eHigh };
            AmbivalentSolipsism.Data.SpeechDataSO ambSpeech = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.SpeechDataSO>();
            ambSpeech.Id = "ambivalent"; ambSpeech.IsAmbivalent = true;
            catalog.Speeches = new System.Collections.Generic.List<AmbivalentSolipsism.Data.SpeechDataSO> { ambSpeech };

            CodexService codex = new CodexService(bus, catalog);
            Assert.IsTrue(codex.IsUnlocked("thesis_start"));
            Assert.IsFalse(codex.IsUnlocked("thesis_reform"));

            bus.Publish(new AmbivalentSolipsism.Core.Events.ReformEnactedEvent("reform_any"));
            Assert.IsTrue(codex.IsUnlocked("thesis_reform"));

            bus.Publish(new AmbivalentSolipsism.Core.Events.CognitiveDissonanceChangedEvent(65f, 30f));
            Assert.IsTrue(codex.IsUnlocked("thesis_contradiction"));
            Assert.IsFalse(codex.IsUnlocked("thesis_crack"));

            bus.Publish(new AmbivalentSolipsism.Core.Events.CognitiveDissonanceChangedEvent(75f, 10f));
            Assert.IsTrue(codex.IsUnlocked("thesis_crack"));

            bus.Publish(new AmbivalentSolipsism.Core.Events.ReformExplainedEvent("reform_any", "Hope"));
            Assert.IsTrue(codex.IsUnlocked("thesis_explanation"));

            bus.Publish(new AmbivalentSolipsism.Core.Events.SpeechPerformedEvent("ambivalent", 12f));
            Assert.IsTrue(codex.IsUnlocked("thesis_ambivalent"));

            bus.Publish(new AmbivalentSolipsism.Core.Events.StealthCompletedEvent("ulyanovsk_memory", true, 60));
            Assert.IsTrue(codex.IsUnlocked("thesis_stealth"));

            CodexService restored = new CodexService(bus, catalog);
            restored.Restore(codex.UnlockedIds);
            Assert.IsTrue(restored.IsUnlocked("thesis_stealth"));
            Assert.AreEqual(codex.UnlockedIds.Count, restored.UnlockedIds.Count);

            Object.DestroyImmediate(eStart); Object.DestroyImmediate(eReform);
            Object.DestroyImmediate(eContr); Object.DestroyImmediate(eExpl);
            Object.DestroyImmediate(eAmb); Object.DestroyImmediate(eStealth);
            Object.DestroyImmediate(eHigh); Object.DestroyImmediate(ambSpeech);
            Object.DestroyImmediate(catalog);
        }

        [Test]
        public void Codex_UnlockedEvent_Published_OncePerEntry()
        {
            EventBus bus = new EventBus();
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.CodexEntryDataSO eReform = MakeCodex("thesis_reform", AmbivalentSolipsism.Data.CodexUnlock.FirstReform);
            catalog.Codex = new System.Collections.Generic.List<AmbivalentSolipsism.Data.CodexEntryDataSO> { eReform };
            CodexService codex = new CodexService(bus, catalog);
            int published = 0;
            bus.Subscribe<AmbivalentSolipsism.Core.Events.CodexUnlockedEvent>(e => published++);
            bus.Publish(new AmbivalentSolipsism.Core.Events.ReformEnactedEvent("reform_a"));
            bus.Publish(new AmbivalentSolipsism.Core.Events.ReformEnactedEvent("reform_b"));
            Assert.AreEqual(1, published);
            Assert.IsTrue(codex.IsUnlocked("thesis_reform"));
            Object.DestroyImmediate(eReform);
            Object.DestroyImmediate(catalog);
        }

        private static AmbivalentSolipsism.Data.FinaleSettingsSO MakeFinaleSettings()
        {
            AmbivalentSolipsism.Data.FinaleSettingsSO settings = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.FinaleSettingsSO>();
            settings.DissonanceThreshold = 30f;
            settings.CreditsText = "credits";
            settings.Choices = new System.Collections.Generic.List<AmbivalentSolipsism.Data.FinalChoiceData>
            {
                new AmbivalentSolipsism.Data.FinalChoiceData { Id = "symbiosis", Title = "Симбиоз", MinCodexTheses = 3, DissonanceDelta = -20f, WordDelta = 10f, EchoDelta = 5f },
                new AmbivalentSolipsism.Data.FinalChoiceData { Id = "expansion", Title = "Экспансия", MinWord = 30f, DissonanceDelta = -40f, WordDelta = -20f },
                new AmbivalentSolipsism.Data.FinalChoiceData { Id = "isolation", Title = "Изоляция", DissonanceDelta = -25f }
            };
            return settings;
        }

        [Test]
        public void Finale_AvailableAfterDissonance_ChooseAppliesEffects_Once()
        {
            ServiceLocator.Clear();
            EventBus bus = new EventBus();
            ResourceDataSO word = ScriptableObject.CreateInstance<ResourceDataSO>();
            word.Id = "word"; word.StartingAmount = 40f; word.StorageCap = 0f;
            ResourceDataSO echo = ScriptableObject.CreateInstance<ResourceDataSO>();
            echo.Id = "echo"; echo.StartingAmount = 0f; echo.StorageCap = 0f;
            ResourceWallet wallet = new ResourceWallet(bus, new[] { word, echo });
            ServiceLocator.Register<IEconomyService>(wallet);

            CognitiveDissonanceService dissonance = new CognitiveDissonanceService(bus);
            ServiceLocator.Register<ICognitiveDissonanceService>(dissonance);

            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            AmbivalentSolipsism.Data.CodexEntryDataSO c1 = MakeCodex("thesis_a", AmbivalentSolipsism.Data.CodexUnlock.OnStart);
            AmbivalentSolipsism.Data.CodexEntryDataSO c2 = MakeCodex("thesis_b", AmbivalentSolipsism.Data.CodexUnlock.OnStart);
            AmbivalentSolipsism.Data.CodexEntryDataSO c3 = MakeCodex("thesis_c", AmbivalentSolipsism.Data.CodexUnlock.OnStart);
            catalog.Codex = new System.Collections.Generic.List<AmbivalentSolipsism.Data.CodexEntryDataSO> { c1, c2, c3 };
            CodexService codex = new CodexService(bus, catalog);
            ServiceLocator.Register<ICodexService>(codex);

            AmbivalentSolipsism.Data.FinaleSettingsSO finaleSettings = MakeFinaleSettings();
            catalog.FinaleSettings = finaleSettings;
            FinaleService finale = new FinaleService(bus, catalog);

            Assert.IsFalse(finale.Available);
            Assert.IsFalse(finale.CanChoose("symbiosis"));

            dissonance.Add(35f);
            Assert.IsTrue(finale.Available);
            Assert.IsTrue(finale.CanChoose("symbiosis"));

            Assert.IsTrue(finale.Choose("symbiosis"));
            Assert.AreEqual("symbiosis", finale.ChosenId);
            Assert.AreEqual(50f, wallet.Get("word"), 0.001f);
            Assert.AreEqual(5f, wallet.Get("echo"), 0.001f);
            Assert.AreEqual(15f, dissonance.Dissonance, 0.001f);
            Assert.IsFalse(finale.Choose("expansion"), "Финал выбирается один раз");

            FinaleService restored = new FinaleService(bus, catalog);
            restored.Restore(finale.ChosenId);
            Assert.AreEqual("symbiosis", restored.ChosenId);
            Assert.IsTrue(restored.Available);

            Object.DestroyImmediate(word); Object.DestroyImmediate(echo);
            Object.DestroyImmediate(c1); Object.DestroyImmediate(c2); Object.DestroyImmediate(c3);
            Object.DestroyImmediate(finaleSettings); Object.DestroyImmediate(catalog);
            ServiceLocator.Clear();
        }

        [Test]
        public void Finale_ChoiceBlocked_WhenRequirementsUnmet()
        {
            ServiceLocator.Clear();
            EventBus bus = new EventBus();
            ResourceDataSO word = ScriptableObject.CreateInstance<ResourceDataSO>();
            word.Id = "word"; word.StartingAmount = 10f; word.StorageCap = 0f;
            ResourceDataSO echo = ScriptableObject.CreateInstance<ResourceDataSO>();
            echo.Id = "echo"; echo.StartingAmount = 0f; echo.StorageCap = 0f;
            ResourceWallet wallet = new ResourceWallet(bus, new[] { word, echo });
            ServiceLocator.Register<IEconomyService>(wallet);
            CognitiveDissonanceService dissonance = new CognitiveDissonanceService(bus);
            ServiceLocator.Register<ICognitiveDissonanceService>(dissonance);

            AmbivalentSolipsism.Data.GameDataCatalogSO catalog = ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            catalog.Codex = new System.Collections.Generic.List<AmbivalentSolipsism.Data.CodexEntryDataSO>();
            AmbivalentSolipsism.Data.FinaleSettingsSO finaleSettings = MakeFinaleSettings();
            catalog.FinaleSettings = finaleSettings;
            FinaleService finale = new FinaleService(bus, catalog);

            dissonance.Add(35f);
            Assert.IsTrue(finale.Available);
            Assert.IsFalse(finale.CanChoose("expansion"), "Нужно 30 Слова, есть 10");
            Assert.IsFalse(finale.CanChoose("symbiosis"), "Нужно 3 тезиса кодекса, есть 0");
            Assert.IsFalse(finale.Choose("expansion"));
            Assert.IsTrue(string.IsNullOrEmpty(finale.ChosenId));
            Assert.IsTrue(finale.CanChoose("isolation"));

            Object.DestroyImmediate(word); Object.DestroyImmediate(echo);
            Object.DestroyImmediate(finaleSettings); Object.DestroyImmediate(catalog);
            ServiceLocator.Clear();
        }

        [Test]
        public void AmbivalentZone_InvertsCoverVisibility()
        {
            GameObject go = new GameObject("TestPlayer");
            AmbivalentSolipsism.Stealth.Player.PlayerStealthController player =
                go.AddComponent<AmbivalentSolipsism.Stealth.Player.PlayerStealthController>();
            player.SetSettings(_stealth);
            Assert.IsFalse(player.IsHidden);
            player.EnterCover();
            Assert.IsTrue(player.IsHidden);
            player.EnterAmbivalentZone();
            Assert.IsTrue(player.InAmbivalentZone);
            Assert.IsFalse(player.IsHidden, "В амбивалентной зоне укрытие выдаёт игрока");
            player.ExitCover();
            Assert.IsTrue(player.IsHidden, "В амбивалентной зоне открытое место прячет игрока");
            player.ExitAmbivalentZone();
            Assert.IsFalse(player.IsHidden);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void CrisisLoop_StealthCompletion_ThenReform_AppliesWordBonus()
        {
            ServiceLocator.Clear();
            EventBus bus = new EventBus();
            ResourceDataSO word = ScriptableObject.CreateInstance<ResourceDataSO>();
            word.Id = "word";
            word.StartingAmount = 0f;
            word.StorageCap = 0f;
            ResourceWallet wallet = new ResourceWallet(bus, new[] { word });
            ServiceLocator.Register<IEconomyService>(wallet);

            AmbivalentSolipsism.Data.StealthMissionDataSO mission =
                ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.StealthMissionDataSO>();
            mission.Id = "ulyanovsk_memory";
            mission.WordBonus = 10f;
            AmbivalentSolipsism.Data.GameDataCatalogSO catalog =
                ScriptableObject.CreateInstance<AmbivalentSolipsism.Data.GameDataCatalogSO>();
            catalog.StealthMissions = new System.Collections.Generic.List<AmbivalentSolipsism.Data.StealthMissionDataSO> { mission };

            GameModeController modes = new GameModeController(bus, null, "L01", "L02");
            CrisisLoopController crisis = new CrisisLoopController(bus, modes, catalog);

            modes.SwitchTo(GameMode.Stealth);
            Assert.AreEqual(CrisisPhase.Infiltration, crisis.Phase, "Переход в стелс должен сам открыть проникновение");

            bus.Publish(new AmbivalentSolipsism.Core.Events.StealthCompletedEvent("ulyanovsk_memory", true, 90));
            Assert.AreEqual(CrisisPhase.Reform, crisis.Phase);
            Assert.AreEqual(GameMode.Strategy, modes.CurrentMode);

            bus.Publish(new AmbivalentSolipsism.Core.Events.ReformEnactedEvent("reform_any"));
            Assert.AreEqual(CrisisPhase.Consolidation, crisis.Phase);
            Assert.AreEqual(20f, wallet.Get("word"), 0.001f, "Репутация 90 должна удвоить бонус Слова");

            Object.DestroyImmediate(word);
            Object.DestroyImmediate(mission);
            Object.DestroyImmediate(catalog);
            ServiceLocator.Clear();
        }

    }
}
