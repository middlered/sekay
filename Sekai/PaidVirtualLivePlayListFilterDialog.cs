// Sekai.PaidVirtualLivePlayListFilterDialog
namespace Sekai;

class PaidVirtualLivePlayListFilterDialog
{
    public PaidVirtualLivePlayListFilterDialog()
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

    private void OnFilterPurchasedStatusSelectedIndexChanged(int index)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(PaidVirtualLivePlayListFilterData data, Action onClickOK)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<PaidVirtualLivePlayListFilterData>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B13;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        PublishFilterContent.Setup(/* … */);
        if (x0 == 0) goto B13;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CharacterFilterContent.Setup(/* … */);
        if (x0 == 0) goto B13;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        TailCall(Unresolved);

    B13:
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

    public PaidVirtualLivePlayListFilterData get_PaidVirtualLivePlayListFilter()
    {
        if (x0 == 0) goto B5;
        _ = PublishFilterContent.FilteredData;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        CharacterFilterContent.GetCheckedIds(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

}
