// Sekai.Mysekai.BGMFilterDialog
namespace Sekai.Mysekai;

class BGMFilterDialog
{
    public BGMFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        if (x0 == 0) goto B6;
        Mysekai.BGMVocalCharacterContent.GetUnCheckedIds(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        Mysekai.BGMVocalCharacterContent.GetOtherChecked(/* … */);
        if (x20 == 0) goto B6;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        ApplicationLocalSettings.SaveToStorage(/* … */);
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);

    B6:
        UnresolvedCall();
    }

    private void OnMusicFilterSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B29;
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);

    B5:
        if (x19 == 0) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 != 0) goto B10;
        goto B29;

    B9:
        if (x0 == 0) goto B29;

    B10:
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CharacterUtility.UncheckedCharacterIdsToCheckedCharacterIds(/* … */);
        if (x8 == 0) goto B22;

    B14:
        // cmp w8, #0
        if (x21 != 0) goto B23;
        goto B29;

    B16:
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B18:
        if (w8 == 0) goto B27;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        CharacterUtility.UncheckedCharacterIdsToCheckedCharacterIds(/* … */);
        if (x8 != 0) goto B14;

    B22:
        if (x21 == 0) goto B29;

    B23:
        Mysekai.BGMVocalCharacterContent.Setup(/* … */);
        if (x0 == 0) goto B29;
        TailCall(Sekai.Mysekai.BGMVocalCharacterContent.SetCheckValueByToggleEnabled);

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B29:
        UnresolvedCall();
    }

}
