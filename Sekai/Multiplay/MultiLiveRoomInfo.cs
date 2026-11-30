// Sekai.Multiplay.MultiLiveRoomInfo
namespace Sekai.Multiplay;

class MultiLiveRoomInfo
{
    public MultiLiveRoomInfo()
    {
        TailCall(System.Object..ctor);
    }

    public void Reset()
    {
        UnresolvedCall();
        return;
    }

    public MultiLiveRoomProperty.RoomStepType get_CurrentStep()
    {
        return Result();
    }

    public int get_MemberCount()
    {
        return Result();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public string get_ShuffleChosenUserId()
    {
        return Result();
    }

    public int[] get_ShuffleMusicIds()
    {
        return Result();
    }

    public void set_CurrentStep(MultiLiveRoomProperty.RoomStepType value)
    {
        return;
    }

    public void set_MemberCount(int value)
    {
        return;
    }

    public void set_MusicId(int value)
    {
        return;
    }

    public void set_ShuffleChosenUserId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ShuffleMusicIds(int[] value)
    {
        TailCall(Unresolved);
    }

}
