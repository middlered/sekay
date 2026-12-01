// Sekai.StreamingLive.OperationNoticePayload
namespace Sekai.StreamingLive;

class OperationNoticePayload
{
    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Unresolved);
    }

}
