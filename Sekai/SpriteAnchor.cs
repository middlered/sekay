// Sekai.SpriteAnchor
namespace Sekai;

class SpriteAnchor
{
    public SpriteAnchor()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.CameraUtility.GetFrontCamera(/* … */);
        TailCall(Unresolved);
    }

    private void Update()
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.Camera.orthographicSize;
        _ = ClientConfig.Live.SpriteAnchorSizeOffset;
        _ = UnityEngine.Screen.safeArea;
        _ = UnityEngine.Screen.width;
        // fcmp s10, s0
        if (ArmCondition.MI) goto B3;
        _ = UnityEngine.Screen.height;
        // fcmp s11, s0
        if (ArmCondition.PL) goto B4;

    B3:

    B4:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        // cmp w9, #2
        // cmp w9, #0
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B9;
        goto B9;

    B8:

    B9:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localPosition);

    B11:
        UnresolvedCall();
    }

}
