// Sekai.ScreenLayerPlayerFrameSettingPresenter
namespace Sekai;

class ScreenLayerPlayerFrameSettingPresenter
{
    public ScreenLayerPlayerFrameSettingPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnSelectPlayerFrame(int playerFrameId)
    {
        if (x0 == 0) goto B9;
        ScreenLayerPlayerFrameSettingModel.GetSettingPlayerFrameModel(/* … */);
        if (x0 == 0) goto B9;
        _ = PlayerFrameModel.PlayerFrameId;
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w0, w9
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        if (x0 == 0) goto B9;
        ScreenLayerPlayerFrameSettingView.SetupPlayerCell(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void SetPlayerFrame()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.ScreenLayerPlayerFrameSettingModel.SetPlayerFrame);

    B4:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerPlayerFrameSettingView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerFrameSettingModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.ScreenLayerPlayerFrameSettingView.Setup);

    B4:
        UnresolvedCall();
    }

    private void ShowPlayerFrameInfoSubWindowDialog(int playerFrameId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        ScreenLayerPlayerFrameSettingModel.GetPlayerFrameModel(/* … */);
        if (x0 == 0) goto B11;
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.Dialog.PlayerFrameInfoSubWindowDialog.Setup);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void ShowPlayerFrameListPreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.AddScreen);

    B7:
        UnresolvedCall();
    }

    public void ShowTutorialSlideDialog()
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B4:
        UnresolvedCall();
    }

    private void ViewUpdate()
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerPlayerFrameSettingView.RefreshView);

    B5:
        UnresolvedCall();
    }

}
