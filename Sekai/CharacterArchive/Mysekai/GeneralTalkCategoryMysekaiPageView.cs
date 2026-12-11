// Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageView
namespace Sekai.CharacterArchive.Mysekai;

class GeneralTalkCategoryMysekaiPageView
{
    public GeneralTalkCategoryMysekaiPageView()
    {
        TailCall(Sekai.CharacterArchive.CharacterArchivePageBase..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public void HideCells()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    public void HideLoading()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsLoadingCircle.Hide);

    B5:
        UnresolvedCall();
    }

    public override void SetPageActions()
    {
        // Generated implementations: 2, 136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x22 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B7;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B18;

    B7:
        if (x21 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B7;
        goto B18;

    B15:
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B6;

    B17:
        UnresolvedCall();

    B18:
        return;
    }

    public override void SetPageInputs()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public void ShowLoading()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsLoadingCircle.Show);

    B5:
        UnresolvedCall();
    }

    private IEnumerator UpdateCellsAsync(IReadOnlyList<GeneralTalkCategoryMysekaiPageCellData> viewDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator UpdateCellsAsync(IReadOnlyList<GeneralTalkCategoryMysekaiPageCellData> viewDataList, int index, Action<int, int> pageAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageView.<UpdateCellsAsync>d__7>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 12.
}
