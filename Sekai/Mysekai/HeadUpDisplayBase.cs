// Sekai.Mysekai.HeadUpDisplayBase
namespace Sekai.Mysekai;

class HeadUpDisplayBase
{
    public HeadUpDisplayBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Clear()
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public virtual void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    protected bool IsBehindCamera(Vector3 followTargetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.forward;
        // fcmp s0, #0.0
        return Result();

    B8:
        UnresolvedCall();
    }

    protected void Setup(Camera camera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.FieldCameraManager.View;

    B8:
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetUICamera(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public virtual void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public virtual void UpdatePosition(Vector3 followTargetPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B14;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (w8 == 0) goto B17;
        if (x20 != 0) goto B10;
        goto B18;

    B17:
        UnresolvedCall();
        if (x20 == 0) goto B18;

    B10:
        // cmp x8, x1
        if (ArmCondition.NE) goto B15;

    B18:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.Transform.set_localPosition(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public MysekaiUniqueID get_UId()
    {
        return Result();
    }

    protected void set_UId(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
