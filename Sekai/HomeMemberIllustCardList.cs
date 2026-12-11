// Sekai.HomeMemberIllustCardList
namespace Sekai;

class HomeMemberIllustCardList
{
    static HomeMemberIllustCardList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public HomeMemberIllustCardList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardList.NormalizeFilterIllustVariants(/* … */);
        UnresolvedCall();
        TailCall(Sekai.CardList..ctor);
    }

    protected override void ApplyExtraFilterToSortResult(CardListFilterSortSettingData result)
    {
        if (x1 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    protected override bool IsMatchFilterExtra(CardList.CellData d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B8;
        if ((w10 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B6:

    B7:
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    protected override bool NothingMessage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B9:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    protected override void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        HomeMemberIllustListCell.Setup(/* … */);
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        HomeMemberIllustListCell.SetSelected(/* … */);
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        HomeMemberIllustListCell.SetGrayedOut(/* … */);
        if (x8 == 0) goto B13;
        CallIndirect(x9);

    B13:
        HomeMemberIllustListCell.SetNewBadge(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnFilterOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B13;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CardList.NormalizeFilterIllustVariants(/* … */);
        UnresolvedCall();

    B11:
        TailCall(Sekai.CardList.OnFilterOK);

    B12:
        CallIndirect(x8);
        if (x0 != 0) goto B8;

    B13:
        UnresolvedCall();
    }

    protected override void OnSetupFilterDialog(CardListFilterDialog dialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.HomeMemberIllustFilterDialog.SetupIllustVariants);
    }

    public void SetFilterIllustVariants(CardList.FilterIllustVariant[] variants)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardList.NormalizeFilterIllustVariants(/* … */);
        TailCall(Unresolved);
    }

    protected override CardList.SortKey[] get_AllowedSortKeys()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    protected override CardList.SortKey get_DefaultSortKey()
    {
        return Result();
    }

    protected override DialogType get_FilterDialogType()
    {
        return Result();
    }

    public Func<CardThumbnailViewDataBase, bool> get_IsCardGrayedOut()
    {
        return Result();
    }

    public Func<CardThumbnailViewDataBase, bool> get_IsCardInSlot()
    {
        return Result();
    }

    protected override bool get_IsExtraFiltered()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardList.IsAllFilterIllustVariants(/* … */);
        return Result();
    }

    public Func<CardThumbnailViewDataBase, bool> get_IsNewIllust()
    {
        return Result();
    }

    public void set_IsCardGrayedOut(Func<CardThumbnailViewDataBase, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_IsCardInSlot(Func<CardThumbnailViewDataBase, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_IsNewIllust(Func<CardThumbnailViewDataBase, bool> value)
    {
        TailCall(Unresolved);
    }

}
