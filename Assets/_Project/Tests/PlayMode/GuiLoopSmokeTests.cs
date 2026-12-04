using System;
using System.Collections;
using System.IO;
using BMX.App.Boot;
using BMX.Core.Save;
using BMX.Gameplay.Race;
using BMX.UI.Menu;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace BMX.Tests
{
    /// <summary>
    /// Step 46 smoke tests of the whole GUI loop from Boot.unity (must be in the Build Profile), with a scripted player input and
    /// GameRoot's EditorFakeAds (succeeding). Buttons are tapped through their onClick, found by the names the layout builders give them.
    /// The race is shortened by respawning the player just before the finish (with a long grace). The real save file is moved aside
    /// for the run (each test starts from a fresh save) and put back afterwards.
    /// </summary>
    public sealed class GuiLoopSmokeTests
    {
        private const string BootScene = "Boot";
        private const float Timeout = 40f;
        private const float FinishRunUp = 20f;
        private const float LongGrace = 60f;

        private static readonly string[] SaveFiles =
        {
            JsonSaveService.DefaultFileName, JsonSaveService.DefaultFileName + ".bak", JsonSaveService.DefaultFileName + ".tmp",
        };

        private readonly ScriptedRiderInput _input = new ScriptedRiderInput();
        private string _backupFolder;

        private static GameRoot Root => GameRoot.Instance;

        [OneTimeSetUp]
        public void BackUpSave()
        {
            _backupFolder = Path.Combine(Path.GetTempPath(), "BMX_SmokeTestSave_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_backupFolder);
            foreach (string file in SaveFiles)
            {
                string path = Path.Combine(Application.persistentDataPath, file);
                if (File.Exists(path)) File.Copy(path, Path.Combine(_backupFolder, file), true);
            }
        }

        [OneTimeTearDown]
        public void RestoreSave()
        {
            DeleteSave();
            foreach (string file in SaveFiles)
            {
                string backup = Path.Combine(_backupFolder, file);
                if (File.Exists(backup)) File.Copy(backup, Path.Combine(Application.persistentDataPath, file), true);
            }

            Directory.Delete(_backupFolder, true);
        }

        [UnitySetUp]
        public IEnumerator StartAtMain()
        {
            DeleteSave();
            _input.Throttle = true;
            _input.Steer = 0f;
            SceneManager.LoadScene(BootScene, LoadSceneMode.Single);
            yield return WaitFor(() => Root != null && Root.IsReady, "GameRoot");
            Root.PlayerInputOverride = () => _input;
            yield return WaitFor(MainScreenShown, "Main Screen");
        }

        [UnityTearDown]
        public IEnumerator DestroyGameRoot()
        {
            Time.timeScale = 1f;
            if (Root != null) Object.Destroy(Root.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Finish_LevelComplete_CoinsBanked_Home()
        {
            int coinsBefore = Root.Wallet.Coins;
            yield return PlayToRacing();

            yield return RideToFinish();
            yield return WaitForButton("HomeButton");
            int banked = Root.Wallet.Coins - coinsBefore;
            Assert.Greater(banked, 0, "Finishing should bank coins.");

            yield return Click("HomeButton");
            yield return WaitFor(MainScreenShown, "Main Screen after Home");
            Assert.AreEqual(coinsBefore + banked, Root.Wallet.Coins, "Banked coins should be kept on Main.");
        }

        [UnityTest]
        public IEnumerator Crash_LevelFail_NoThanks_LosesOneLife_Home()
        {
            int livesBefore = Root.Lives.Current;
            yield return PlayToRacing();

            Race().PlayerBike.Crash();
            yield return WaitFor(() => Race().Race.Phase == RacePhase.Failed, "Level Fail");
            yield return Click("NoThanksButton");
            yield return WaitFor(() => Root.Lives.Current == livesBefore - 1, "one life lost");

            yield return Click("HomeButton");
            yield return WaitFor(MainScreenShown, "Main Screen after Home");
            Assert.AreEqual(livesBefore - 1, Root.Lives.Current);
        }

        [UnityTest]
        public IEnumerator Crash_Revive_Finish()
        {
            int livesBefore = Root.Lives.Current;
            yield return PlayToRacing();

            Race().PlayerBike.Crash();
            yield return WaitFor(() => Race().Race.Phase == RacePhase.Failed, "Level Fail");
            yield return Click("ReviveButton");
            yield return WaitFor(() => Race().Race.Phase == RacePhase.Racing, "racing again after Revive");
            Assert.IsFalse(Race().Race.CanRevive, "Revive is once per race.");

            yield return RideToFinish();
            yield return WaitForButton("HomeButton");
            Assert.AreEqual(livesBefore, Root.Lives.Current, "Revive must not cost a life.");

            yield return Click("HomeButton");
            yield return WaitFor(MainScreenShown, "Main Screen after Home");
        }

        private IEnumerator PlayToRacing()
        {
            yield return Click("PlayButton");
            yield return WaitFor(() => Race() != null && Race().IsBuilt, "race scene");
            yield return WaitFor(() => Race().Race.Phase == RacePhase.Intro || Race().Race.Phase == RacePhase.Racing, "intro");
            Race().Race.RequestStart();
            yield return WaitFor(() => Race().Race.Phase == RacePhase.Racing, "racing");
        }

        /// <summary>Puts the player just before the line (protected from obstacles) and lets the scripted throttle finish the race.</summary>
        private static IEnumerator RideToFinish()
        {
            RaceInstaller race = Race();
            race.PlayerBike.Revive(Mathf.Max(0f, race.Race.FinishDistance - FinishRunUp), 0f, LongGrace);
            yield return WaitFor(() => race.Race.Phase == RacePhase.Finished, "finish");
        }

        private static RaceInstaller Race() => Object.FindAnyObjectByType<RaceInstaller>();

        private static bool MainScreenShown()
        {
            MainScreenView view = Object.FindAnyObjectByType<MainScreenView>();
            return view != null && view.isActiveAndEnabled && FindButton("PlayButton") != null;
        }

        private static Button FindButton(string name)
        {
            Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsSortMode.None);
            for (int i = 0; i < buttons.Length; i++)
                if (buttons[i].name == name && buttons[i].isActiveAndEnabled && buttons[i].IsInteractable()) return buttons[i];
            return null;
        }

        private static IEnumerator WaitForButton(string name) => WaitFor(() => FindButton(name) != null, $"button '{name}'");

        private static IEnumerator Click(string name)
        {
            yield return WaitForButton(name);
            FindButton(name).onClick.Invoke();
            yield return null;
        }

        private static IEnumerator WaitFor(Func<bool> condition, string what)
        {
            float end = Time.realtimeSinceStartup + Timeout;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail($"Timed out after {Timeout} s waiting for {what}.");
                yield return null;
            }
        }

        private static void DeleteSave()
        {
            foreach (string file in SaveFiles)
            {
                string path = Path.Combine(Application.persistentDataPath, file);
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }
}
