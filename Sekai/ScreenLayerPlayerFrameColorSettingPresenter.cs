// Sekai.ScreenLayerPlayerFrameColorSettingPresenter
namespace Sekai;

class ScreenLayerPlayerFrameColorSettingPresenter
{
    public ScreenLayerPlayerFrameColorSettingPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B10:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x0 == 0) goto B16;
        TailCall(Sekai.ScreenLayerPlayerFrameColorSettingView.Dispose);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void ExecuteSave()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (x21 == 0) goto B9;

    B4:
        if (x0 != 0) goto B12;
        goto B16;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B12:
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void OnClickConfirm()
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        TailCall(Sekai.Dialog.PlayerFrameColorConfirmDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnColorSelected(int gameCharacterId)
    {
        if (x21 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        ScreenLayerPlayerFrameColorSettingModel.BuildPartsLayoutForApi(/* … */);
        if (x19 == 0) goto B12;
        MultiLivePlayerCellBase.RefreshPlayerFrame(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnListPreviewTapped()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        ScreenLayerPlayerFrameColorSettingModel.BuildPartsLayoutForApi(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.AddScreen);

    B7:
        UnresolvedCall();
    }

    private void OnPartSelected(PlayerFramePartPosition position)
    {
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        if (x21 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w9 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B12;

    B8:
        UnresolvedCall();
        if (w9 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B10:
        if (x0 == 0) goto B17;
        PlayerFrameSelectedPartsView.RefreshSelectedPart(/* … */);

    B12:
        if (x19 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B17:
        UnresolvedCall();
    }

    public void OnWillExit(Action onExitDone, Action onExitCancelled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B5:
        if (x20 == 0) goto B8;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommon2ButtonDialog);

    B8:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerPlayerFrameColorSettingView view, int playerFrameId)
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

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerFrameColorSettingModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.ScreenLayerPlayerFrameColorSettingView.Setup);

    B4:
        UnresolvedCall();
    }

    private void ShowFinalConfirmPopup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.DialogUtility.ShowCommon2ButtonDialog);
    }

}
