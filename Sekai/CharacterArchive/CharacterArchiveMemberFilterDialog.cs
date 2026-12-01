// Sekai.CharacterArchive.CharacterArchiveMemberFilterDialog
namespace Sekai.CharacterArchive;

class CharacterArchiveMemberFilterDialog
{
    public CharacterArchiveMemberFilterDialog()
    {
        TailCall(Sekai.CharacterArchive.CharacterArchiveSortFilterDialogBase..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B5;

    B7:
        DialogBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    private void OnFilterRarityCheckChanged(bool isCheck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B19;
        // cmp w8, #1
        if (x20 == 0) goto B11;
        if (ArmCondition.LT) goto B17;
        goto B8;

    B23:
        // cmp w23, w8
        if (ArmCondition.GE) goto B16;

    B8:
        if (x9 == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        goto B23;

    B11:
        if (ArmCondition.LT) goto B19;

    B25:
        if (x9 == 0) goto B19;
        // cmp w9, #1
        if (ArmCondition.NE) goto B19;
        if (ArmCondition.NE) goto B25;

    B16:
        if (x20 == 0) goto B19;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        return;

    B19:
        UnresolvedCall();
    }

    private void OnFilterReleasedSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveSortFilterData setting, int ownerCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CharacterArchive.CharacterArchiveSortFilterDialogBase.Setup(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B9;

    B6:
        // cmp w22, w9
        if (ArmCondition.GE) goto B10;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B9;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B6;

    B9:
        UnresolvedCall();

    B10:
        return;
    }

}
