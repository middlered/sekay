// Sekai.CharacterArchive.Mysekai.MysekaiState
namespace Sekai.CharacterArchive.Mysekai;

class MysekaiState
{
    public MysekaiState(ScreenLayerCharacterArchive owner, int pageCharacterId, CharacterArchiveMysekaiPageContainer pageContainer, CharacterArchiveTabController categoryTabController, CharacterArchiveUnitTabController unitTabController, Action<bool> setActiveInfoButton, Action<SortFilterDisplayStatus> onSelectCategoryTab, Action onStartTalk, Action onFinishTalk, Action onStartCreationTalkData, Action onFinishCreationTalkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B83;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B83:
        CallConstructor<CharacterArchive.State.BaseCharacterArchivePageState>(/* … */);
        UnresolvedCall();
        CharacterArchive.Mysekai.MysekaiState.CreatePagePresenters(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B87;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B88;

    B85:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;
        goto B66;

    B87:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B85;

    B88:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B66;

    B7:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B60;
        goto B12;

    B9:
        if (w8 == 0) goto B45;

    B10:
        CP.LogUtility.LogError(/* … */);

    B11:
        if (x24 == 0) goto B60;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x24 == 0) goto B62;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B61;
        // cmp x8, x9
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        if (x24 == 0) goto B63;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B45:
        UnresolvedCall();
        goto B10;

    B46:

    B47:
        UnresolvedCall();
        if (x0 == 0) goto B55;
        if (x9 == 0) goto B90;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B90:
        UnresolvedCall();
        goto B91;

    B53:

    B91:
        CallIndirect(x9);

    B55:
        if (x23 != 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return Result();

    B60:
        UnresolvedCall();
        goto B65;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        goto B65;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B47;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private MysekaiState.CategoryTabType ConvertCategoryTabIndexToType(int tabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

    private int ConvertCategoryTabTypeToIndex(MysekaiState.CategoryTabType tabType)
    {
        // Generated implementations: 2, 448 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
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

    B24:
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.MysekaiState.<>c__DisplayClass35_0>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B6:
        if (w8 == 0) goto B21;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        goto B18;

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B23:
        UnresolvedCall();
    }

    private Dictionary<MysekaiState.CategoryTabType, IMysekaiPagePresenter> CreatePagePresenters(CharacterArchiveMysekaiPageContainer pageContainer, int pageCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private UniTask CreateTalkData(int pageCharacterId, CharacterArchiveMysekaiCharacterTalkDataCache talkDataCache)
    {
        // Async MoveNext: 1180 bytes, 54 blocks, 19 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CharacterArchive.Mysekai.MysekaiState.CreateTalkDataAsync x1
        // Async call: Sekai.MasterDataManager.GetAllMasterMysekaiCharacterTalk x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateTalkData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private UniTask<IReadOnlyList<CharacterArchiveMysekaiCharacterTalkData>> CreateTalkDataAsync(int pageCharacterId, IReadOnlyList<IGrouping<int, MasterMysekaiCharacterTalk>> groupingCharacterTalks, CharacterArchiveMysekaiCharacterTalkDataCache talkDataCache)
    {
        // Async MoveNext: 2988 bytes, 152 blocks, 56 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.ApiData.MasterMysekaiCharacterTalk.ExistsCharacter x1
        // Async call: Sekai.ApiData.MasterMysekaiCharacterTalk.get_AppearanceCharacterUnitIds x1
        // Async call: Sekai.Character2DModel..ctor x1
        // Async call: Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkData..ctor x1
        // Async call: Sekai.CharacterArchive.Mysekai.MysekaiState.GetMasterMysekaiCharacterTalks x1
        // Async call: Sekai.CharacterArchive.Mysekai.MysekaiState.SaveTalkData x1
        // Async call: Sekai.CharacterUtility.ConvertGameCharacterUnitToCharacter2D x1
        // Async call: Sekai.MasterDataManager.GetMasterCharacterArchiveMysekaiCharacterTalkGroups x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 3112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Dispose()
    {
        if (x0 == 0) goto B2;
        CharacterArchive.CharacterArchiveUnitTabController.Dispose(/* … */);
        CharacterArchive.Mysekai.MysekaiState.DisposePresenter(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void DisposePresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B64:
        if (x9 == 0) goto B65;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B65:
        UnresolvedCall();
        goto B66;

    B13:
        CallIndirect(x8);
        if (x0 != 0) goto B64;

    B14:
        UnresolvedCall();

    B15:

    B66:
        CallIndirect(x9);
        goto B19;

    B67:
        UnresolvedCall();

    B68:
        CallIndirect(x9);

    B19:
        if (x19 == 0) goto B51;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x19 == 0) goto B52;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B69;

    B33:

    B69:
        CallIndirect(x8);
        if (x0 == 0) goto B53;
        if (x9 == 0) goto B67;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;
        goto B67;

    B40:
        goto B68;

    B41:
        if (x20 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x19 != 0) goto B55;
        return;

    B51:
        UnresolvedCall();
        goto B54;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B42;
        goto B49;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IReadOnlyList<CharacterArchiveMysekaiCharacterTalkData> GetLocalTalkData(int pageCharacterId, CharacterArchiveMysekaiCharacterTalkDataCache talkDataCache)
    {
        // Generated implementations: 2, 32 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B5:
        if (w8 == 0) goto B12;

    B6:
        if (x24 != 0) goto B16;
        goto B13;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B5;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if (x24 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B54;
        CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkDataCache.GetMysekaiCharacterTalks(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B54;
        // cmp w8, #1
        if (x19 == 0) goto B48;
        if (ArmCondition.LT) goto B53;
        goto B23;

    B60:
        CP.LogUtility.LogError(/* … */);

    B61:
        // cmp w20, w8
        if (ArmCondition.GE) goto B53;

    B23:
        if (x25 == 0) goto B54;
        CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkData.SetupUserData(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B35;
        _ = ApiData.MasterMysekaiCharacterTalk.AppearanceCharacterUnitIds;
        if (x0 == 0) goto B54;
        // cmp w8, #1
        if (x24 == 0) goto B42;
        if (ArmCondition.LT) goto B61;
        goto B31;

    B63:
        // cmp x21, x8
        if (ArmCondition.GE) goto B61;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        CharacterUtility.ConvertGameCharacterUnitToCharacter2D(/* … */);
        if (x0 == 0) goto B63;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x27 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B63;

    B35:
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B37:
        if (w8 == 0) goto B46;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B60;
        UnresolvedCall();
        goto B60;

    B42:
        if (ArmCondition.LT) goto B61;
        goto B54;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B48:
        if (ArmCondition.LT) goto B53;

    B66:
        if (x19 == 0) goto B54;
        CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkData.SetupUserData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B54;
        // cmp w20, w8
        if (ArmCondition.LT) goto B66;

    B53:
        return Result();

    B54:
        UnresolvedCall();
    }

    private MasterMysekaiCharacterTalk[] GetMasterMysekaiCharacterTalks(MasterCharacterArchiveMysekaiCharacterTalkGroup talkGroup, IReadOnlyList<IGrouping<int, MasterMysekaiCharacterTalk>> groupingCharacterTalks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B45:
        return Result();

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B49;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x19 == 0) goto B47;
        // cmp w0, w8
        if (ArmCondition.NE) goto B10;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B37;
        goto B44;

    B65:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B66;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B39;

    B66:
        UnresolvedCall();
        goto B68;

    B67:

    B68:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B51;
        return Result();

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask InitializeTalkDataList(int pageCharacterId)
    {
        // Async MoveNext: 1192 bytes, 78 blocks, 30 conditional branches.
        // Async call: Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkDataCache.ExistsTalkData x1
        // Async call: Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkDataCache.IsSameDataVersion x1
        // Async call: Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkDataCache.LoadFromStorage x1
        // Async call: Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkDataCache.UpdateMasterDataVersion x1
        // Async call: Sekai.CharacterArchive.Mysekai.MysekaiState.CreateTalkData x1
        // Async call: Sekai.CharacterArchive.Mysekai.MysekaiState.GetLocalTalkData x1
        // Async call: Sekai.EnvironmentConfig.get_VersionData x2
        // Generated implementations: 2, 1204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnChangePage(List<CharacterArchivePageBase> dummyPages, int pageIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 == 0) goto B17;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B20:
        if (x9 == 0) goto B21;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B13;

    B21:
        UnresolvedCall();
        goto B22;

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B20;

    B17:
        UnresolvedCall();

    B18:

    B22:
        CallIndirect(x9);
        TailCall(Sekai.CharacterArchive.Mysekai.MysekaiState.UpdateEnableCellContentButtons);
    }

    public override void OnChangeSortDropdown(int selectedIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B17;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B20:
        if (x9 == 0) goto B21;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B13;

    B21:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B20;

    B17:
        UnresolvedCall();

    B22:
        TailJumpIndirect(x3);
    }

    public override void OnEnter()
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x20 == 0) goto B18;
        CharacterArchive.MissionNotice.Setup(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        CharacterArchive.MissionNotice.ShowRoutine(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        CharacterArchive.CharacterArchiveUnitTabController.SetEnableTabs(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        CharacterArchive.Mysekai.MysekaiState.SetupCategoryTab(/* … */);
        CharacterArchive.Mysekai.MysekaiState.UpdateUnitTabDisplay(/* … */);
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        CharacterArchive.Mysekai.MysekaiState.SetupPage(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if (x0 == 0) goto B15;
        CharacterArchive.CharacterArchiveTabController.Hide(/* … */);
        if (x0 == 0) goto B15;
        CharacterArchive.CharacterArchiveUnitTabController.Hide(/* … */);
        CharacterArchive.Mysekai.MysekaiState.DisposePresenter(/* … */);
        if (x0 == 0) goto B8;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B15;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B6:
        if (x0 == 0) goto B15;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B8:
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B15;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B12:
        if (x0 == 0) goto B15;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnSelectUnitTab(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B17;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B20:
        if (x9 == 0) goto B21;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B13;

    B21:
        UnresolvedCall();
        goto B22;

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B20;

    B17:
        UnresolvedCall();

    B18:

    B22:
        CallIndirect(x9);
        TailCall(Sekai.CharacterArchive.Mysekai.MysekaiState.RefreshPage);
    }

    public override void OnSwitchSortOrder(SortOrderBy orderBy)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B17;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B20:
        if (x9 == 0) goto B21;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B13;

    B21:
        UnresolvedCall();
        goto B22;

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B20;

    B17:
        UnresolvedCall();

    B18:

    B22:
        CallIndirect(x9);
        TailCall(Sekai.CharacterArchive.Mysekai.MysekaiState.RefreshPage);
    }

    public override void OnUpdate()
    {
        return;
    }

    public override void OpenFilerDialog(Action<SortFilterDisplayStatus> onUpdateSortFilter)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.MysekaiState.<>c__DisplayClass28_0>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B20;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

    private void RefreshPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B54;
        goto B53;

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B54:
        if (x9 == 0) goto B55;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B15;

    B55:
        UnresolvedCall();
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (x22 == 0) goto B53;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B57;
        goto B53;

    B56:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B57:
        if (x9 == 0) goto B58;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B58:
        UnresolvedCall();
        goto B59;

    B34:

    B59:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B53;
        CharacterArchive.PageController.RefreshPage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B60;
        goto B53;

    B45:
        CallIndirect(x8);
        if (x0 == 0) goto B53;

    B60:
        if (x9 == 0) goto B61;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B48;

    B61:
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 == 0) goto B53;

    B51:
        TailCall(Sekai.CharacterArchive.ScreenLayerCharacterArchive.SetActiveNoContentsMessage);

    B62:
        CallIndirect(x9);
        if (x20 != 0) goto B51;

    B53:
        UnresolvedCall();
    }

    private void SaveTalkData(CharacterArchiveMysekaiCharacterTalkDataCache talkDataCache, int pageCharacterId, IReadOnlyList<CharacterArchiveMysekaiCharacterTalkData> talkDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void SetupCategoryTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B11;
        if (w8 == 0) goto B12;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        CharacterArchive.CharacterArchiveTabController.Initialize(/* … */);
        if (x0 == 0) goto B11;
        CharacterArchive.CharacterArchiveTabController.Show(/* … */);
        CharacterArchive.Mysekai.MysekaiState.ConvertCategoryTabTypeToIndex(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.CharacterArchive.CharacterArchiveTabController.SelectTab);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void SetupPage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B7;
        CharacterArchive.CharacterArchiveUnitTabController.EnableClickTabs(/* … */);
        if (x0 == 0) goto B7;
        CharacterArchive.CharacterArchiveTabController.EnableClickTabs(/* … */);
        CharacterArchive.Mysekai.MysekaiState.CreateTalkData(/* … */);
        TailCall(Sekai.CharacterArchive.Mysekai.MysekaiState.RefreshPage);

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void UpdateCells(CharacterArchivePageBase page, int pageIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 == 0) goto B17;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B20:
        if (x9 == 0) goto B21;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B13;

    B21:
        UnresolvedCall();
        goto B22;

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B20;

    B17:
        UnresolvedCall();

    B18:

    B22:
        CallIndirect(x9);
        TailCall(Sekai.CharacterArchive.State.BaseCharacterArchivePageState.SetRefreshCoroutine);
    }

    private void UpdateEnableCellContentButtons(List<CharacterArchivePageBase> dummyPages, int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        // cmp w8, #2
        if (ArmCondition.GT) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B8;

    B6:
        UnresolvedCall();

    B7:
        CallIndirect(x8);
        // cmp w22, w8
        if (ArmCondition.GE) goto B33;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x24 == 0) goto B37;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B37;
        if (x9 == 0) goto B6;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;
        goto B6;

    B23:
        goto B7;

    B24:

    B25:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B27:
        if (w8 == 0) goto B36;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogError(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B36:
        UnresolvedCall();
        goto B28;

    B37:
        UnresolvedCall();
    }

    private void UpdateUnitTabDisplay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B40;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B40;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B41;
        goto B40;

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B41:
        if (x9 == 0) goto B42;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B15;

    B42:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B28;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B44;
        goto B40;

    B43:
        CallIndirect(x9);
        if (w0 != 0) goto B18;

    B28:
        if (x20 == 0) goto B40;
        TailCall(Sekai.CharacterArchive.CharacterArchiveUnitTabController.Hide);

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B44:
        if (x9 == 0) goto B45;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B33;

    B45:
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 != 0) goto B38;
        goto B40;

    B46:
        CallIndirect(x9);
        if (x20 == 0) goto B40;

    B38:
        CharacterArchive.CharacterArchiveUnitTabController.SelectTab(/* … */);
        if (x0 == 0) goto B40;
        TailCall(Sekai.CharacterArchive.CharacterArchiveUnitTabController.Show);

    B40:
        UnresolvedCall();
    }

    private UniTask WaitCreationTalkData()
    {
        // Async MoveNext: 1904 bytes, 116 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.WriteLog x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.CharacterArchive.CharacterArchiveTabController.DisableClickTabs x1
        // Async call: Sekai.CharacterArchive.CharacterArchiveTabController.EnableClickTabs x1
        // Async call: Sekai.CharacterArchive.CharacterArchiveUnitTabController.DisableClickTabs x1
        // Async call: Sekai.CharacterArchive.CharacterArchiveUnitTabController.EnableClickTabs x1
        // Async call: Sekai.CharacterArchive.Mysekai.MysekaiState.CreateTalkData x1
        // Async call: Sekai.CharacterArchive.Mysekai.MysekaiState.RefreshPage x1
        // Async call: Sekai.CharacterArchive.Mysekai.MysekaiState.get_currentPagePresenter x1
        // Async call: Sekai.CharacterArchive.PageController.RefreshPage x1
        // Async call: Sekai.CharacterArchive.ScreenLayerCharacterArchive.ChangeEnableToggle x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 2312 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override SortFilterDisplayStatus get_CurrentSortFilterDisplayStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B17;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B21:
        if (x9 == 0) goto B22;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B13;

    B22:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B21;

    B17:
        UnresolvedCall();

    B23:
        TailJumpIndirect(x2);
    }

    private IMysekaiPagePresenter get_currentPagePresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B8:
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    private void onClickCategoryTab(int selected)
    {
        CharacterArchive.Mysekai.MysekaiState.ConvertCategoryTabIndexToType(/* … */);
        // cmp w8, w0
        if (ArmCondition.EQ) goto B3;
        CharacterArchive.Mysekai.MysekaiState.UpdateUnitTabDisplay(/* … */);
        CharacterArchive.Mysekai.MysekaiState.SetupPage(/* … */);
        if (x20 == 0) goto B3;
        CallIndirect(x9);
        CallIndirect(x8);

    B3:
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
