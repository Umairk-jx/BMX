namespace BMX.Core.Scenes
{
    /// <summary>Full-screen cover shown by the scene loader while a scene loads and builds.</summary>
    public interface ILoadingScreen
    {
        void Show();

        /// <summary>0..1.</summary>
        void SetProgress(float progress);

        void Hide();
    }
}
