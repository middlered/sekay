// Sekai.UIBackgroundImageAdjustor
namespace Sekai;

class UIBackgroundImageAdjustor
{
    public UIBackgroundImageAdjustor()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B3:
        if (x0 == 0) goto B32;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B31;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        goto B30;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B34:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B31;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;

    B30:
        TailCall(UnityEngine.Transform.set_localScale);

    B31:
        return;

    B32:
        UnresolvedCall();
    }

}
