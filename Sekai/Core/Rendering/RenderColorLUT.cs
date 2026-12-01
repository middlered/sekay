// Sekai.Core.Rendering.RenderColorLUT
namespace Sekai.Core.Rendering;

class RenderColorLUT
{
    public RenderColorLUT()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Reset()
    {
        UnresolvedCall();
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B18;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x20 != 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x20 == 0) goto B5;

    B10:
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

}
