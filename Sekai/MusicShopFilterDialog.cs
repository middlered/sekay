// Sekai.MusicShopFilterDialog
namespace Sekai;

class MusicShopFilterDialog
{
    public MusicShopFilterDialog()
    {
        TailCall(Sekai.CharacterFilterDialog..ctor);
    }

    public FilteredData GetFilteredData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = PublishFilterContent.FilteredData;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        CharacterFilterDialog.GetCheckedIds(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private void SetVocal(MusicShopSortFilterData.FilterType filterType)
    {
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B8;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicShopVocalFilterContent.Setup);

    B8:
        UnresolvedCall();
    }

    public void Setup(MusicShopSortFilterData.FilterType filterType, FilteredData filteredData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicShopMVFilterContent.Setup(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        PublishFilterContent.Setup(/* … */);
        MusicShopFilterDialog.SetVocal(/* … */);
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.CharacterFilterDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private void SetupMV()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicShopMVFilterContent.Setup);

    B3:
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

}
