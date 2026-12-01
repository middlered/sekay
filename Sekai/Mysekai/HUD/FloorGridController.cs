// Sekai.Mysekai.HUD.FloorGridController
namespace Sekai.Mysekai.HUD;

class FloorGridController
{
    public FloorGridController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        Mysekai.HUD.FloorTileGridController.Dispose(/* … */);

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HUD.GridLine.Dispose);

    B5:
        return;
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
        Mysekai.HUD.FloorLineGridController.RefreshView(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void RefreshTileView(Grid2DModel gridModel, float fixtureStackHeight = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.HUD.FloorTileGridController.RefreshView);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetHide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B5:
        if (w8 == 0) goto B14;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B7:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void SetShow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B5:
        if (w8 == 0) goto B14;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B7:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(GridBound bound, Grid2DModel gridModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B6:
        if (w8 == 0) goto B14;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B9:
        _ = UnityEngine.Component.transform;
        Mysekai.HUD.GridFactory.CreateFloorLineGridController(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B10:
        _ = UnityEngine.Component.transform;
        Mysekai.HUD.GridFactory.CreateFloorTileGridController(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B12:
        if (x0 == 0) goto B32;
        Mysekai.HUD.FloorLineGridController.RefreshView(/* … */);
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x0 == 0) goto B32;
        Mysekai.HUD.FloorTileGridController.Setup(/* … */);

    B17:
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B33:
        if (w9 == 0) goto B36;

    B34:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B21:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        TailCall(UnityEngine.Transform.set_localPosition);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B26:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w9 != 0) goto B34;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B31:
        return;

    B32:
        UnresolvedCall();
    }

}
