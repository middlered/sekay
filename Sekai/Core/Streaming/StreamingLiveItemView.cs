// Sekai.Core.Streaming.StreamingLiveItemView
namespace Sekai.Core.Streaming;

class StreamingLiveItemView
{
    public StreamingLiveItemView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.Core.Streaming.StreamingLiveItemView.LookAtPlayer);
    }

    private void LookAtPlayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B40;

    B39:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B22;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B12:
        if (w8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B14:
        if (w8 == 0) goto B19;

    B15:
        if (x8 != 0) goto B20;
        goto B38;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B20:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B22:
        return;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B24:
        if (w8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B26:
        if (w8 == 0) goto B31;

    B27:
        if (x8 != 0) goto B32;
        goto B38;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B31:
        UnresolvedCall();
        if (x8 == 0) goto B38;

    B32:
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B38;
        TailCall(UnityEngine.Transform.set_forward);

    B38:
        UnresolvedCall();
    }

    private void Update()
    {
        TailCall(Sekai.Core.Streaming.StreamingLiveItemView.LookAtPlayer);
    }

}
