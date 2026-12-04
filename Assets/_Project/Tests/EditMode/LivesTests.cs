using System;
using BMX.Core.Save;
using BMX.Core.Timing;
using BMX.Meta.Lives;
using NUnit.Framework;
using UnityEngine;

namespace BMX.Tests
{
    public sealed class LivesTests
    {
        private sealed class FakeTime : ITimeSource
        {
            public DateTime Now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);

            public float Time => 0f;
            public float DeltaTime => 0f;
            public float UnscaledTime => 0f;
            public DateTime UtcNow => Now;

            public void Advance(double seconds) => Now = Now.AddSeconds(seconds);
        }

        private const int Max = 3;
        private const float Refill = 900f;

        private FakeTime _time;
        private InMemorySaveService _save;
        private SaveData _data;

        [SetUp]
        public void SetUp()
        {
            _time = new FakeTime();
            _save = new InMemorySaveService();
            _data = new SaveData();
        }

        private Lives Create(SaveData data) => new Lives(Max, Refill, data, _save, _time);

        [Test]
        public void FreshSave_IsFull_NoTimer()
        {
            Lives lives = Create(_data);

            Assert.AreEqual(Max, lives.Current);
            Assert.IsTrue(lives.IsFull);
            Assert.AreEqual(0f, lives.SecondsToNextLife);
        }

        [Test]
        public void Consume_FromFull_StartsTimer_AndSaves()
        {
            Lives lives = Create(_data);
            int changed = 0;
            lives.Changed += () => changed++;

            Assert.IsTrue(lives.Consume());
            Assert.AreEqual(2, lives.Current);
            Assert.AreEqual(Refill, lives.SecondsToNextLife, 0.01f);
            Assert.AreEqual(2, _save.Load().Lives);
            Assert.AreEqual(1, changed);
        }

        [Test]
        public void Consume_AtZero_ReturnsFalse_NoChange()
        {
            Lives lives = Create(_data);
            for (int i = 0; i < Max; i++) Assert.IsTrue(lives.Consume());
            int changed = 0;
            lives.Changed += () => changed++;

            Assert.IsFalse(lives.Consume());
            Assert.AreEqual(0, lives.Current);
            Assert.AreEqual(0, changed);
        }

        [Test]
        public void Refill_NotBeforePeriod_ThenOneLife()
        {
            Lives lives = Create(_data);
            lives.Consume();

            _time.Advance(Refill - 1);
            lives.Tick();
            Assert.AreEqual(2, lives.Current);
            Assert.AreEqual(1f, lives.SecondsToNextLife, 0.01f);

            _time.Advance(1);
            lives.Tick();
            Assert.AreEqual(3, lives.Current);
            Assert.AreEqual(0f, lives.SecondsToNextLife);
        }

        [Test]
        public void Refill_AcrossRestart_KeepsPartialProgress()
        {
            Lives lives = Create(_data);
            lives.Consume();
            lives.Consume();
            lives.Consume();

            _time.Advance(Refill * 2 + 100);
            Lives restarted = Create(_save.Load());

            Assert.AreEqual(2, restarted.Current);
            Assert.AreEqual(Refill - 100, restarted.SecondsToNextLife, 0.01f);
        }

        [Test]
        public void Refill_CapsAtMax_AndNextConsumeRestartsTimerFromNow()
        {
            Lives lives = Create(_data);
            lives.Consume();

            _time.Advance(Refill * 10);
            lives.Tick();
            Assert.AreEqual(Max, lives.Current);

            Assert.IsTrue(lives.Consume());
            Assert.AreEqual(Refill, lives.SecondsToNextLife, 0.01f);
        }

        [Test]
        public void ClockMovedBack_RestartsPeriod_NoRefill()
        {
            Lives lives = Create(_data);
            lives.Consume();

            _time.Advance(-3600);
            lives.Tick();

            Assert.AreEqual(2, lives.Current);
            Assert.AreEqual(Refill, lives.SecondsToNextLife, 0.01f);
        }

        [Test]
        public void SavedAboveMax_ClampedToMax()
        {
            _data.Lives = Max + 2;
            Assert.AreEqual(Max, Create(_data).Current);
            Assert.AreEqual(Max, _data.Lives);
        }

        [Test]
        public void Tick_WhileRefilling_RaisesChanged_WhenFull_Silent()
        {
            Lives lives = Create(_data);
            int changed = 0;
            lives.Changed += () => changed++;

            lives.Tick();
            Assert.AreEqual(0, changed);

            lives.Consume();
            changed = 0;
            lives.Tick();
            Assert.AreEqual(1, changed);
        }

        [Test]
        public void MigrationV1_AddsFullLives()
        {
            var migration = new SaveMigrationV1Lives();

            SaveData migrated = JsonUtility.FromJson<SaveData>(migration.Migrate("{\"_version\":1,\"_coins\":40}"));
            Assert.AreEqual(SaveData.FullLives, migrated.Lives);
            Assert.AreEqual(40, migrated.Coins);
            Assert.AreEqual(SaveData.FullLives, JsonUtility.FromJson<SaveData>(migration.Migrate("{ }")).Lives);
            Assert.AreEqual(Max, Create(migrated).Current);
        }
    }
}
