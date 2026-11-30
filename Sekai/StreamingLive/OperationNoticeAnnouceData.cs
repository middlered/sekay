// Sekai.StreamingLive.OperationNoticeAnnouceData
namespace Sekai.StreamingLive;

class OperationNoticeAnnouceData
{
    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public bool Equals(OperationNoticeAnnouceData src)
    {
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B3;
        // cmp w8, w9
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        return Result();
    }

}
