// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerTestPlayDialog
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMakerTestPlayDialog
{
    public MusicScoreMakerTestPlayDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void ApplyData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B45;
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B8:
        if (w8 == 0) goto B13;

    B9:
        if (x8 != 0) goto B14;
        goto B45;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B14:

    B15:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B17:
        if (w9 == 0) goto B31;

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;
        goto B39;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B21:
        if (x8 == 0) goto B45;
        if (w8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B24:
        if (w8 == 0) goto B29;

    B25:
        if (x8 != 0) goto B30;
        goto B45;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B29:
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B30:
        if (w9 != 0) goto B18;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        if (x0 == 0) goto B45;
        LiveModeButton.Get(/* … */);
        if (w8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B36:
        if (w8 == 0) goto B44;

    B37:
        if (x8 == 0) goto B45;

    B38:

    B39:
        if (w8 == 0) goto B41;
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData);

    B41:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData);

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B44:
        UnresolvedCall();
        if (x8 != 0) goto B38;

    B45:
        UnresolvedCall();
    }

    private void ForceToLowMvMode()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B6;
        LiveModeButton.Get(/* … */);
        if (x0 == 0) goto B6;
        LiveModeButton.SelectLiveMode(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.LiveModeButton.SetChangeButtonEnabled);

    B6:
        UnresolvedCall();
    }

    public LiveSettingData.LiveModeType GetSelectedLiveModeType()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.LiveModeButton.Get);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public MusicCategory GetSelectedMusicCategory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B4:
        if (x0 == 0) goto B15;
        LiveModeButton.Get(/* … */);
        if (w8 != 0) goto B11;
        goto B13;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B10:
        if (w8 == 0) goto B13;

    B11:
        // cmp w19, #4
        if (ArmCondition.HI) goto B14;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        // cmp w19, #4
        if (ArmCondition.LS) goto B12;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        MusicScoreMaker.Ingame.Views.MusicScoreMakerTestPlayDialog.ApplyData(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    private void OnMidStartToggleChanged(bool isOn)
    {
        if (w1 == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        return;

    B3:
        if (x0 == 0) goto B10;
        LiveModeButton.SelectLiveMode(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B6:
        if (x0 == 0) goto B10;
        LiveModeButton.Get(/* … */);
        if (x0 == 0) goto B10;
        LiveModeButton.SelectLiveMode(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.LiveModeButton.SetChangeButtonEnabled);

    B10:
        UnresolvedCall();
    }

    private void RestoreMvMode()
    {
        if (x0 == 0) goto B3;
        LiveModeButton.SelectLiveMode(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B3:
        UnresolvedCall();
    }

    public void Setup(int musicId)
    {
        // Generated implementations: 2, 424 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (w8 == 0) goto B12;

    B8:
        if (x8 != 0) goto B13;
        goto B90;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B90;

    B13:
        if (x21 == 0) goto B90;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B90;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B90;
        if (w8 == 0) goto B21;
        if (x22 == 0) goto B22;

    B19:
        if (x21 != 0) goto B25;
        goto B90;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B90;

    B25:
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);

    B26:
        if (w9 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B28:
        if (w8 == 0) goto B53;

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B54;
        goto B68;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B32:
        if (w8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B34:
        if (w8 == 0) goto B39;

    B35:
        if (x8 != 0) goto B40;
        goto B90;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B39:
        UnresolvedCall();
        if (x8 == 0) goto B90;

    B40:
        if (x21 == 0) goto B90;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B90;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B90;
        if (w8 == 0) goto B48;
        if (x22 == 0) goto B49;

    B46:
        if (x21 != 0) goto B52;
        goto B90;

    B48:
        UnresolvedCall();
        if (x22 != 0) goto B46;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B90;

    B52:
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (w8 != 0) goto B29;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B68;

    B54:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B68;
        if (x0 == 0) goto B90;
        LiveModeButton.SetupLiveMode(/* … */);
        if (w8 == 0) goto B62;
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B59:
        if (w8 == 0) goto B64;

    B60:
        if (x8 != 0) goto B65;
        goto B90;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B64:
        UnresolvedCall();
        if (x8 == 0) goto B90;

    B65:
        if ((w1 & (1UL << 31)) != 0) goto B68;
        if (x0 == 0) goto B90;
        LiveModeButton.SelectLiveMode(/* … */);

    B68:
        if (w8 == 0) goto B71;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B72;
        goto B83;

    B71:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B83;

    B72:
        if (w9 == 0) goto B75;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B76;
        goto B83;

    B75:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B83;

    B76:
        if (x8 == 0) goto B90;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B90;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        if (x8 == 0) goto B90;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B90;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B90;
        // cmp w8, #1
        if (ArmCondition.NE) goto B84;
        if ((w8 & (1UL << 0)) == 0) goto B86;

    B83:
        return;

    B84:
        if (x0 == 0) goto B90;
        TailCall(Sekai.LiveModeButton.RefreshChangeButtonEnabled);

    B86:
        if (x0 == 0) goto B90;
        LiveModeButton.Get(/* … */);
        if (x0 == 0) goto B90;
        LiveModeButton.SelectLiveMode(/* … */);
        if (x0 == 0) goto B90;
        TailCall(Sekai.LiveModeButton.SetChangeButtonEnabled);

    B90:
        UnresolvedCall();
    }

}
