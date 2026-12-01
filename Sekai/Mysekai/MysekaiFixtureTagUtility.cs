// Sekai.Mysekai.MysekaiFixtureTagUtility
namespace Sekai.Mysekai;

class MysekaiFixtureTagUtility
{
    public MysekaiFixtureTagUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static bool ContainsWord(MasterMysekaiFixtureTag masterMysekaiFixtureTag, string word)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (x20 == 0) goto B5;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return Result();

    B4:
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        TailCall(Sekai.Extensions.StringExtensions.ContainsOptions);

    B5:
        UnresolvedCall();
    }

    public static UIPartsHashTagViewModel CreateHashTagViewModel(int tagId, bool isHighlighted, Action<UIPartsHashTagViewModel> onSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsHashTagViewModel>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static UIPartsHashTagViewModel[] CreateHashTagViewModel(int[] tagId, bool isHighlighted, Action<UIPartsHashTagViewModel> onSelect)
    {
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B6:
        if (w8 == 0) goto B17;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        goto B14;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.GetMysekaiFixtureTags;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B19:
        UnresolvedCall();
    }

    public static UIPartsHashTagViewModel[] CreateHashTagViewModels(IReadOnlyList<MasterMysekaiFixtureTag> masterMysekaiFixtureTags, int[] selectedTagIds, Action<UIPartsHashTagViewModel> onSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static UIPartsHashTagViewModel[] CreateHashTagViewModels(MasterMysekaiFixture masterMysekaiFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B7;
        _ = ApiData.MasterMysekaiFixture.FixtureTagIds;
        if (x0 == 0) goto B7;
        if (w9 == 0) goto B19;
        if (x19 != 0) goto B23;
        goto B20;

    B7:
        return Result();

    B19:
        UnresolvedCall();
        if (x19 != 0) goto B23;

    B20:
        if (w10 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    public static UIPartsHashTagViewModel[] CreateHashTagViewModels(MasterMysekaiFixture masterMysekaiFixture, int[] selectedTagIds, Action<UIPartsHashTagViewModel> onSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B6;
        _ = ApiData.MasterMysekaiFixture.FixtureTagIds;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static MasterMysekaiFixtureTag[] GetMasterMysekaiFixtureTags(string word)
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        _ = MasterDataManager.GetMysekaiFixtureTags;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    public static void ShowMysekaiFixtureSearchDialog(Action onApplyFilter, bool isShowNotCreatedFilter, MysekaiFixtureFilteredData.SearchTargetType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiFixtureSearchDialog.Setup);

    B8:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 5.
}
