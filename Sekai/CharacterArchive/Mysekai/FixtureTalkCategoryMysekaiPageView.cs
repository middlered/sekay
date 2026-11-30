// Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageView
namespace Sekai.CharacterArchive.Mysekai;

class FixtureTalkCategoryMysekaiPageView
{
    public FixtureTalkCategoryMysekaiPageView()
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
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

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
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsLoadingCircle.Hide);

    B2:
        UnresolvedCall();
    }

    public override void SetCallbackCellContentButton(CharacterArchivePageBase originalPage, Func<int> getPageIndexMethod)
    {
        // Generated implementations: 2, 288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B18;
        // cmp w11, w9
        if (ArmCondition.LO) goto B19;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (w8 != 0) goto B9;
        goto B20;

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B20;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B10:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B12:
        if (w8 == 0) goto B34;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B21:
        if (x22 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B36;
        if (x0 == 0) goto B36;
        UIPartsItemThumbnail.RegisterCallbackOnClickThumbnail(/* … */);
        if (x0 == 0) goto B36;
        Mysekai.UIPartsFixtureThumbnail.RegisterOnLongPress(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B36;
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B24;

    B31:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B36:
        UnresolvedCall();

    B37:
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
        // Generated implementations: 1, 28 bytes total.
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
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsLoadingCircle.Show);

    B2:
        UnresolvedCall();
    }

    private IEnumerator UpdateCellsAsync(IReadOnlyList<FixtureTalkCategoryMysekaiPageCellData> viewDataList)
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

    public IEnumerator UpdateCellsAsync(IReadOnlyList<FixtureTalkCategoryMysekaiPageCellData> viewDataList, int index, Action<int, int> pageAction, Action<int, int> onClickFixtureThumbnailButton, Action<int, int> onClickFixtureListButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateEnableContents(int cellIndex, FixtureTalkCategoryMysekaiPageCellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B7;
        if (x8 == 0) goto B18;
        // cmp w9, w20
        if (ArmCondition.LE) goto B7;
        if (x0 == 0) goto B18;
        TailCall(Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageCell.UpdateEnableContents);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        goto B10;

    B18:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 14.
}
