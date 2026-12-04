namespace BMX.Core.Scenes
{
    /// <summary>Implemented by a scene's installer: the loading screen stays up until every one in the scene is ready.</summary>
    public interface ISceneReady
    {
        /// <summary>True once the scene finished building (or failed and logged why).</summary>
        bool IsReady { get; }
    }
}
