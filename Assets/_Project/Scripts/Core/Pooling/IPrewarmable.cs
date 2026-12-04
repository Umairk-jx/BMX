namespace BMX.Core.Pooling
{
    /// <summary>Prewarm hook: the scene loader calls it once the scene is ready, while the loading screen is still up.</summary>
    public interface IPrewarmable
    {
        void Prewarm();
    }
}
