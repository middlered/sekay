// Sekai.AreaObjectStatic
namespace Sekai;

class AreaObjectStatic
{
    public AreaObjectStatic()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.AreaObjectBase..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.AreaObjectBase..ctor);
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
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B54;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B10:
        if (x21 == 0) goto B55;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B54;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B15:
        AreaObjectBase.set_GridData(/* … */);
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
        if (w8 != 0) goto B51;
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
        if (w9 != 0) goto B63;
        goto B63;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B51;
        AreaObjectBase.ViewToCalcPosition(/* … */);
        AreaObjectBase.UpdateCellPosition(/* … */);
        AreaObjectBase.UpdateViewPosition(/* … */);
        goto B40;

    B36:
        if (x8 == 0) goto B55;

    B63:
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        AreaObjectBase.UpdateCellPosition(/* … */);
        AreaObjectBase.UpdateViewPosition(/* … */);
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B51;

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

    B51:
        if (x8 == 0) goto B55;
        AreaObjectBase.GetDrawOrder(/* … */);
        if (x0 == 0) goto B55;
        AreaObjectStaticView.SetDrawOrder(/* … */);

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
        if (x8 == 0) goto B4;
        AreaObjectBase.GetDrawOrder(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.AreaObjectStaticView.SetDrawOrder);

    B4:
        UnresolvedCall();
    }

    protected override void Start()
    {
        TailCall(Sekai.AreaObjectBase.Start);
    }

    private void Update()
    {
        return;
    }

    private void UpdateDrawOrder()
    {
        if (x8 == 0) goto B3;
        AreaObjectBase.GetDrawOrder(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.AreaObjectStaticView.SetDrawOrder);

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
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B11:
        AreaObjectBase.set_GridData(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B17;
        AreaObjectBase.GetDrawOrder(/* … */);
        if (x0 == 0) goto B17;
        AreaObjectStaticView.SetDrawOrder(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public override AreaObjectRoleType get_RoleType()
    {
        return Result();
    }

}
