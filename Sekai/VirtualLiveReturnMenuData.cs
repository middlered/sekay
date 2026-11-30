// Sekai.VirtualLiveReturnMenuData
namespace Sekai;

class VirtualLiveReturnMenuData
{
    public VirtualLiveReturnMenuData()
    {
        TailCall(System.Object..ctor);
    }

    public int get_EventId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp x8, x9
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

}
