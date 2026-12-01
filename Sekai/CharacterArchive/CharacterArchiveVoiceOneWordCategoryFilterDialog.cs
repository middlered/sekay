// Sekai.CharacterArchive.CharacterArchiveVoiceOneWordCategoryFilterDialog
namespace Sekai.CharacterArchive;

class CharacterArchiveVoiceOneWordCategoryFilterDialog
{
    public CharacterArchiveVoiceOneWordCategoryFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private OneWordCategorySortFilterData.VoiceType ConvertVoiceTypeIndexToEnum(int index)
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
        if ((w19 & (1UL << 31)) != 0) goto B9;
        if (w8 == 0) goto B25;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B26;

    B24:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B21;

    B8:
        _ = System.Array.Length;
        // cmp w0, w19
        if (ArmCondition.GT) goto B17;

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        goto B12;

    B25:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B24;

    B26:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B8;

    B21:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        Common2ButtonDialog.OnClickOK(/* … */);
        return;
    }

    private void OnSelectVoiceTypeToggle(int index)
    {
        CharacterArchive.CharacterArchiveVoiceOneWordCategoryFilterDialog.ConvertVoiceTypeIndexToEnum(/* … */);
        return;
    }

    public void Setup(OneWordCategorySortFilterData.VoiceType voiceType, Action<OneWordCategorySortFilterData.VoiceType> onDecideFilter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B5:
        UnresolvedCall();
    }

}
