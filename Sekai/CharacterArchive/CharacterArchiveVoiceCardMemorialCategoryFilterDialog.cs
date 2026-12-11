// Sekai.CharacterArchive.CharacterArchiveVoiceCardMemorialCategoryFilterDialog
namespace Sekai.CharacterArchive;

class CharacterArchiveVoiceCardMemorialCategoryFilterDialog
{
    public CharacterArchiveVoiceCardMemorialCategoryFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        if (x9 == 0) goto B2;
        CallIndirect(x10);

    B2:
        Common2ButtonDialog.OnClickOK(/* … */);
        return;
    }

    private void OnSelectViewStatusToggle(int index)
    {
        return;
    }

    public void Setup(CardMemorialCategorySortFilterData.ViewStatus viewStatus, Action<CardMemorialCategorySortFilterData.ViewStatus> onDecideFilter)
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
