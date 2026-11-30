// Sekai.Core.Streaming.CollaboE.Transformer
namespace Sekai.Core.Streaming.CollaboE;

class Transformer
{
    public Transformer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B15;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localScale;
        if (x19 == 0) goto B15;
        TailCall(UnityEngine.Transform.set_localScale);

    B15:
        UnresolvedCall();
    }

}
