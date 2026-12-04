using UnityEditor;
using UnityEngine;

namespace BMX.Editor.UI
{
    /// <summary>D22: component context menu (⋮) entries for any View, including Views that have their own inspector.</summary>
    internal static class ViewAutoBindMenu
    {
        private const string BindPath = "CONTEXT/MonoBehaviour/Auto-Bind";
        private const string CreatePath = "CONTEXT/MonoBehaviour/Auto-Bind + Create Missing";

        [MenuItem(BindPath)]
        private static void Bind(MenuCommand command) => Run(command, false);

        [MenuItem(CreatePath)]
        private static void BindAndCreate(MenuCommand command) => Run(command, true);

        [MenuItem(BindPath, true)]
        private static bool CanBind(MenuCommand command) => IsEditableView(command);

        [MenuItem(CreatePath, true)]
        private static bool CanBindAndCreate(MenuCommand command) => IsEditableView(command);

        private static bool IsEditableView(MenuCommand command) =>
            !Application.isPlaying && command.context is MonoBehaviour view && ViewAutoBinder.IsView(view.GetType());

        private static void Run(MenuCommand command, bool createMissing)
        {
            var view = (MonoBehaviour)command.context;
            ViewAutoBinder.Bind(view, createMissing).Log($"Auto-Bind '{view.name}' ({view.GetType().Name})", view);
        }
    }
}
