// Sekai.Streaming.DistributeSettings
namespace Sekai.Streaming;

class DistributeSettings
{
    public DistributeSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public int get_ArchiveFileSizeMax()
    {
        return Result();
    }

    public string get_AuthorizationToken()
    {
        return Result();
    }

    public float get_DelayTime()
    {
        return Result();
    }

    public bool get_EnableSocketAutoReconnect()
    {
        return Result();
    }

    public int get_PacketSizeMax()
    {
        return Result();
    }

}
