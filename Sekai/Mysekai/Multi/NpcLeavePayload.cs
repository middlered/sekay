// Sekai.Mysekai.Multi.NpcLeavePayload
namespace Sekai.Mysekai.Multi;

class NpcLeavePayload
{
    public NpcLeavePayload(NpcLeavePayload.Type type)
    {
        return Result();
    }

    public NpcLeavePayload.Type get_LeaveType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B7;
        System.Enum.IsDefined(/* … */);
        if (w0 != 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        System.Enum.IsDefined(/* … */);
        if (w0 == 0) goto B6;

    B8:
        return Result();
    }

}
