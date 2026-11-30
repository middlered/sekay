// Sekai.StreamingLive.OperationNoticePayload
namespace Sekai.StreamingLive;

class OperationNoticePayload
{
    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

}
