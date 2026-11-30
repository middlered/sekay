// Sekai.Mysekai.HideGridEventData
namespace Sekai.Mysekai;

class HideGridEventData
{
    static HideGridEventData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public HideGridEventData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

}
