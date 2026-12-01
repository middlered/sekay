// Sekai.PanoramaAreaMultiScroller
namespace Sekai;

class PanoramaAreaMultiScroller
{
    public PanoramaAreaMultiScroller()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void LateUpdate()
    {
        TailCall(Sekai.PanoramaAreaMultiScroller.UpdatePosition);
    }

    public void Setup(ScrollCameraBase camera)
    {
        UnresolvedCall();
        TailCall(Sekai.PanoramaAreaMultiScroller.UpdatePosition);
    }

    private void UpdatePosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localPosition);

    B9:
        UnresolvedCall();
    }

}
