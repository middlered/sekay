// Sekai.MusicSaveNumSettingDialog
namespace Sekai;

class MusicSaveNumSettingDialog
{
    public MusicSaveNumSettingDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private int ConvertCacheNumTypeToToggleIndex(MusicCacheNumType cacheNumType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w19, #5
        if (ArmCondition.HS) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #5
        if (ArmCondition.LO) goto B2;

    B4:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;
    }

    private MusicCacheNumType ConvertToggleIndexToCacheNumType(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w19, #5
        if (ArmCondition.HS) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #5
        if (ArmCondition.LO) goto B2;

    B4:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;
    }

    private void InitializeToggle(MusicCacheNumType cacheNumType, IReadOnlyDictionary<MusicCacheNumType, string> toggleCaptions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B76:
        MusicSaveNumSettingDialog.ConvertCacheNumTypeToToggleIndex(/* … */);
        if (x21 == 0) goto B16;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B16;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B16;

    B77:
        if (x9 == 0) goto B78;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B78:
        UnresolvedCall();
        goto B79;

    B15:
        CallIndirect(x8);
        if (x0 != 0) goto B77;

    B16:
        UnresolvedCall();

    B17:

    B79:
        CallIndirect(x9);

    B19:
        if (x21 == 0) goto B54;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x21 == 0) goto B56;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        MusicSaveNumSettingDialog.ConvertCacheNumTypeToToggleIndex(/* … */);
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x22 == 0) goto B58;
        UI.CustomToggle.SetCaptionText(/* … */);
        goto B19;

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
        if (x19 != 0) goto B60;
        return;

    B54:
        UnresolvedCall();
        goto B59;

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B45;
        goto B52;

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x20 == 0) goto B3;
        if (x0 == 0) goto B4;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        MusicSaveNumSettingDialog.ConvertToggleIndexToCacheNumType(/* … */);
        CallIndirect(x8);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnSelectedIndexChanged(int index)
    {
        MusicSaveNumSettingDialog.UpdateTotalDeleteSizeText(/* … */);
        if (x20 == 0) goto B3;
        if (x0 == 0) goto B4;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        MusicSaveNumSettingDialog.ConvertToggleIndexToCacheNumType(/* … */);
        CallIndirect(x8);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(MusicCacheNumType cacheNumType, double totalDeleteSize, IReadOnlyDictionary<MusicCacheNumType, string> toggleCaptions, Action<MusicCacheNumType> onClickOK, Action<MusicCacheNumType> onSelectCacheNumTypeToggle)
    {
        UnresolvedCall();
        UnresolvedCall();
        MusicSaveNumSettingDialog.InitializeToggle(/* … */);
        TailCall(Sekai.MusicSaveNumSettingDialog.UpdateTotalDeleteSizeText);
    }

    public void UpdateTotalDeleteSizeText(double totalDeleteSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B8;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

}
