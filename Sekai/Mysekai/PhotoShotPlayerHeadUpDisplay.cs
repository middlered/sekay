// Sekai.Mysekai.PhotoShotPlayerHeadUpDisplay
namespace Sekai.Mysekai;

class PhotoShotPlayerHeadUpDisplay
{
    public PhotoShotPlayerHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup()
    {
        TailCall(Sekai.Mysekai.HeadUpDisplayBase.Setup);
    }

    public override void UpdatePosition(Vector3 followTargetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.root;
        if (x0 == 0) goto B7;
        // cmp x9, x8
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:
        return;

    B7:
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x0 == 0) goto B25;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        // fcmp s2, #0.0
        if (ArmCondition.PL) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        // fcmp s0, s2
        // fcmp s1, s0

    B14:
        if (x20 == 0) goto B25;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B25;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        // fcmp s0, s1
        // fcmp s1, #0.0
        if (ArmCondition.MI) goto B20;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B20;
        if (x0 == 0) goto B25;
        goto B24;

    B20:
        if (x20 == 0) goto B25;
        UnresolvedCall();
        UnityEngine.Transform.set_eulerAngles(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B25;

    B24:
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B25:
        UnresolvedCall();
    }

}
