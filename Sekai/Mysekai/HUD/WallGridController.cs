// Sekai.Mysekai.HUD.WallGridController
namespace Sekai.Mysekai.HUD;

class WallGridController
{
    static WallGridController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public WallGridController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B5;

    B4:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B7;

    B5:
        if (x0 == 0) goto B4;
        Mysekai.HUD.GridLine.Dispose(/* … */);
        goto B4;

    B7:
        if (x21 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B11;

    B10:
        // cmp x22, x8
        if (ArmCondition.GE) goto B20;

    B11:
        if (x26 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        goto B18;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B18:
        if (x0 == 0) goto B21;
        Mysekai.HUD.Grid2DFaceUber.Dispose(/* … */);
        goto B10;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void RefreshLineView(GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x0 == 0) goto B9;
        Mysekai.HUD.WallLineGridController.CreateLineMesh(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void RefreshTileView(WallGridModel wallModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x21 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        if (x19 == 0) goto B28;
        goto B9;

    B25:
        // cmp x23, x8
        if (ArmCondition.GE) goto B20;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B26;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B26:
        if (x20 == 0) goto B29;
        Mysekai.HUD.WallGridModel.GetModel(/* … */);
        Mysekai.HUD.WallTileGridController.Refresh(/* … */);
        goto B25;

    B28:

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        // cmp x20, x8
        if (ArmCondition.LT) goto B16;

    B20:
        return;

    B29:
        UnresolvedCall();
    }

    public void SetHide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B5:
        if (x20 != 0) goto B11;
        goto B22;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B8:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B22;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B15;

    B13:
        UnityEngine.GameObject.SetActive(/* … */);

    B14:
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B19:
        if (x19 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B13;

    B21:
        UnresolvedCall();

    B22:
        return;
    }

    public void SetShow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B5:
        if (x20 != 0) goto B11;
        goto B22;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B8:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B22;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B15;

    B13:
        UnityEngine.GameObject.SetActive(/* … */);

    B14:
        // cmp x22, x8
        if (ArmCondition.GE) goto B22;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B19:
        if (x19 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B13;

    B21:
        UnresolvedCall();

    B22:
        return;
    }

    public void Setup(GridBound bound, WallGridModel gridModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B45;
        if (w8 == 0) goto B8;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B5:
        if (x8 != 0) goto B48;
        goto B17;

    B45:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();

    B47:
        Mysekai.HUD.GridFactory.Create<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B9:
        if (x0 == 0) goto B40;
        Mysekai.HUD.WallLineGridController.CreateLineMesh(/* … */);
        if (x8 == 0) goto B17;

    B48:
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (w8 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B13:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B40;
        if (x0 == 0) goto B40;
        TailCall(UnityEngine.Transform.set_localPosition);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        goto B23;

    B49:
        Mysekai.HUD.WallGridModel.GetModel(/* … */);
        Mysekai.HUD.WallTileGridController.Setup(/* … */);

    B22:

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B40;
        // cmp x19, x9
        if (ArmCondition.GE) goto B48;
        if (w9 != 0) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B40;

    B29:
        // cmp x19, x9
        if (ArmCondition.HS) goto B43;
        if (x22 == 0) goto B40;
        // cmp x19, x9
        if (ArmCondition.HS) goto B43;
        if (x8 != 0) goto B37;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();

    B52:
        Mysekai.HUD.GridFactory.Create<object>(/* … */);
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B35:
        // cmp x19, x8
        if (ArmCondition.HS) goto B43;
        UnresolvedCall();
        if (x22 == 0) goto B40;

    B37:
        // cmp x19, x8
        if (ArmCondition.HS) goto B43;
        if (x27 == 0) goto B22;
        if (x20 != 0) goto B49;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B42:
        return;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

}
