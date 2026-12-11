// Sekai.AreaObjectStatic
namespace Sekai;

class AreaObjectStatic
{
    public AreaObjectStatic()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B10;

    B9:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AdjustPosition(bool isViewToCell = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B54;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B6:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B81;
        goto B54;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B81:
        if (x22 == 0) goto B55;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        goto B54;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B82:
        UnresolvedCall();
        if (x23 == 0) goto B55;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        goto B54;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B19:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B60;
        if (w8 != 0) goto B87;
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;
        if (w20 == 0) goto B36;
        AreaObjectBase.ViewToCalcPosition(/* … */);
        AreaObjectBase.ConvertCalcToCellPosition(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x8 == 0) goto B55;
        // fcmp s1, s3
        // fcmp s2, s3
        if (w10 != 0) goto B30;

    B30:
        // fcmp s0, s2
        // fcmp s1, s2
        if (w9 != 0) goto B86;
        goto B86;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B87;
        AreaObjectBase.ViewToCalcPosition(/* … */);
        AreaObjectBase.UpdateCellPosition(/* … */);
        AreaObjectBase.UpdateViewPosition(/* … */);
        goto B40;

    B36:
        if (x8 == 0) goto B55;

    B86:
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        AreaObjectBase.UpdateCellPosition(/* … */);
        AreaObjectBase.UpdateViewPosition(/* … */);
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B87;

    B40:
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B55;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B55;
        UnityEngine.Transform.set_localPosition(/* … */);

    B87:
        AreaObjectStatic.UpdateDrawOrder(/* … */);

    B54:
        return;

    B55:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        return;
    }

    private void AwakeProcess()
    {
        AreaObjectBase.Awake(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        AreaObjectStaticView.AddViewContainer(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localPosition);

    B11:
        UnresolvedCall();
    }

    public void Setup(AreaDataController dataController)
    {
        AreaObjectStatic.AwakeProcess(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        AreaObjectBase.ViewToCalcPosition(/* … */);
        TailCall(Sekai.AreaObjectStatic.UpdateDrawOrder);

    B4:
        UnresolvedCall();
    }

    protected override void Start()
    {
        return;
    }

    private void Update()
    {
        return;
    }

    private void UpdateDrawOrder()
    {
        if (x9 == 0) goto B3;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B20;
        if (w10 != 0) goto B22;
        // fcmp s0, s1
        if (x0 != 0) goto B21;
        goto B3;

    B20:
        // fcmp s1, s0
        if (x0 == 0) goto B3;

    B21:
        TailCall(Sekai.AreaObjectStaticView.SetDrawOrder);

    B22:
        if (x0 != 0) goto B21;

    B3:
        UnresolvedCall();
    }

    private void UpdateDrawOrderForEditor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B25;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B25:
        UnresolvedCall();
        if (x21 == 0) goto B17;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        AreaObjectStatic.UpdateDrawOrder(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public override AreaObjectRoleType get_RoleType()
    {
        return Result();
    }

}
