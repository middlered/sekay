// Sekai.Streaming.CharacterDataOld
namespace Sekai.Streaming;

class CharacterDataOld
{
    public CharacterDataOld()
    {
        TailCall(System.Object..ctor);
    }

    public int get_id()
    {
        return Result();
    }

    public PoseDataOld[] get_poseDatas()
    {
        return Result();
    }

    public void set_id(int value)
    {
        return;
    }

    public void set_poseDatas(PoseDataOld[] value)
    {
        TailCall(Unresolved);
    }

}
