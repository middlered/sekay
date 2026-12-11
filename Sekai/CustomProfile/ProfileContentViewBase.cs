// Sekai.CustomProfile.ProfileContentViewBase
namespace Sekai.CustomProfile;

class ProfileContentViewBase
{
    protected ProfileContentViewBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual UniTask PlayAnimation(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    private Vector2 Sekai.CustomProfile.IContentAccesable.get_CachedLocalPosition()
    {
        return Result();
    }

    private Vector3 Sekai.CustomProfile.IContentAccesable.get_CachedLocalScale()
    {
        return Result();
    }

    private Quaternion Sekai.CustomProfile.IContentAccesable.get_CachedRotation()
    {
        return Result();
    }

    private void Sekai.CustomProfile.IContentAccesable.set_CachedLocalPosition(Vector2 value)
    {
        return;
    }

    private void Sekai.CustomProfile.IContentAccesable.set_CachedLocalScale(Vector3 value)
    {
        return;
    }

    private void Sekai.CustomProfile.IContentAccesable.set_CachedRotation(Quaternion value)
    {
        return;
    }

    public virtual UniTask StopAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public virtual bool get_Duplicatable()
    {
        return Result();
    }

    public Vector3 get_IgnoreInverseScale()
    {
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, #0.0
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsInversed()
    {
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, #0.0
        return Result();

    B2:
        UnresolvedCall();
    }

    public virtual bool get_IsLoadResource()
    {
        return Result();
    }

    public bool get_IsSelectable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.CustomProfile.ProfileContentViewBase.get_IsValid);
    }

    public bool get_IsValid()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B13;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B12:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B11;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_Layer()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.GetSiblingIndex);

    B2:
        UnresolvedCall();
    }

    public bool get_Lock()
    {
        return Result();
    }

    public virtual bool get_LongPressableOnViewer()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        // cmp x9, x8
        goto B9;

    B8:

    B9:
        UnresolvedCall();
        return Result();
    }

    public virtual bool get_Rotatable()
    {
        return Result();
    }

    public virtual bool get_Scalable()
    {
        return Result();
    }

    public bool get_Visible()
    {
        CallIndirect(x9);
        // fcmp s0, s1
        return Result();
    }

    public void set_Layer(int value)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B2:
        UnresolvedCall();
    }

    public void set_Lock(bool value)
    {
        return;
    }

    public virtual void set_LongPressableOnViewer(bool value)
    {
        return;
    }

    public void set_Visible(bool value)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

}
