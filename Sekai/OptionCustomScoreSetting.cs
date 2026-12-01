// Sekai.OptionCustomScoreSetting
namespace Sekai;

class OptionCustomScoreSetting
{
    static OptionCustomScoreSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        return Result();
    }

    public OptionCustomScoreSetting()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private int GetAutoSaveSelectedIndex()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveEnabled;
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveInterval;
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B23;
        // cmp w19, w9
        if (ArmCondition.GE) goto B22;
        if (w9 != 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B11:
        // cmp w19, w9
        if (ArmCondition.HS) goto B24;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B21;
        if (w8 != 0) goto B7;
        goto B6;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B16:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveEnabled;
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B23;

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B12;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B11:
        OptionCustomScoreSetting.SetupAutoSaveToggle(/* … */);
        OptionCustomScoreSetting.SetupPlayMusicSECheckBox(/* … */);
        OptionCustomScoreSetting.SetupZoomTimelineStep(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupAutoSaveToggle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B32;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B6:
        if (x8 == 0) goto B33;
        if (x20 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B33;
        // cmp x21, x9
        if (ArmCondition.GE) goto B30;
        if (w9 != 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B33;

    B16:
        // cmp x21, x9
        if (ArmCondition.HS) goto B34;
        if (w8 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B33;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B21:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.GetFormat(/* … */);
        goto B28;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        WordingManager.Get(/* … */);

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomToggle.SetCaptionText(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;

    B30:
        OptionCustomScoreSetting.GetAutoSaveSelectedIndex(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomIndexToggleGroup.InitializeSelectIndex(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPlayMusicSECheckBox()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.PlayMusicSEEnabled;
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.UI.Toggle.set_isOn);

    B10:
        UnresolvedCall();
    }

    private void SetupZoomTimelineStep()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ZoomTimelineStep;
        if (w8 == 0) goto B12;
        OptionCustomScoreSetting.ZoomStepFloatToInt(/* … */);
        if (w8 == 0) goto B13;

    B10:
        if (x21 != 0) goto B17;
        goto B14;

    B12:
        UnresolvedCall();
        OptionCustomScoreSetting.ZoomStepFloatToInt(/* … */);
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.UIPartsSelectCost.Setup);

    B19:
        UnresolvedCall();
    }

    public void UpdateLocalData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B16;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (x0 == 0) goto B47;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B47;
        // cmp w20, w9
        if (ArmCondition.NE) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.set_AutoSaveEnabled(/* … */);

    B16:
        if (w9 == 0) goto B30;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;

    B18:
        if (w9 == 0) goto B35;

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;

    B20:
        if (w8 == 0) goto B43;

    B21:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData);

    B22:
        if (w8 == 0) goto B26;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.set_AutoSaveEnabled(/* … */);
        if (w8 == 0) goto B27;

    B24:
        if (x8 != 0) goto B28;
        goto B47;

    B26:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.set_AutoSaveEnabled(/* … */);
        if (w8 != 0) goto B24;

    B27:
        UnresolvedCall();
        if (x8 == 0) goto B47;

    B28:
        // cmp w20, w9
        if (ArmCondition.HS) goto B48;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.set_AutoSaveInterval(/* … */);
        if (w9 != 0) goto B17;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B31:
        if (x8 == 0) goto B47;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.set_PlayMusicSEEnabled(/* … */);
        if (w9 != 0) goto B19;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B36:
        if (x0 == 0) goto B47;
        _ = UI.UIPartsSelectCost.SliderValue;
        if (w8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B39:
        if (w8 == 0) goto B46;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.set_ZoomTimelineStep(/* … */);
        if (w8 != 0) goto B21;

    B43:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.SaveSettingData);

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B46:
        UnresolvedCall();
        goto B40;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private static int ZoomStepFloatToInt(float floatValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B11;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B14;
        goto B13;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B7;

    B11:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B15;

    B13:
        // tst x8, #1
        goto B16;

    B14:
        goto B16;

    B15:

    B16:
        // cmp w8, #0x64
        // cmp w8, #1
        // fcmp d0, d1
        return Result();
    }

    private static float ZoomStepIntToFloat(int intValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

}
