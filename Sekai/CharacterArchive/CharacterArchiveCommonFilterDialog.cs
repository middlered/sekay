// Sekai.CharacterArchive.CharacterArchiveCommonFilterDialog
namespace Sekai.CharacterArchive;

class CharacterArchiveCommonFilterDialog
{
    public CharacterArchiveCommonFilterDialog()
    {
        TailCall(Sekai.CharacterArchive.CharacterArchiveSortFilterDialogBase..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnFilterRareSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveSortFilterData setting, int ownerCharacterId)
    {
        CharacterArchive.CharacterArchiveSortFilterDialogBase.Setup(/* … */);
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B3:
        UnresolvedCall();
    }

}
