// Sekai.CardDetailMemorialViewData.MissionInfo
namespace Sekai;

class CardDetailMemorialViewData.MissionInfo
{
    public MissionInfo(MasterCardMemorializationMission masterMemorializationMission, int progress, bool isCompleted, MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Min(/* … */);
        CardDetailMemorialViewData.MissionInfo.GetEndAt(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private static Nullable<DateTime> GetEndAt(MasterCardMemorializationMission mission, MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        CardMemorialUtility.GetMissionDeadline(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.TimestampToDateTime(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B9:
        return Result();
    }

    public Nullable<DateTime> get_EndAt()
    {
        return Result();
    }

    public bool get_IsCompleted()
    {
        return Result();
    }

    public MasterCardMemorializationMission get_MasterMemorializationMission()
    {
        return Result();
    }

    public int get_Progress()
    {
        return Result();
    }

}
