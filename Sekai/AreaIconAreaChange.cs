// Sekai.AreaIconAreaChange
namespace Sekai;

class AreaIconAreaChange
{
    public AreaIconAreaChange()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Active()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        return;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.AreaChangeIconHUD.FadeIn);

    B15:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        return;
    }

    protected void AwakeProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public override void Deactive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        return;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.AreaChangeIconHUD.FadeOut);

    B15:
        UnresolvedCall();
    }

    public override void FadeIn(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        AreaIconBase.FadeIn(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        return;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.AreaChangeIconHUD.FadeIn);

    B15:
        UnresolvedCall();
    }

    public override void FadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        AreaIconBase.FadeOut(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        return;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.AreaChangeIconHUD.FadeOut);

    B15:
        UnresolvedCall();
    }

    private string GetPrefabPath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        System.String.Format(/* … */);
        return Result();
    }

    private void OnClickHUD()
    {
        TailJumpIndirect(x2);
    }

    protected override void OnClickObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(AreaCamera areaCamera, Camera uiCamera, Transform uiTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        System.Enum.ToString(/* … */);
        System.String.Format(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        AreaIconBase.AddTapEvent(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B13;
        // cmp w12, w10
        if (ArmCondition.HS) goto B14;
        // cmp w12, w10
        if (ArmCondition.LO) goto B15;

    B12:
        // cmp x10, x9
        goto B23;

    B13:
        goto B23;

    B14:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B12;

    B15:

    B23:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B19;
        AreaIconResourceAreaChangeCircle.Setup(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public bool get_Enabled()
    {
        return Result();
    }

    public Vector3 get_NextAreaCameraPosition()
    {
        return Result();
    }

    public int get_NextAreaId()
    {
        return Result();
    }

    public override AreaObjectRoleType get_RoleType()
    {
        return Result();
    }

    public override Vector2 get_Size()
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

    public Vector3 get_WorldPosition()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public void set_Enabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B10;
        AreaIconResourceAreaChangeCircle.set_Enabled(/* … */);

    B8:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

}
