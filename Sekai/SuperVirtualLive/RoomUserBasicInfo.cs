// Sekai.SuperVirtualLive.RoomUserBasicInfo
namespace Sekai.SuperVirtualLive;

class RoomUserBasicInfo
{
    public RoomUserBasicInfo()
    {
        TailCall(System.Object..ctor);
    }

    public int get_CardId()
    {
        return Result();
    }

    public int get_CardLevel()
    {
        return Result();
    }

    public int get_CardMasterRank()
    {
        return Result();
    }

    public string get_DefaultImage()
    {
        return Result();
    }

    public bool get_IsTraining()
    {
        return Result();
    }

    public RoomUserHonorInfo get_MainHonor()
    {
        return Result();
    }

    public bool get_ShouldPlayMemorialAnimation()
    {
        return Result();
    }

    public RoomUserHonorInfo[] get_SubHonors()
    {
        return Result();
    }

    public int get_TotalPowerIncludeBuff()
    {
        return Result();
    }

    public void set_CardId(int value)
    {
        return;
    }

    public void set_CardLevel(int value)
    {
        return;
    }

    public void set_CardMasterRank(int value)
    {
        return;
    }

    public void set_DefaultImage(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsTraining(bool value)
    {
        return;
    }

    public void set_MainHonor(RoomUserHonorInfo value)
    {
        TailCall(Unresolved);
    }

    public void set_ShouldPlayMemorialAnimation(bool value)
    {
        return;
    }

    public void set_SubHonors(RoomUserHonorInfo[] value)
    {
        TailCall(Unresolved);
    }

    public void set_TotalPowerIncludeBuff(int value)
    {
        return;
    }

}
