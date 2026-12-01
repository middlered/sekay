// Sekai.ScreenLayerStamp
namespace Sekai;

class ScreenLayerStamp
{
    public ScreenLayerStamp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StampListDataService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ActionResetAsync()
    {
        // Async MoveNext: 908 bytes, 57 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 920 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void AllowStampReceive(bool isAllow)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Multiplay.MultiplayUtility.TryGetStampConnection(/* … */);
        if (w0 == 0) goto B19;
        if (w20 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B20;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B18;

    B10:
        if (x19 == 0) goto B20;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B18;

    B16:

    B17:

    B18:
        CallIndirect(x8);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void ButtonViewUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;
        if (w8 != 0) goto B17;
        if (x0 == 0) goto B13;
        UIPartsFilterButton.Show(/* … */);
        goto B6;

    B16:
        if (x0 == 0) goto B13;
        UIPartsFilterButton.Hide(/* … */);

    B6:
        if (x0 == 0) goto B13;
        UIPartsSortOrder.Show(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B17:
        if (x0 == 0) goto B13;
        UIPartsFilterButton.Hide(/* … */);
        if (x0 == 0) goto B13;
        UIPartsSortOrder.Hide(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B13:
        UnresolvedCall();
    }

    public void ChangeStampSetMode(ScreenLayerStamp.StampSetMode mode)
    {
        return;
    }

    private void ChangeStateParam(bool isOpen)
    {
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B5;
        // cmp w20, #0
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.IsComplete(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void CreateStampList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B105;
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

    B105:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.GT) goto B111;
        if (w8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B55;
        if (x0 == 0) goto B62;
        StampListDataService.CollectValidUserFavoriteStamps(/* … */);
        goto B14;

    B111:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #5
        if (ArmCondition.NE) goto B55;
        goto B15;

    B4:
        if (x0 == 0) goto B63;
        StampListDataService.CollectUserCharacterStamps(/* … */);
        goto B14;

    B6:
        if (x0 == 0) goto B64;
        StampListDataService.CollectValidUserFavoriteStamps(/* … */);
        goto B14;

    B55:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B15;

    B8:
        if (x0 == 0) goto B65;
        // cmp w8, #1
        StampListDataService.CollectUserTextStamps(/* … */);
        goto B14;

    B10:
        if (x0 == 0) goto B66;
        StampListDataService.CollectValidUserFavoriteStamps(/* … */);

    B14:

    B15:
        if (x20 == 0) goto B60;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);

    B23:
        if (x20 == 0) goto B56;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x20 == 0) goto B57;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (x0 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        goto B41;

    B40:

    B41:
        UnresolvedCall();
        CallConstructor<StampCell.ViewData>(/* … */);
        if (x22 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B58;
        UnresolvedCall();
        goto B23;

    B44:
        if (x20 == 0) goto B52;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x19 != 0) goto B61;

    B53:
        return;

    B56:
        UnresolvedCall();
        goto B103;

    B57:
        UnresolvedCall();
        goto B103;

    B58:
        UnresolvedCall();
        goto B103;

    B59:
        UnresolvedCall();
        goto B103;

    B60:
        UnresolvedCall();
        goto B103;

    B61:
        UnresolvedCall();
        goto B103;

    B62:
        UnresolvedCall();
        goto B103;

    B63:
        UnresolvedCall();
        goto B103;

    B64:
        UnresolvedCall();
        goto B103;

    B65:
        UnresolvedCall();
        goto B103;

    B66:
        UnresolvedCall();
        goto B103;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        goto B97;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;

    B92:
        // cmp w19, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B45;
        goto B52;

    B96:
        UnresolvedCall();

    B97:
        // cmp w19, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        CP.LogUtility.LogException(/* … */);
        goto B53;

    B102:
        UnresolvedCall();
        UnresolvedCall();

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadStampViewSetting()
    {
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UsageHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B8;
        TailCall(Unresolved);

    B6:
        if (x8 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    public void OnClickButton()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        TailCall(Sekai.ScreenLayerStamp.Close);

    B4:
        TailCall(Sekai.ScreenLayerStamp.Open);
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.CharacterFilterDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnClickOrder(SortOrderBy order)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        StampListDataService.SortAllStamps(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerStamp.UpdateList);

    B3:
        UnresolvedCall();
    }

    public void OnClickSort()
    {
        if (w8 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        goto B4;

    B3:

    B4:

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B14;
        if (x0 == 0) goto B16;
        goto B13;

    B11:
        if (x0 == 0) goto B16;

    B13:
        UI.CustomTextMesh.SetWordingText(/* … */);

    B14:
        if (x0 == 0) goto B16;
        StampListDataService.SortAllStamps(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerStamp.UpdateList);

    B16:
        UnresolvedCall();
    }

    public void OnClickStamp(StampCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = MasterStampModel.Id;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        StampUtility.AddUserStampUseHistory(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = MasterStampModel.Id;
        StampUtility.AddUserStampHistory(/* … */);
        UnresolvedCall();
        Multiplay.MultiplayUtility.TryGetStampConnection(/* … */);
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = MasterStampModel.Id;
        if (x21 == 0) goto B28;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        System.Int64.ToString(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = MasterStampModel.Id;
        ScreenLayerStamp.SetupStamp(/* … */);
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if (w0 == 0) goto B27;
        ScreenLayerStamp.CreateStampList(/* … */);
        ScreenLayerStamp.UpdateList(/* … */);

    B27:
        ScreenLayerStamp.Close(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B14;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CharacterFilterDialog.GetOtherChecked(/* … */);
        ScreenLayerStamp.CreateStampList(/* … */);
        ScreenLayerStamp.UpdateList(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B11;
        // cmp w8, #0
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UIPartsFilterButton.set_Filter);

    B14:
        UnresolvedCall();
    }

    private void OnCompleteCloseTween()
    {
        TailCall(Sekai.ScreenLayerStamp.ChangeStateParam);
    }

    private void OnCompleteOpenTween()
    {
        TailCall(Sekai.ScreenLayerStamp.ChangeStateParam);
    }

    protected override void OnExitScene()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        goto B7;

    B5:
        if (x0 == 0) goto B9;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Sekai.UsageHistoryData.SaveToStorage);

    B9:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        ScreenLayerStamp.AllowStampReceive(/* … */);
        StampViewLocalSetting.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        StampLocalSetting.Set(/* … */);
        StampViewLocalSetting.SaveToStorage(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B10;

    B5:
        if (x0 == 0) goto B11;
        goto B9;

    B7:
        if (x0 == 0) goto B11;

    B9:
        UnresolvedCall();

    B10:
        TailCall(Sekai.UsageHistoryData.SaveToStorage);

    B11:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 108 bytes total.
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
        UnresolvedCall();

    B2:
        ScreenLayerStamp.LoadStampViewSetting(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B44;
        UnityEngine.Transform.set_position(/* … */);
        ScreenLayerStamp.ChangeStateParam(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        UserDataManager.GetStamps(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x1 != 0) goto B49;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayerStamp.AllowStampReceive(/* … */);
        if (x9 == 0) goto B44;
        // cmp w9, #0x1a
        if (ArmCondition.NE) goto B17;
        // cmp w9, #0
        goto B18;

    B17:

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B44;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B44;
        UIPartsSortOrder.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        if (x3 == 0) goto B44;
        if (x0 == 0) goto B44;
        CallIndirect(x10);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B44;
        UnresolvedCall();
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B44;
        StampListDataService.SetupFavoriteStampTabsName(/* … */);
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B44;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();

    B36:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B40;
        if (w8 != 0) goto B43;
        if (x0 == 0) goto B44;
        goto B42;

    B40:
        if (x0 == 0) goto B44;

    B42:
        UI.CustomTextMesh.SetWordingText(/* … */);

    B43:
        ScreenLayerStamp.CreateStampList(/* … */);
        ScreenLayerStamp.UpdateList(/* … */);
        ScreenLayerStamp.ButtonViewUpdate(/* … */);
        return;

    B44:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnReceiveStamp(string userId, int stampId)
    {
        TailCall(Sekai.ScreenLayerStamp.SetupStamp);
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        StampCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnTabSelectIndexChanged(int index)
    {
        ScreenLayerStamp.ButtonViewUpdate(/* … */);
        ScreenLayerStamp.CreateStampList(/* … */);
        TailCall(Sekai.ScreenLayerStamp.UpdateList);
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B8:
        UnresolvedCall();
    }

    private void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.IsComplete(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B15;

    B8:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B16;
        goto B22;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B20;
        // cmp x9, x1
        if (ArmCondition.NE) goto B19;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B21;

    B19:
        UnresolvedCall();

    B20:

    B21:
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    private void PlayPlayerRectPosition(int index, int stampId, string stampUserId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x24 == 0) goto B16;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        MultiLiveStamp.Setup(/* … */);
        if (x22 == 0) goto B16;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = MasterStampModel.BalloonAssetBundleName;
        if (x19 == 0) goto B16;
        MultiLiveStamp.SetBalloon(/* … */);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void PlayRandomRect(int index, int stampId, string stampUserName, List<RectTransform> rectList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (x24 == 0) goto B38;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B38;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.GT) goto B42;
        if (w8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B38;
        goto B26;

    B42:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #3
        if (ArmCondition.NE) goto B44;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B38;
        goto B26;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        goto B26;

    B20:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B38;
        goto B26;

    B23:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B38;

    B26:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        MultiLiveStamp.Setup(/* … */);
        if (x23 == 0) goto B38;
        // cmp w8, #2
        if (ArmCondition.NE) goto B36;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = MasterStampModel.BalloonAssetBundleName;
        if (x19 == 0) goto B38;
        MultiLiveStamp.SetBalloon(/* … */);

    B36:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B38:
        UnresolvedCall();
    }

    private void PlayRandomRect(int index, int stampId, string stampUserName, RectTransform rect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerStamp.PlayRandomRect);

    B4:
        UnresolvedCall();
    }

    private void RefreshList()
    {
        ScreenLayerStamp.CreateStampList(/* … */);
        TailCall(Sekai.ScreenLayerStamp.UpdateList);
    }

    public void RegisterRect(RectTransform rect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        return;
    }

    public void RegisterRect(string userId, RectTransform rect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<ScreenLayerStamp.<>c__DisplayClass66_0>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsValue(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B12:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void RegisteredRectClear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B4:
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        TailCall(System.Array.Clear);

    B8:

    B9:
        return;
    }

    public void SaveToStampHistoryStorage()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        goto B7;

    B5:
        if (x0 == 0) goto B9;

    B7:
        UnresolvedCall();

    B8:
        TailCall(Sekai.UsageHistoryData.SaveToStorage);

    B9:
        UnresolvedCall();
    }

    public void SetLiveMode(ScreenLayerStamp.LiveMode mode)
    {
        return;
    }

    public void SetStampSize(MultiLiveStamp.StampSize size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        MultiLiveStamp.SetSize(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupStamp(string userId, int stampId)
    {
        // Generated implementations: 1, 20 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B121;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B121:
        UnresolvedCall();
        CallConstructor<ScreenLayerStamp.<>c__DisplayClass61_0>(/* … */);
        if (x23 == 0) goto B94;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B109;
        if (w8 != 0) goto B119;
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B94;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B12;
        if (x24 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B80;

    B12:
        System.Int64.TryParse(/* … */);
        if (w0 == 0) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        // cmp x23, x8
        goto B55;

    B109:
        if ((w8 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();

    B110:
        if (x0 == 0) goto B94;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B24;
        if (x24 == 0) goto B24;
        // cmp w11, w10
        if (ArmCondition.LO) goto B24;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B73;

    B24:
        System.Int64.TryParse(/* … */);
        if (w0 == 0) goto B112;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        // cmp x23, x8
        if ((w8 & (1UL << 0)) == 0) goto B46;
        goto B113;

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        goto B64;

    B38:
        Multiplay.MultiplayUtility.TryGetStampConnection(/* … */);
        if (w0 == 0) goto B63;
        if (x21 == 0) goto B94;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B62;

    B112:
        if ((w8 & (1UL << 0)) != 0) goto B113;

    B46:
        UnresolvedCall();

    B113:
        if (x9 == 0) goto B94;
        // cmp x10, #0
        if ((w10 & (1UL << 0)) != 0) goto B119;
        if ((w8 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();
        if (x9 == 0) goto B94;

    B117:
        if (x0 == 0) goto B94;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B94;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        goto B64;

    B54:

    B55:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B94;
        // cmp x8, #0
        if ((w8 & (1UL << 0)) == 0) goto B57;

    B119:
        goto B64;

    B57:
        _ = MultiLive.MultiLiveRoomMatchingController.Instance;
        if (x0 == 0) goto B94;
        if (x0 == 0) goto B94;
        MultiLive.MultiLiveRoomBase.GetPlayerInfo(/* … */);
        goto B64;

    B61:

    B62:
        CallIndirect(x8);

    B63:

    B64:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;

    B65:
        return;

    B66:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B72;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B70;
        // cmp w8, #1
        if (ArmCondition.NE) goto B65;
        ScreenLayerStamp.PlayPlayerRectPosition(/* … */);
        goto B65;

    B70:
        if (x0 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        ScreenLayerStamp.PlayRandomRect(/* … */);
        goto B65;

    B72:
        ScreenLayerStamp.PlayRandomRect(/* … */);
        goto B65;

    B73:
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B94;
        if (x0 == 0) goto B94;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B94;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        MasterDataManager.GetMasterEvent(/* … */);
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;
        EventUtility.GetOwnCheerfulCarnivalTeamId(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        goto B83;

    B80:
        MultiLive.MultiLiveRoomBase.GetPlayerInfo(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        goto B65;

    B82:

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        // cmp w26, w23
        if (ArmCondition.NE) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B65;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B93;
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        WordingManager.Get(/* … */);
        goto B64;

    B93:
        goto B64;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        goto B107;
        goto B99;
        goto B99;
        goto B99;

    B99:
        // cmp w1, #1
        if (ArmCondition.NE) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B102;
        UnresolvedCall();
        goto B65;

    B102:
        UnresolvedCall();
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B105;
        UnresolvedCall();

    B105:
        CP.LogUtility.LogException(/* … */);
        goto B65;

    B106:
        UnresolvedCall();
        UnresolvedCall();

    B107:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SortAllStamp()
    {
        if (x8 == 0) goto B2;
        StampListDataService.SortAllStamps(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerStamp.UpdateList);

    B2:
        UnresolvedCall();
    }

    private void SwitchSort()
    {
        if (w8 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        goto B4;

    B3:

    B4:

    B5:
        return;
    }

    private void UpdateEmptyText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w9, #4
        if (ArmCondition.HI) goto B11;
        // cmp w8, #5
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B24;
        goto B25;

    B11:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B24;
        goto B25;

    B18:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B25;

    B24:
        TailJumpIndirect(x3);

    B25:
        UnresolvedCall();
    }

    private void UpdateList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B8;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.ScreenLayerStamp.UpdateEmptyText);

    B8:
        UnresolvedCall();
    }

    private void UpdateSort()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B6:
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public bool get_InteractableOpenButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_VisibleOpenButton()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B3:
        UnresolvedCall();
    }

    private bool get__isFiltering()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void set_InteractableOpenButton(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void set_VisibleOpenButton(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
