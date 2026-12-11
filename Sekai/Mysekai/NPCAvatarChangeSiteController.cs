// Sekai.Mysekai.NPCAvatarChangeSiteController
namespace Sekai.Mysekai;

class NPCAvatarChangeSiteController
{
    static NPCAvatarChangeSiteController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        TailCall(Unresolved);
    }

    public NPCAvatarChangeSiteController()
    {
        TailCall(System.Object..ctor);
    }

    private static bool AllCharacterArrived(IList<NPCAvatarChangeSiteData> dataList)
    {
        // Generated implementations: 1, 56 bytes total.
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
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);
    }

    private static List<NPCAvatarChangeSiteData> AllCharacterMoveOutChangeSiteDataList(MysekaiSiteType targetSiteType)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B45;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B10:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B20;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B5;
        UnresolvedCall();
        if (x19 == 0) goto B21;
        UnresolvedCall();
        goto B5;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B50:
        return Result();

    B51:
        UnresolvedCall();
        goto B22;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B50;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void Cancel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B8:
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B17;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B17;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        if (w8 == 0) goto B16;
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    private static UniTask ChangeSiteAsync(List<NPCAvatarChangeSiteData> moveCharacterDataList, CancellationToken ct)
    {
        // Async MoveNext: 2216 bytes, 124 blocks, 48 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteController.MoveNPC x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x2
        // Generated implementations: 2, 2228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.NPCAvatarChangeSiteController.Cancel);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarChangeSiteController.Cancel);
    }

    private static MysekaiTalkData[] GetMasterTalksByFixtures(ICollection<FixtureController> putFixtures, bool onlyUnRead = false)
    {
        // Generated implementations: 3, 544 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    private static bool HasCharactersMovedAsExpected(NPCAvatarChangeSiteData notArrivedCharacterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x8 == 0) goto B23;
        if (x10 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.LO) goto B20;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B24;

    B20:
        if (x9 == 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.LO) goto B23;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B24;

    B23:
        return Result();

    B24:
        return Result();

    B6:
        UnresolvedCall();
    }

    private static bool IsMatchCharacterCondition(MasterMysekaiCharacterTalk talk, NPCAvatarPresenter npc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B7;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private static bool IsMatchFixtureIsInHouse(int[] inHouseFixtureIds, MasterMysekaiCharacterTalk talk, NPCAvatarPresenter npc)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        if (x0 == 0) goto B14;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B15;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);

    B14:
        return Result();

    B15:
        return Result();
    }

    public static void LotteryChangeSiteCharacters(MysekaiSiteType targetSiteType)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B41;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B6;

    B41:
        UnresolvedCall();
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;
        goto B39;

    B43:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;

    B11:
        if (x8 == 0) goto B39;
        System.Int64.ToString(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (w8 == 0) goto B27;
        Mysekai.NPCAvatarChangeSiteController.Cancel(/* … */);
        if (w19 == 0) goto B28;

    B17:
        // cmn w8, #3
        if (ArmCondition.HS) goto B31;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B20:
        if (w8 == 0) goto B37;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        Mysekai.NPCAvatarChangeSiteController.Cancel(/* … */);
        if (w19 != 0) goto B17;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.NPCAvatarChangeSiteController.AllCharacterMoveOutChangeSiteDataList(/* … */);
        goto B46;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.NPCAvatarChangeSiteController.LotteryChangeSiteDataList(/* … */);

    B46:
        UnresolvedCall();
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B39:
        UnresolvedCall();
    }

    private static List<NPCAvatarChangeSiteData> LotteryChangeSiteDataList(MysekaiSiteType targetSiteType)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.NPCAvatarChangeSiteController.LotteryCharacters(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B46;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B11:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B21;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        // cmp w8, w20
        if (ArmCondition.EQ) goto B6;
        UnresolvedCall();
        if (x19 == 0) goto B22;
        UnresolvedCall();
        goto B6;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B51:
        return Result();

    B52:
        UnresolvedCall();
        goto B23;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B51;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static List<NPCAvatarPresenter> LotteryCharacters(MysekaiSiteType siteType)
    {
        // Generated implementations: 10, 472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B103;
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

    B103:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B73;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B73;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B73;
        if (x9 == 0) goto B76;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B9;

    B76:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B73;

    B77:
        CallIndirect(x9);
        if (x0 == 0) goto B73;

    B14:
        _ = Mysekai.MysekaiSiteModel.SiteId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        if (x0 == 0) goto B86;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B73;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        Mysekai.NPCAvatarChangeSiteController.GetMasterTalksByFixtures(/* … */);
        if (x0 != 0) goto B23;
        goto B28;

    B22:
        UnresolvedCall();
        Mysekai.NPCAvatarChangeSiteController.GetMasterTalksByFixtures(/* … */);
        if (x0 == 0) goto B28;

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B87;
        if (x1 == 0) goto B48;

    B80:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B52;
        goto B73;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.NPCAvatarChangeSiteController.GetMasterTalksByFixtures(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B33;
        if (x22 != 0) goto B37;
        goto B34;

    B33:
        UnresolvedCall();
        if (x22 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B86;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B73;
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B73;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B94;
        if (x1 != 0) goto B98;
        goto B95;

    B86:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B102;

    B87:
        UnresolvedCall();
        if (x1 != 0) goto B80;

    B48:
        if (w9 != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B73;

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B73;
        _ = Mysekai.MysekaiTalkData.MasterMysekaiCharacterTalk;
        if (x0 == 0) goto B73;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B90;
        if (x21 != 0) goto B69;
        goto B91;

    B90:
        UnresolvedCall();
        if (x21 != 0) goto B69;

    B91:
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B69:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        goto B101;

    B94:
        UnresolvedCall();
        if (x1 != 0) goto B98;

    B95:
        if (w9 != 0) goto B97;
        UnresolvedCall();

    B97:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B98:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:

    B101:
        System.Math.Min(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B102:
        return Result();

    B73:
        UnresolvedCall();
    }

    private static List<NPCAvatarPresenter> LotteryRandomNpcs(List<NPCAvatarPresenter> npcs, int count)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private static UniTask MonitorCharacterObjectiveAsync(NPCAvatarChangeSiteData moveCharacterData, CancellationToken token)
    {
        // Async MoveNext: 1172 bytes, 75 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteController.HasCharactersMovedAsExpected x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_unscaledDeltaTime x1
        // Generated implementations: 2, 1184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void MoveNPC(NPCAvatarChangeSiteData moveCharacterDataList)
    {
        // cmp w20, #1
        if (ArmCondition.NE) goto B48;
        if (x1 == 0) goto B11;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B48;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.NPCAvatarAIModel.SetSiteChangeObjective(/* … */);
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarInterruptData>(/* … */);
        TailCall(Unresolved);

    B48:
        return;

    B11:
        UnresolvedCall();
    }

    private static void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Unresolved);
    }

    public static UniTask StartChangeSiteLoop(CancellationToken ct)
    {
        // Async MoveNext: 2372 bytes, 141 blocks, 62 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ClientConfig.Mysekai.get_CharacterChangeSiteIntervalSecond x1
        // Async call: Sekai.ClientConfig.Mysekai.get_CharacterChangeSiteRate x1
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteController.AllCharacterArrived x1
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteController.Cancel x1
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteController.Reset x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Random.Range x1
        // Generated implementations: 3, 2388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
