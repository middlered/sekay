// Sekai.CardMemorialMissionListDialog
namespace Sekai;

class CardMemorialMissionListDialog
{
    public CardMemorialMissionListDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void CreateCostCells(IReadOnlyList<CardDetailMemorialViewData.CostInfo> costs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        if (x9 == 0) goto B7;

    B4:

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B10;
        goto B19;

    B9:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B19;

    B10:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B17;
        goto B20;

    B16:
        CallIndirect(x8);
        if (x22 == 0) goto B20;

    B17:
        CardMemorialCostCell.Setup(/* … */);
        if (x9 != 0) goto B4;
        goto B7;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private UniTask CreateMissionCells(IReadOnlyList<CardDetailMemorialViewData.MissionInfo> missions)
    {
        // Async MoveNext: 1808 bytes, 103 blocks, 38 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.CardMemorialMissionListCell.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 3, 2040 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool HasEnoughAllCosts(IReadOnlyList<CardDetailMemorialViewData.CostInfo> costs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B11;
        goto B19;

    B10:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B19;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B18;
        goto B20;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B4;

    B19:
        // cmp w20, w21
        return Result();

    B20:
        UnresolvedCall();
    }

    private void OnClickMissionCell(CardDetailMemorialViewData.MissionInfo missionInfo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CardMemorialMissionDetailDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void Setup(CardDetailMemorialViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CardMemorialMissionListDialog.SetupInfoButton(/* … */);
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        CardMemorialMissionListDialog.CreateCostCells(/* … */);
        CardMemorialMissionListDialog.HasEnoughAllCosts(/* … */);
        if ((w24 & (1UL << 0)) == 0) goto B7;
        goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.IsWithinCurrentTime(/* … */);

    B11:
        CardMemorialMissionListDialog.SetupMemorialButtonView(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupInfoButton()
    {
        // Generated implementations: 1, 228 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupMemorialButtonView(bool canMemorialize, bool isShowLockReasonBalloon)
    {
        if (w1 == 0) goto B5;
        if (x0 == 0) goto B11;
        UI.CustomImage.Hide(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        goto B9;

    B5:
        if (x0 == 0) goto B11;
        UI.CustomImage.Show(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;

    B9:
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public static void Show(CardDetailMemorialViewData viewData, Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CardMemorialMissionListDialog.Setup);

    B8:
        UnresolvedCall();
    }

}
