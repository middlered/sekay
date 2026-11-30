// Sekai.Live.CameraNode
namespace Sekai.Live;

class CameraNode
{
    public CameraNode()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        TailCall(NodeBase..ctor);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;
    }

    public override void OnReset()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Graphics.PostEffectV2.Reset);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        TailCall(Sekai.Live.CameraNodeBase.OnUpdate);
    }

}
