// Sekai.AreaIconBase
namespace Sekai;

class AreaIconBase
{
    public AreaIconBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Active()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void AddTapEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        AreaIconBase.AttachCollider2D(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void AddTapEvent(Vector2 size, Vector2 offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        AreaIconBase.AttachCollider2D(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected void AttachCollider2D()
    {
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.AreaIconBase.AttachCollider2D);
    }

    protected void AttachCollider2D(Vector2 size, Vector2 offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B14;
        UnityEngine.Collider2D.set_isTrigger(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Collider2D.set_offset(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.BoxCollider2D.set_size(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public virtual void Deactive()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public virtual void FadeIn(float duration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B11;
        TailCall(Sekai.ColorFader.Play);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public virtual void FadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B11;
        TailCall(Sekai.ColorFader.Play);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    protected virtual GameObject InstantiateIconResource(string prefabPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load(/* … */);
        if (x0 == 0) goto B4;
        // cmp x8, x1
        if (ArmCondition.NE) goto B41;

    B4:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B43;

    B6:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B8:
        if (w8 == 0) goto B29;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B43:
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B40;
        _ = UnityEngine.Object.name;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B32;

    B19:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B21:
        if (w8 == 0) goto B38;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        goto B35;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B32:
        if (x8 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B35:
        return Result();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    protected virtual void OnClickAnimation()
    {
        TailCall(Sekai.AreaIconBase.TouchAnimation);
    }

    protected virtual void OnClickObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void SetTapEvent(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected void TouchAnimation(float scaleSize)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        goto B7;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        _ = UnityEngine.Component.gameObject;

    B7:
        if (x19 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        TailCall(DG.Tweening.ShortcutExtensions.DOScale);

    B10:
        UnresolvedCall();
    }

    public ColorFader get_ColorFader()
    {
        return Result();
    }

    public EventSystemGestureHandler get_EventGestureHandler()
    {
        return Result();
    }

    public virtual Action<IAreaObject> get_OnClick()
    {
        return Result();
    }

    public virtual AreaObjectRoleType get_RoleType()
    {
        return Result();
    }

    public virtual Vector2 get_Size()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public virtual void set_OnClick(Action<IAreaObject> value)
    {
        TailCall(Unresolved);
    }

}
