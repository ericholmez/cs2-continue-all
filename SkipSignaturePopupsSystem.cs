using Game;
using Game.SceneFlow;
using Game.UI.InGame;

namespace CS2ContinueAll
{
    public sealed partial class SkipSignaturePopupsSystem : GameSystemBase
    {
        private SignatureBuildingUISystem popups;

        protected override void OnCreate()
        {
            base.OnCreate();
            popups = World.GetOrCreateSystemManaged<SignatureBuildingUISystem>();
        }

        protected override void OnUpdate()
        {
            // SkipUpdate applies to just the next UI pass. The game still processes
            // the unlocks, but their entities never enter the pop-up queue.
            if (GameManager.instance.gameMode == GameMode.Game)
                popups.SkipUpdate();
        }
    }
}
