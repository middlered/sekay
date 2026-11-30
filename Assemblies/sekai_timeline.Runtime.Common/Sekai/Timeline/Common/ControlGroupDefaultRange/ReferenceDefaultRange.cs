// Sekai.Timeline.Common.ControlGroupDefaultRange.ReferenceDefaultRange
namespace Sekai.Timeline.Common.ControlGroupDefaultRange;

class ReferenceDefaultRange
{
    public ReferenceDefaultRange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

}
