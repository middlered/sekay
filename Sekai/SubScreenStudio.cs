// Sekai.SubScreenStudio
namespace Sekai;

class SubScreenStudio
{
    public SubScreenStudio()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void AttachObject(GameObject attachObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_parent(/* … */);
        if (w21 == 0) goto B13;
        if (x19 == 0) goto B14;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        Extensions.GameObjectExtensions.SetLayer(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B11;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.UI.CanvasScaler.set_referenceResolution(/* … */);
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private IScreenInOutAnim CreateAlphaAnimation(float start, float target, bool includeChild)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B11:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        ScreenAlphaInOut.set_IncludeChild(/* … */);
        CallIndirect(x9);
        return Result();

    B14:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void Disable()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Enable()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void FadeIn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SubScreenStudio.CreateAlphaAnimation(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B8:
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    public void FadeOut()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SubScreenStudio.CreateAlphaAnimation(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B8:
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        return;
    }

}
