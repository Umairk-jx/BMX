namespace BMX.Gameplay.Nitro
{
    /// <summary>Decides whether nitro fires when a grounded bike crosses a boost pad (D15).</summary>
    public interface INitroTrigger
    {
        /// <summary>Returns true when nitro fired; false means the pad gives its fallback boost.</summary>
        bool TryFireOnPad(NitroTank tank);
    }
}
