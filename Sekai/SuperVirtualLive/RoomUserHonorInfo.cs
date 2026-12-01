// Sekai.SuperVirtualLive.RoomUserHonorInfo
namespace Sekai.SuperVirtualLive;

class RoomUserHonorInfo
{
    public RoomUserHonorInfo()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public RoomUserHonorInfo(UserProfileHonor profileHonor, UserHonorMission userHonorMission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        _ = UserProfileHonor.Type;
        _ = UserProfileHonor.BondsViewType;
        if (x21 == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B10:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B4;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B4:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B20:
        UnresolvedCall();
    }

    public RoomUserHonorInfo(int id, int level, int honorMissionProgress)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public RoomUserHonorInfo(int id, int level, int honorMissionProgress, int bondsWordId, HonorViewType viewType)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public int get_BondsViewType()
    {
        return Result();
    }

    public int get_BondsWordId()
    {
        return Result();
    }

    public int get_HonorBackgroundId()
    {
        return Result();
    }

    public int get_HonorMissionProgress()
    {
        return Result();
    }

    public int get_HonorWordId()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public int get_Level()
    {
        return Result();
    }

    public int get_Type()
    {
        return Result();
    }

    public void set_BondsViewType(int value)
    {
        return;
    }

    public void set_BondsWordId(int value)
    {
        return;
    }

    public void set_HonorBackgroundId(int value)
    {
        return;
    }

    public void set_HonorMissionProgress(int value)
    {
        return;
    }

    public void set_HonorWordId(int value)
    {
        return;
    }

    public void set_Id(int value)
    {
        return;
    }

    public void set_Level(int value)
    {
        return;
    }

    public void set_Type(int value)
    {
        return;
    }

}
