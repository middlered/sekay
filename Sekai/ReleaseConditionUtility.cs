// Sekai.ReleaseConditionUtility
namespace Sekai;

class ReleaseConditionUtility
{
    public static MasterIngameCutinCharacters GetMasterInGameCutInCharacter(int releaseConditionId)
    {
        // Generated implementations: 1, 236 bytes total.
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
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterIngameCutinCharacterMap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool IsClear(MasterReleaseCondition condition)
    {
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x0, #0
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsClear(MasterUnitStoryEpisode episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        UserDataManager.GetReleaseCondition(/* … */);
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x20, #0
        // ccmp x0, #0, #4, ne
        return Result();

    B7:
        // cmp x20, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsClear(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsClearOrReleasedByDate(int id)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;

    B6:
        UserDataManager.GetReleaseCondition(/* … */);
        if (x0 == 0) goto B9;

    B8:
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.GetCurrentTime(/* … */);
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x19
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B20;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.DateTime.op_LessThanOrEqual(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        return Result();

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public static bool NeedsUpdateUserDateReleaseConditions(int eventId, DateTime dateTime)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterReleaseConditionMap(/* … */);
        if (x0 == 0) goto B40;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B40;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x23 == 0) goto B38;
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x15
        if (ArmCondition.NE) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B62;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B62;

    B23:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        WorldBloomChapterUtility.GetChapterByEventIdAndGameCharacterId(/* … */);
        if (x0 == 0) goto B33;
        _ = ApiData.MasterWorldBloom.ChapterStartAt;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        System.DateTime.op_LessThanOrEqual(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B28:
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #0x16
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        System.DateTime.op_LessThanOrEqual(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B32:
        goto B34;

    B33:

    B34:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B58;
        goto B35;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
