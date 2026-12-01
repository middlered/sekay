// Sekai.Timeline.Common.TransformBehaviour.Data
namespace Sekai.Timeline.Common;

class TransformBehaviour.Data
{
    public Data()
    {
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Object..ctor);
    }

}
