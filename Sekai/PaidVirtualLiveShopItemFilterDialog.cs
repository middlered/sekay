// Sekai.PaidVirtualLiveShopItemFilterDialog
namespace Sekai;

class PaidVirtualLiveShopItemFilterDialog
{
    public PaidVirtualLiveShopItemFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void OnFilterJoinedStatusSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(PaidVirtualLiveShopItemFilterData setting, bool enabledVSCheckBox, Action onClickOK)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<PaidVirtualLiveShopItemFilterData>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        PublishFilterContent.Setup(/* … */);
        if (x0 == 0) goto B12;
        CharacterFilterContent.Setup(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void SetupPublished()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.PublishFilterContent.Setup);

    B3:
        UnresolvedCall();
    }

    public PaidVirtualLiveShopItemFilterData get_FilterData()
    {
        if (x0 == 0) goto B5;
        CharacterFilterContent.GetCheckedIds(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = PublishFilterContent.FilteredData;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

}
