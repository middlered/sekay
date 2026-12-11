// Sekai.WorldBloomChapterUtility
namespace Sekai;

class WorldBloomChapterUtility
{
    public static List<UIPartsCharacterSelectorCell.ViewData> CollectCharacterTabCellViewData(bool showsTotalCell, Nullable<int> eventId, string bannerName)
    {
        // Generated implementations: 1, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass19_0>(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        WorldBloomChapterUtility.CollectWorldBloomMaster(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w21 != 0) goto B28;
        goto B21;

    B8:
        WorldBloomChapterUtility.CollectDisplayableWorldBloomMasters(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w21 == 0) goto B21;

    B28:
        WorldBloomChapterUtility.GetWorldBloomUnitType(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsCharacterSelectorCell.ViewData>(/* … */);
        if (x21 == 0) goto B23;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        WorldBloomChapterUtility.GetChapterCellBackgroundColor(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    public static IEnumerable<MasterWorldBloom> CollectDisplayableWorldBloomMasters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = EventUtility.DisplayableWorldBloomEvent;
        if (x0 == 0) goto B4;
        TailCall(Sekai.WorldBloomChapterUtility.CollectWorldBloomMaster);

    B4:
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B6:
        if (w8 == 0) goto B11;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B12:
        UnresolvedCall();
        return Result();
    }

    public static MasterWorldBloom[] CollectExtraChapterWorldBloomMasters(int eventId)
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass22_0>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        WorldBloomChapterUtility.CollectWorldBloomMaster(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static IEnumerable<MasterWorldBloom> CollectOpenWorldBloomMasters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.GetOpenedWorldBloomEventMaster(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.WorldBloomChapterUtility.CollectWorldBloomMaster);

    B4:
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B6:
        if (w8 == 0) goto B11;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B12:
        UnresolvedCall();
        return Result();
    }

    public static IEnumerable<MasterEvent> CollectWorldBloomEventMaster()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterEvents(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static IEnumerable<MasterWorldBloom> CollectWorldBloomMaster(int eventId)
    {
        // Generated implementations: 4, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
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

    B33:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass1_0>(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B25;

    B19:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B21:
        if (w8 == 0) goto B28;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B30:
        UnresolvedCall();
    }

    public static SupportDeckData[] CreateSupportDeckDataArray(int eventId, int mainDeckLeaderCardId)
    {
        // Generated implementations: 2, 496 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass23_0>(/* … */);
        if (x19 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        WorldBloomChapterUtility.GetDisplayableWorldBloomMastersCharacterIds(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public static UserWorldBloomSupportDeckUpdate[] CreateSupportDeckUpdates(SupportDeckData[] supportDeckDataArray)
    {
        // Generated implementations: 1, 76 bytes total.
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B34;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B35;
        if (w8 == 0) goto B36;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterEvent(/* … */);
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;

    B42:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass27_0>(/* … */);
        // cmp x28, x8
        if (ArmCondition.HS) goto B36;
        if (x23 == 0) goto B35;
        UnresolvedCall();
        if (x24 == 0) goto B35;
        if (w21 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterConfigToInt(/* … */);

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x24 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B24;
        if (x0 == 0) goto B35;
        SupportDeckData.IsSameUserWorldBloomSupportDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x0 == 0) goto B35;
        SupportDeckData.GetConvertedUserWorldBloomSupportDeck(/* … */);
        if (x0 == 0) goto B35;
        SupportDeckData.IsEmptyDeck(/* … */);
        UnresolvedCall();
        goto B28;

    B24:
        if (x0 == 0) goto B35;
        SupportDeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x0 == 0) goto B35;
        SupportDeckData.GetConvertedUserWorldBloomSupportDeck(/* … */);
        UnresolvedCall();

    B28:
        CallConstructor<UserWorldBloomSupportDeckUpdate>(/* … */);
        if (x20 == 0) goto B35;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B35;
        // cmp x28, x8
        if (ArmCondition.LT) goto B42;

    B32:
        if (x20 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B34:
        return Result();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public static int[] CreateValidSupportDeckCharacterIdArray(int gameCharacterId)
    {
        // Generated implementations: 2, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass26_0>(/* … */);
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static MasterWorldBloom GetChapterByEventIdAndGameCharacterId(int eventId, int gameCharacterId)
    {
        // Generated implementations: 6, 780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass12_0>(/* … */);
        if (x19 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x21 != 0) goto B24;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    private static Color GetChapterCellBackgroundColor(Nullable<int> characterId, Nullable<UnitType> unitType)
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
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        ColorUtility.GetCharacterColor(/* … */);
        return Result();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        return Result();

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if (w19 != 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        return Result();

    B11:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnitUtility.GetUnitColor(/* … */);
        return Result();
    }

    private static int GetChapterCharacterId(MasterWorldBloom masterWorldBloom)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DeckUtility.GetMainDeck(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B11;
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static int GetChapterCountByEventId(int eventId)
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass8_0>(/* … */);
        if (x20 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static string GetChapterEpisodeTitle(int eventStoryId, int episodeNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterEvent(/* … */);
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B6;
        return Result();

    B6:
        if (x19 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        TailCall(Sekai.WorldBloomChapterUtility.GetCharacterChapterEpisodeTitle);

    B16:
        TailCall(Sekai.WorldBloomChapterUtility.GetNonCharacterChapterEpisodeTitle);

    B12:
        UnresolvedCall();
    }

    private static string GetCharacterChapterEpisodeTitle(EventStoryEpisode episodeMaster)
    {
        // Generated implementations: 2, 528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B70;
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

    B70:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass16_0>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterEventStoryEpisodesByEventStoryId(/* … */);
        if (x0 == 0) goto B33;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B34;

    B33:
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B34:
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.NE) goto B56;
        if (x8 == 0) goto B25;
        TailCall(Sekai.WorldBloomChapterUtility.GetEpisodeCharacterFullName);

    B40:
        if (x8 == 0) goto B25;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B42;

    B9:
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w8 == 0) goto B50;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CP.LogUtility.LogError(/* … */);
        goto B68;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B52:
        if (x8 == 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B42;
        goto B9;

    B56:
        if (w9 == 0) goto B59;
        if (x1 != 0) goto B63;
        goto B60;

    B59:
        UnresolvedCall();
        if (x1 != 0) goto B63;

    B60:
        if (w10 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        WorldBloomChapterUtility.GetEpisodeCharacterFullName(/* … */);
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        // cmp w20, w19
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B18:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B21:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        WordingManager.GetFormat(/* … */);

    B68:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Nullable<int> GetCurrentChapterCharacterId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if (x0 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B4:
        return Result();
    }

    public static int GetDifferentTypeBonusRateByTypeCount(int typeCount)
    {
        // cmp w0, #2
        if (ArmCondition.LE) goto B12;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B5;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #5
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.ClientConfig.Live.get_DifferentTypeBonusCount5Rate);

    B12:
        // cmp w0, #1
        if (ArmCondition.EQ) goto B2;
        // cmp w0, #2
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.ClientConfig.Live.get_DifferentTypeBonusCount2Rate);

    B5:
        TailCall(Sekai.ClientConfig.Live.get_DifferentTypeBonusCount3Rate);

    B6:
        TailCall(Sekai.ClientConfig.Live.get_DifferentTypeBonusCount4Rate);

    B2:
        TailCall(Sekai.ClientConfig.Live.get_DifferentTypeBonusCount1Rate);

    B3:
        return Result();
    }

    private static IEnumerable<int> GetDisplayableWorldBloomMastersCharacterIds()
    {
        // Generated implementations: 2, 168 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        WorldBloomChapterUtility.CollectDisplayableWorldBloomMasters(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        WorldBloomChapterUtility.CollectDisplayableWorldBloomMasters(/* … */);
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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>);
    }

    public static string GetEpisodeCharacterFullName(int eventStoryId, int episodeNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        if (x0 == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w19 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B14;
        _ = MasterGameCharacter.FullName;
        if (x0 == 0) goto B14;
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static int GetGameCharacterId(MasterEvent masterEvent, int chapterNo)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass6_0>(/* … */);
        if (x21 == 0) goto B7;
        if (x19 == 0) goto B7;
        WorldBloomChapterUtility.CollectWorldBloomMaster(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static UniTask<Nullable<long>> GetMyTotalRankingPlace()
    {
        // Async MoveNext: 968 bytes, 44 blocks, 14 conditional branches.
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Service.EventRankingDataService..ctor x1
        // Async call: Sekai.Service.EventRankingDataService.Connect x1
        // Async call: Sekai.WorldBloomChapterUtility.GetOpenedWorldBloomEventMaster x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Generated implementations: 2, 1060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static string GetNonCharacterChapterEpisodeTitle(EventStoryEpisode episodeMaster)
    {
        // Generated implementations: 5, 176 bytes total.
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
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass17_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B72;
        if (x0 == 0) goto B72;
        MasterDataManager.GetMasterEventStoryEpisodesByEventStoryId(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B13:
        if (w8 == 0) goto B66;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x22 != 0) goto B25;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B72;
        UnresolvedCall();
        if (w8 == 0) goto B77;
        if (x1 != 0) goto B79;
        goto B30;

    B77:
        UnresolvedCall();
        if (x1 != 0) goto B79;

    B30:
        if (w9 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B79:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B72;
        // cmp w8, w9
        if (ArmCondition.GE) goto B36;
        goto B39;

    B36:
        if (x9 == 0) goto B72;
        // cmp w8, w9
        if (ArmCondition.LE) goto B55;

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.Get(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B63;
        System.Linq.Enumerable.ElementAt<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B72;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        // cmp w21, w19
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B72;
        if (x20 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B48:
        if (w8 == 0) goto B73;
        UnresolvedCall();
        if (x21 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B51:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B73;
        UnresolvedCall();
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        WordingManager.GetFormat(/* … */);
        goto B63;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B69;

    B57:
        if (w8 == 0) goto B70;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        CP.LogUtility.LogError(/* … */);

    B63:
        return Result();

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B58;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterWorldBloom GetOpenMasterWorldBloom(DateTime dateTime)
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass10_0>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        if (w8 == 0) goto B11;

    B6:
        TimeUtility.DateTimeToTimestamp(/* … */);
        if (x19 != 0) goto B12;
        goto B14;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        TimeUtility.DateTimeToTimestamp(/* … */);
        if (x19 == 0) goto B14;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterWorldBloomAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public static MasterEvent GetOpenedWorldBloomEventMaster(DateTime dateTime)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass7_0>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.DateTime.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        if (w8 == 0) goto B11;

    B6:
        TimeUtility.DateTimeToTimestamp(/* … */);
        if (x20 == 0) goto B12;

    B7:
        WorldBloomChapterUtility.CollectWorldBloomEventMaster(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        TimeUtility.DateTimeToTimestamp(/* … */);
        if (x20 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static UniTask<Nullable<long>> GetRankingPlaceByCharacterId(int eventId, int gameCharacterId, EventRankingAPIType rankingAPIType = (EventRankingAPIType)0)
    {
        // Async MoveNext: 1216 bytes, 49 blocks, 15 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Service.EventRankingDataService..ctor x1
        // Async call: Sekai.Service.EventRankingDataService.Connect x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1344 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static string GetSDCharacterSpriteName(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static ValueTuple<decimal, decimal> GetSupportDeckBonus(int gameCharacterId, UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        WorldBloomChapterUtility.GetTotalSupportDeckBonus(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Multiply(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public static float GetSupportDeckCharacterBonus(int gameCharacterId, MasterCard masterCard, MasterWorldBloomSupportDeckCharacterBonus[] masterWorldBloomSupportDeckCharacterBonusArray)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass31_0>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        goto B6;

    B5:

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static int GetSupportDeckEffectiveCharacterId(MasterEvent masterEvent, SupportDeckData supportDeckData, DeckView.DeckData deckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B9;
        _ = DeckView.DeckData.LeaderCardId;
        if (x21 == 0) goto B9;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B8;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static float GetSupportDeckMasterRankBonus(UserCard userCard, MasterWorldBloomSupportDeckMasterRankBonus[] masterWorldBloomSupportDeckMasterRankBonusArray)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass33_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static List<UserCard> GetSupportDeckMemberBonusHighOrder(int gameCharacterId)
    {
        // Generated implementations: 2, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass28_0>(/* … */);
        if (x19 == 0) goto B6;
        CharacterUtility.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public static float GetSupportDeckSkillLevelBonus(UserCard userCard, MasterWorldBloomSupportDeckSkillLevelBonus[] masterWorldBloomSupportDeckSkillLevelBonusArray)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass32_0>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static decimal GetTotalSupportDeckBonus(int gameCharacterId, UserCard userCard)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 != 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B22;

    B6:
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterWorldBloomSupportDeckBonus(/* … */);
        EventUtility.GetDisplayableMasterEvent(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B13;
        goto B22;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;

    B13:
        MasterDataManager.GetMasterWorldBloomSupportDeckUnitEventLimitedBonus(/* … */);
        if (x23 == 0) goto B22;
        WorldBloomChapterUtility.GetSupportDeckCharacterBonus(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        WorldBloomChapterUtility.GetSupportDeckSkillLevelBonus(/* … */);
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        WorldBloomChapterUtility.GetSupportDeckMasterRankBonus(/* … */);
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        if (x24 == 0) goto B20;
        if (w8 != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        System.Decimal.op_Explicit(/* … */);
        TailCall(System.Decimal.op_Addition);

    B20:
        if (w8 != 0) goto B27;
        goto B26;

    B22:
        UnresolvedCall();
    }

    public static UnitType GetWorldBloomUnitType(MasterWorldBloom[] displayableWorldBloomMasters)
    {
        // Generated implementations: 2, 124 bytes total.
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

    B2:
        if (x19 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B18;

    B17:
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B18:
        // cmp w8, #1
        if (ArmCondition.GT) goto B22;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        WorldBloomChapterUtility.GetChapterCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B23;
        goto B23;

    B22:

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public static bool IsFinalChapterEvent(MasterEvent masterEvent)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        WorldBloomChapterUtility.CollectWorldBloomMaster(/* … */);
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);
    }

    public static bool IsOpenWorldBloomEvent(DateTime dateTime)
    {
        WorldBloomChapterUtility.GetOpenedWorldBloomEventMaster(/* … */);
        // cmp x0, #0
        return Result();
    }

    public static SupportDeckData[] ResetSupportDeckDataArray(int eventId, int mainDeckLeaderCardId)
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<WorldBloomChapterUtility.<>c__DisplayClass24_0>(/* … */);
        if (x21 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        WorldBloomChapterUtility.GetDisplayableWorldBloomMastersCharacterIds(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

}
