// Sekai.MasterVirtualLive
namespace Sekai;

class MasterVirtualLive
{
    public MasterVirtualLive()
    {
        TailCall(System.Object..ctor);
    }

    public string GetAppealText(string state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;

    B4:
        // cmp w9, w10
        if (ArmCondition.GE) goto B9;
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        if (x8 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return Result();

    B10:
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B14;
        if (x8 == 0) goto B8;
        return Result();

    B14:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        // Generated implementations: 2, 48 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B12;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x20 == 0) goto B20;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B26;

    B20:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B22:
        if (w8 == 0) goto B29;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public void UpdateVirtualLiveType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public DateTime get_EndTime()
    {
        return Result();
    }

    public bool get_HasAfterEvent()
    {
        // Generated implementations: 1, 24 bytes total.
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
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public bool get_IsGroupingVirtualLive()
    {
        // cmp w8, #0
        return Result();
    }

    public DateTime get_RankingAnnounceTime()
    {
        return Result();
    }

    public MasterVirtualLiveSchedule[] get_SortedVirtualLiveSchedules()
    {
        return Result();
    }

    public MasterVirtualLiveTotalCheerPointReward[] get_SortedVirtualLiveTotalCheerPointRewards()
    {
        return Result();
    }

    public DateTime get_StartTime()
    {
        return Result();
    }

    public VirtualLivePlatformType get_VirtualLivePlatformType()
    {
        return Result();
    }

    public VirtualLiveType get_VirtualLiveType()
    {
        return Result();
    }

    private void set_EndTime(DateTime value)
    {
        return;
    }

    private void set_RankingAnnounceTime(DateTime value)
    {
        return;
    }

    private void set_SortedVirtualLiveSchedules(MasterVirtualLiveSchedule[] value)
    {
        TailCall(Unresolved);
    }

    private void set_SortedVirtualLiveTotalCheerPointRewards(MasterVirtualLiveTotalCheerPointReward[] value)
    {
        TailCall(Unresolved);
    }

    private void set_StartTime(DateTime value)
    {
        return;
    }

    public void set_VirtualLivePlatformType(VirtualLivePlatformType value)
    {
        return;
    }

    private void set_VirtualLiveType(VirtualLiveType value)
    {
        return;
    }

}
