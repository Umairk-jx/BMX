using System.Collections.Generic;
using BMX.Core.Save;
using BMX.Meta.Economy;
using BMX.Meta.Upgrades;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace BMX.Tests
{
    public sealed class UpgradeServiceTests
    {
        private readonly List<Object> _created = new List<Object>();
        private SaveData _data;
        private InMemorySaveService _save;
        private Wallet _wallet;

        [SetUp]
        public void SetUp()
        {
            _data = new SaveData();
            _save = new InMemorySaveService();
            _wallet = new Wallet(_data, _save);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object asset in _created) Object.DestroyImmediate(asset);
            _created.Clear();
        }

        private UpgradeBranchDefinition Branch(UpgradeBranch branch, params (int cost, float delta)[] steps)
        {
            var definition = ScriptableObject.CreateInstance<UpgradeBranchDefinition>();
            _created.Add(definition);

            var serialized = new SerializedObject(definition);
            serialized.FindProperty("_branch").enumValueIndex = (int)branch;
            SerializedProperty array = serialized.FindProperty("_steps");
            array.arraySize = steps.Length;
            for (int i = 0; i < steps.Length; i++)
            {
                SerializedProperty step = array.GetArrayElementAtIndex(i);
                step.FindPropertyRelative("_cost").intValue = steps[i].cost;
                step.FindPropertyRelative("_statDelta").floatValue = steps[i].delta;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }

        private UpgradeService Create(params UpgradeBranchDefinition[] branches) => new UpgradeService(branches, _data, _save, _wallet);

        private UpgradeService CreateTires() => Create(Branch(UpgradeBranch.Tires, (100, 0.5f), (250, 0.25f)));

        [Test]
        public void Fresh_LevelZero_NextCostIsFirstStep()
        {
            UpgradeService service = CreateTires();
            Assert.AreEqual(0, service.GetLevel(UpgradeBranch.Tires));
            Assert.AreEqual(2, service.GetMaxLevel(UpgradeBranch.Tires));
            Assert.AreEqual(100, service.GetNextCost(UpgradeBranch.Tires));
            Assert.IsFalse(service.IsMaxed(UpgradeBranch.Tires));
        }

        [Test]
        public void TryBuy_Affordable_SpendsRaisesLevelAndSaves()
        {
            UpgradeService service = CreateTires();
            UpgradeBranch changed = UpgradeBranch.Nitro;
            service.Changed += branch => changed = branch;
            _wallet.Add(120);

            Assert.IsTrue(service.TryBuy(UpgradeBranch.Tires));
            Assert.AreEqual(1, service.GetLevel(UpgradeBranch.Tires));
            Assert.AreEqual(20, _wallet.Coins);
            SaveData saved = _save.Load();
            Assert.AreEqual(1, saved.GetUpgradeLevel(UpgradeBranchIds.Tires));
            Assert.AreEqual(20, saved.Coins);
            Assert.AreEqual(UpgradeBranch.Tires, changed);
            Assert.AreEqual(250, service.GetNextCost(UpgradeBranch.Tires));
        }

        [Test]
        public void TryBuy_Unaffordable_NoChange()
        {
            UpgradeService service = CreateTires();
            bool raised = false;
            service.Changed += _ => raised = true;
            _wallet.Add(99);

            Assert.IsFalse(service.CanBuy(UpgradeBranch.Tires));
            Assert.IsFalse(service.TryBuy(UpgradeBranch.Tires));
            Assert.AreEqual(0, service.GetLevel(UpgradeBranch.Tires));
            Assert.AreEqual(99, _wallet.Coins);
            Assert.IsFalse(raised);
        }

        [Test]
        public void Maxed_CannotBuy_CostMinusOne()
        {
            UpgradeService service = CreateTires();
            _wallet.Add(1000);
            Assert.IsTrue(service.TryBuy(UpgradeBranch.Tires));
            Assert.IsTrue(service.TryBuy(UpgradeBranch.Tires));

            Assert.IsTrue(service.IsMaxed(UpgradeBranch.Tires));
            Assert.AreEqual(-1, service.GetNextCost(UpgradeBranch.Tires));
            Assert.IsFalse(service.CanBuy(UpgradeBranch.Tires));
            Assert.IsFalse(service.TryBuy(UpgradeBranch.Tires));
            Assert.AreEqual(650, _wallet.Coins);
        }

        [Test]
        public void PreviewStats_SumsDeltas_NextIncludesNextStep()
        {
            UpgradeService service = CreateTires();
            UpgradePreview preview = service.PreviewStats(UpgradeBranch.Tires);
            Assert.AreEqual(0f, preview.Current, 1e-5f);
            Assert.AreEqual(0.5f, preview.Next, 1e-5f);

            _wallet.Add(1000);
            service.TryBuy(UpgradeBranch.Tires);
            preview = service.PreviewStats(UpgradeBranch.Tires);
            Assert.AreEqual(0.5f, preview.Current, 1e-5f);
            Assert.AreEqual(0.75f, preview.Next, 1e-5f);
            Assert.AreEqual(0.25f, preview.Gain, 1e-5f);

            service.TryBuy(UpgradeBranch.Tires);
            preview = service.PreviewStats(UpgradeBranch.Tires);
            Assert.IsTrue(preview.IsMaxed);
            Assert.AreEqual(preview.Current, preview.Next, 1e-5f);
        }

        [Test]
        public void Levels_SurviveNewService_AndClampToMax()
        {
            _data.SetUpgradeLevel(UpgradeBranchIds.Tires, 9);
            UpgradeService service = CreateTires();
            Assert.AreEqual(2, service.GetLevel(UpgradeBranch.Tires));

            _data.SetUpgradeLevel(UpgradeBranchIds.Tires, 1);
            Assert.AreEqual(1, CreateTires().GetLevel(UpgradeBranch.Tires));
        }

        [Test]
        public void MissingBranch_ReadsLevelZeroAndMaxed()
        {
            UpgradeService service = CreateTires();
            _wallet.Add(1000);

            Assert.IsFalse(service.Has(UpgradeBranch.Nitro));
            Assert.AreEqual(0, service.GetLevel(UpgradeBranch.Nitro));
            Assert.IsTrue(service.IsMaxed(UpgradeBranch.Nitro));
            Assert.IsFalse(service.TryBuy(UpgradeBranch.Nitro));
            Assert.AreEqual(0f, service.PreviewStats(UpgradeBranch.Nitro).Next);
        }

        [Test]
        public void Branches_AreIndependent()
        {
            UpgradeService service = Create(
                Branch(UpgradeBranch.Tires, (100, 1f)),
                Branch(UpgradeBranch.Body, (50, 2f)),
                Branch(UpgradeBranch.Nitro, (10, 0.5f)));
            _wallet.Add(60);

            Assert.IsTrue(service.TryBuy(UpgradeBranch.Body));
            Assert.IsTrue(service.TryBuy(UpgradeBranch.Nitro));
            Assert.AreEqual(0, service.GetLevel(UpgradeBranch.Tires));
            Assert.AreEqual(1, service.GetLevel(UpgradeBranch.Body));
            Assert.AreEqual(1, service.GetLevel(UpgradeBranch.Nitro));
            Assert.AreEqual(0, _wallet.Coins);
        }

        [Test]
        public void DuplicateBranch_FirstKept_Warns()
        {
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("two definitions"));
            UpgradeService service = Create(Branch(UpgradeBranch.Body, (10, 1f)), Branch(UpgradeBranch.Body, (99, 5f), (99, 5f)));
            Assert.AreEqual(1, service.GetMaxLevel(UpgradeBranch.Body));
        }

        [Test]
        public void FreeStep_BuysWithoutCoins()
        {
            UpgradeService service = Create(Branch(UpgradeBranch.Nitro, (0, 1f)));
            Assert.IsTrue(service.CanBuy(UpgradeBranch.Nitro));
            Assert.IsTrue(service.TryBuy(UpgradeBranch.Nitro));
            Assert.AreEqual(1, _data.GetUpgradeLevel(UpgradeBranchIds.Nitro));
        }
    }
}
