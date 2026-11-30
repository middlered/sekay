// Sekai.StoryUnlockConfirmDialog
namespace Sekai;

class StoryUnlockConfirmDialog
{
    public StoryUnlockConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void CloseAnimation()
    {
        DialogBase.CloseAnimation(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        TailCall(Unresolved);
    }

    private bool CreateItems(Transform parent, UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B4;
        UserResourcePriceCell.Setup(/* … */);
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
        goto B12;
        goto B6;

    B6:
        // cmp w1, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetReleaseType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B7;
        goto B6;

    B5:

    B6:
        System.Enum.ToString(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;
    }

    private void LoadItems(UserResource[] resources)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        StoryUnlockConfirmDialog.CreateItems(/* … */);
        // tst w24, #0xff
        // cmp x22, x8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        Utility.UserResourceUtility.CreateSideStoryReleaseTicketUserResource(/* … */);
        StoryUnlockConfirmDialog.CreateItems(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x20 == 0) goto B2;
        StoryUnlockConfirmDialog.GetReleaseType(/* … */);
        CallIndirect(x8);

    B2:
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    protected override void OnClosed()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsEpisodeCharacterGroup.Dispose);

    B2:
        UnresolvedCall();
    }

    private void OnJumpToShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnSelectedIndexChanged(int index)
    {
        TailCall(Sekai.StoryUnlockConfirmDialog.UpdatePositiveButton);
    }

    public override void Open()
    {
        return;
    }

    public void SetWordingEpisodeUnlockConfirmText(CardEpisodePartType cardEpisodePartType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B7;
        if (w21 != 0) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:

    B10:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B11:
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B13:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        Common2ButtonDialog.SetWordingText(/* … */);
        return;

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B17:
        if (w8 == 0) goto B26;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Setup(UserResource[] resources, MasterReleaseCondition masterReleaseCondition, EpisodeStatusReason[] episodeStatusReasons, EpisodeStatus episodeStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        StoryUnlockConfirmDialog.SetupPartsCell(/* … */);
        if (x23 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        StoryUnlockConfirmDialog.CreateItems(/* … */);
        // tst w27, #0xff
        // cmp x25, x8
        if (ArmCondition.LT) goto B5;

    B7:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        Utility.UserResourceUtility.CreateSideStoryReleaseTicketUserResource(/* … */);
        StoryUnlockConfirmDialog.CreateItems(/* … */);
        if (x22 == 0) goto B17;
        if (w8 == 0) goto B12;
        if (x23 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x23 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Array.Exists<__Il2CppFullySharedGenericType>(/* … */);

    B17:
        if (x21 == 0) goto B36;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0
        if (x0 == 0) goto B37;

    B19:
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w23 & (1UL << 0)) == 0) goto B27;
        if (x21 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B42;
        UI.UIPartsReleaseConditionsBalloon.Setup(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B38;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x0 == 0) goto B38;
        UI.UIPartsReleaseConditionsBalloon.Setup(/* … */);
        if (x0 == 0) goto B38;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x21 == 0) goto B38;
        CallIndirect(x8);
        StoryUnlockConfirmDialog.UpdatePositiveButton(/* … */);
        return;

    B36:
        if (x0 != 0) goto B19;

    B37:
        UnresolvedCall();
        goto B66;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B66;

    B40:
        UnresolvedCall();
        goto B66;

    B41:
        UnresolvedCall();
        goto B66;

    B42:
        UnresolvedCall();
        goto B66;

    B43:
        UnresolvedCall();
        goto B66;

    B44:
        UnresolvedCall();
        goto B66;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CP.LogUtility.LogException(/* … */);
        goto B27;

    B65:
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask Setup(StoryType storyType, int episodeId, string scenarioId, string scenarioBundleName, UserResource[] resources, MasterReleaseCondition masterReleaseCondition, EpisodeStatusReason[] episodeStatusReasons, EpisodeStatus episodeStatus, Action<string> onClickDecide)
    {
        // Async MoveNext: 1036 bytes, 50 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Common2ButtonDialog.Open x1
        // Async call: Sekai.ScenarioUtility.GetScenarioCharacters x1
        // Async call: Sekai.StoryUnlockConfirmDialog.Setup x1
        // Async call: Sekai.UIPartsEpisodeCharacterGroup.Setup x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupPartsCell()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x8 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B12;

    B6:
        if (w9 == 0) goto B13;
        if (x0 == 0) goto B12;
        UIPartsStoryUnlockConfirmExchangeCell.SetUp(/* … */);
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B12;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsStoryUnlockConfirmExchangeCell.SetUp);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void SetupShopTransition(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void UpdatePositiveButton()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B14;
        if (x0 == 0) goto B15;
        goto B7;

    B5:
        if (x0 == 0) goto B15;

    B7:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        // cmp w19, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
