// Sekai.WorldBloomPairUtility
namespace Sekai;

class WorldBloomPairUtility
{
    public static IReadOnlyList<MasterWorldBloomPairPointReward> CollectPairPointRewards(int eventId, int gameCharacterUnitGroupId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterWorldBloomPairPointRewardsByEventId(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static IReadOnlyList<MasterGameCharacterUnitGroup> CollectPairs(int eventId)
    {
        // Generated implementations: 2, 228 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterWorldBloomPairPointRewardsByEventId(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        return Result();

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public static MasterGameCharacterUnitGroup FindPair(int eventId, int gameCharacterIdA, int gameCharacterIdB)
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        WorldBloomPairUtility.CollectPairs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static MasterGameCharacterUnitGroup FindPairByHonorGroupId(int honorGroupId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterPairHonorAll(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacterUnitGroup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static int GetChapterEventPoint(int eventId, int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUserWorldBloomByEventIdAndCharacterId(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static int GetLeftCharacterId(int eventId, MasterGameCharacterUnitGroup pair)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterWorldBloomByEventIdAndCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterWorldBloomByEventIdAndCharacterId(/* … */);
        // cmp x22, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        goto B17;

    B16:
        // cmp w8, w9

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
        UnresolvedCall();
    }

    public static long GetPairEventPoint(int eventId, MasterGameCharacterUnitGroup pair)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UserDataManager.GetUserWorldBloomByEventIdAndCharacterId(/* … */);
        if (x0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UserDataManager.GetUserWorldBloomByEventIdAndCharacterId(/* … */);
        if (x0 == 0) goto B18;
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        System.Math.Min(/* … */);
        return Result();

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        if (w8 != 0) goto B15;
        goto B14;

    B20:
        UnresolvedCall();
    }

    public static string GetPairName(MasterGameCharacterUnitGroup pair)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        UnresolvedCall();
        CharacterUtility.GetCharacterFullName(/* … */);
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B10:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        CharacterUtility.GetCharacterFullName(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.WordingManager.GetFormat);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsPairEvent(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterWorldBloomPairPointRewardsByEventId(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool TryResolveUnlockPairStory(MasterTopic topic, out MasterPairStoryEpisode episode, out string message)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B54;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterPairStoryEpisode(/* … */);
        if (x0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B29;
        if (w9 == 0) goto B42;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B43;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B44;
        UnresolvedCall();
        WorldBloomPairUtility.GetPairName(/* … */);
        if (x22 == 0) goto B55;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B58;

    B16:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        if (x23 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B59;

    B19:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B57;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.GetFormat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B45;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B36:
        if (w8 == 0) goto B33;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        goto B52;

    B42:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 != 0) goto B11;

    B43:
        return Result();

    B44:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B24;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B46:
        if (w8 == 0) goto B26;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:

    B52:
        CP.LogUtility.LogError(/* … */);

    B53:
        return Result();

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B69;

    B56:
        UnresolvedCall();
        goto B69;

    B57:
        UnresolvedCall();
        goto B69;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        goto B69;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        goto B69;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        CP.LogUtility.LogException(/* … */);
        goto B53;

    B68:
        UnresolvedCall();
        UnresolvedCall();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
    }

}
