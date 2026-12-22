using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using cohtml.Net;
using Colossal.Core;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Game.UI;
using Game.UI.InGame;
using UnityEngine;

namespace CS2ContinueAll
{
    public sealed class Mod : IMod
    {
        private const string DismissEvent = "EH_ContinueAll_DismissQueuedErrors";
        private const string RemoveButton =
            "(function () { var button = document.getElementById('eh-continue-all-errors');" +
            "if (button) button.parentNode.removeChild(button); })();";
        private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic;

        private GameManager manager;
        private SkipSignaturePopupsSystem signaturePopups;
        private Guid updater;
        private View view;
        private BoundEventHandle dismissHandler;
        private string script;
        private float nextScan;
        private bool buttonMayExist;

        private delegate bool TryReadError(out string error);
        private TryReadError tryReadError;

        public void OnLoad(UpdateSystem updateSystem)
        {
            using (var reader = new StreamReader(
                typeof(Mod).Assembly.GetManifestResourceStream("ContinueAll.js")))
            {
                script = reader.ReadToEnd();
            }

            manager = GameManager.instance;
            updater = MainThreadDispatcher.RegisterUpdater(UpdateButton);

            updateSystem.UpdateBefore<SkipSignaturePopupsSystem, SignatureBuildingUISystem>(
                SystemUpdatePhase.UIUpdate);
            signaturePopups = updateSystem.World.GetExistingSystemManaged<SkipSignaturePopupsSystem>();
            signaturePopups.Enabled = true;
        }

        private bool UpdateButton()
        {
            if (Time.realtimeSinceStartup < nextScan)
                return false;
            nextScan = Time.realtimeSinceStartup + 0.2f;

            if (view == null)
            {
                var ui = manager.userInterface;
                var currentView = ui?.view?.View;
                if (currentView == null || ui.WaitForBindings().Status != TaskStatus.RanToCompletion)
                    return false;

                var appBindings = ui.GetType().GetProperty("appBindings", Members | BindingFlags.Instance)
                    ?.GetValue(ui);
                var errorDialogs = FindErrorManager(appBindings?.GetType(), appBindings)
                    ?? FindErrorManager(ui.GetType(), ui)
                    ?? FindErrorManager(manager.GetType(), manager)
                    ?? FindErrorManager(typeof(ErrorDialogManager), null);
                if (errorDialogs == null)
                {
                    Debug.Log("[Continue All] Could not find the game's error dialog manager.");
                    return true;
                }

                // Some game builds expose this queue check. The UI checks the dialog itself too.
                var check = errorDialogs.GetType().GetMethod("TryGetFirstError",
                    Members | BindingFlags.Instance | BindingFlags.Static, null,
                    new[] { typeof(string).MakeByRefType() }, null);
                if (check != null && check.ReturnType == typeof(bool))
                {
                    tryReadError = (TryReadError)(check.IsStatic
                        ? check.CreateDelegate(typeof(TryReadError))
                        : check.CreateDelegate(typeof(TryReadError), errorDialogs));
                }

                dismissHandler = currentView.RegisterForEvent(
                    DismissEvent, (Action)(() => errorDialogs.DismissAllErrors()));
                view = currentView;
            }

            if (tryReadError != null && !tryReadError(out _))
            {
                if (buttonMayExist)
                {
                    view.ExecuteScript(RemoveButton);
                    buttonMayExist = false;
                }
                return false;
            }

            view.ExecuteScript(script);
            buttonMayExist = true;
            return false;
        }

        private static ErrorDialogManager FindErrorManager(Type ownerType, object owner)
        {
            if (owner is ErrorDialogManager errorManager)
                return errorManager;

            var flags = Members | BindingFlags.Static;
            if (owner != null)
                flags |= BindingFlags.Instance;

            for (var type = ownerType; type != null; type = type.BaseType)
            {
                foreach (var field in type.GetFields(flags | BindingFlags.DeclaredOnly))
                {
                    if (typeof(ErrorDialogManager).IsAssignableFrom(field.FieldType) &&
                        field.GetValue(owner) is ErrorDialogManager queuedErrors)
                        return queuedErrors;
                }
                foreach (var property in type.GetProperties(flags | BindingFlags.DeclaredOnly))
                {
                    if (typeof(ErrorDialogManager).IsAssignableFrom(property.PropertyType) &&
                        property.CanRead && property.GetIndexParameters().Length == 0 &&
                        property.GetValue(owner) is ErrorDialogManager queuedErrors)
                        return queuedErrors;
                }
            }
            return null;
        }

        public void OnDispose()
        {
            if (signaturePopups != null && signaturePopups.World != null && signaturePopups.World.IsCreated)
                signaturePopups.Enabled = false;

            if (manager == null)
                return;

            MainThreadDispatcher.UnregisterUpdater(updater);
            if (view != null && ReferenceEquals(view, manager.userInterface?.view?.View))
            {
                view.ExecuteScript(RemoveButton);
                view.UnregisterFromEvent(dismissHandler);
            }
        }
    }
}
