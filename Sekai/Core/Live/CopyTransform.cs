// Sekai.Core.Live.CopyTransform
namespace Sekai.Core.Live;

class CopyTransform
{
    public CopyTransform()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B13;
        goto B7;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B7;

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.Transform.SetPositionAndRotation);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnityEngine.GameObject.Find(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x21 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.Core.Live.CopyTransform.Setup);
    }

}
