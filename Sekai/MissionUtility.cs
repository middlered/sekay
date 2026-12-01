// Sekai.MissionUtility
namespace Sekai;

class MissionUtility
{
    public MissionUtility()
    {
        TailCall(System.Object..ctor);
    }

    private static List<BeginnerMissionCell.ViewData> GetBeginnerMissionCellViewDataList()
    {
        // Generated implementations: 2, 88 bytes total.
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
        if (x0 == 0) goto B27;
        UserDataManager.GetBeginnerMissionBehaviorType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B15;
        if (w0 != 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterBeginnerMissions(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x1 != 0) goto B34;
        if (w10 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B25;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterBeginnerMissionV2s(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x20 != 0) goto B24;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B25:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B26:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B27:
        UnresolvedCall();
    }

    public static BeginnerMissionCell.ViewData GetBeginnerMissionV2ViewData(MasterBeginnerMissionV2 missionV2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        UserDataManager.GetBeginnerMissionV2(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B6;
        UserDataManager.GetMissionStatus(/* … */);
        UnresolvedCall();
        CallConstructor<BeginnerMissionCell.ViewData>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static BeginnerMissionCell.ViewData GetBeginnerMissionViewData(MasterBeginnerMission mission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        UserDataManager.GetBeginnerMission(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B6;
        UserDataManager.GetMissionStatus(/* … */);
        UnresolvedCall();
        CallConstructor<BeginnerMissionCell.ViewData>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static EventMissionCellViewData GetEventMissionViewData(MasterEventMission mission, bool isVersion2)
    {
        // Generated implementations: 2, 156 bytes total.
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
        if (x20 == 0) goto B19;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x8 == 0) goto B19;
        if (x21 == 0) goto B19;
        UserDataManager.GetMissionStatus(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterEventMissionSelectableRewards(/* … */);
        if (x0 == 0) goto B22;
        if (w9 == 0) goto B23;
        goto B24;

    B22:
        goto B17;

    B23:
        UnresolvedCall();

    B24:
        if (x1 != 0) goto B27;
        if (w10 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B17:
        UnresolvedCall();
        CallConstructor<MasterEventMissionModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UserDataManager.GetEventMissionList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<EventMissionCellViewData>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public static int GetIdByPageType(ScreenLayerMission.PageType type)
    {
        // cmp w8, #4
        return Result();
    }

    public static ScreenLayerMission.PageType GetPageTypeById(int tabNum)
    {
        // cmp w8, #4
        return Result();
    }

    public static List<BeginnerMissionCell.ViewData> GetUserBeginnerMissions()
    {
        // Generated implementations: 1, 24 bytes total.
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
        MissionUtility.GetBeginnerMissionCellViewDataList(/* … */);
        if (x0 == 0) goto B37;
        if (w8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B19;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B34;
        _ = UserMissionStatus.MissionStatus;
        if (w0 != 0) goto B5;
        if (x19 == 0) goto B35;
        UnresolvedCall();
        goto B5;

    B19:
        if (x19 == 0) goto B33;
        UnresolvedCall();
        goto B5;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (w8 == 0) goto B53;
        if (x1 != 0) goto B55;
        goto B27;

    B25:
        goto B31;

    B53:
        UnresolvedCall();
        if (x1 != 0) goto B55;

    B27:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B31:
        return Result();

    B32:
        UnresolvedCall();
        goto B36;

    B33:
        UnresolvedCall();
        goto B36;

    B34:
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasBeginnerMissionV2s()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterBeginnerMissionV2s(/* … */);
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B6:

    B7:

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        MissionUtility.GetBeginnerMissionV2ViewData(/* … */);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B6;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        goto B7;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        // cmp w20, #0
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasBeginnerMissions()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterBeginnerMissions(/* … */);
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B6:

    B7:

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        MissionUtility.GetBeginnerMissionViewData(/* … */);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B6;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        goto B7;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        // cmp w20, #0
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool LiveMissionInSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterLiveMissionPeriodNow(/* … */);
        // cmp x0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

}
