// Sekai.Mysekai.HUD.WallTileGridController
namespace Sekai.Mysekai.HUD;

class WallTileGridController
{
    public WallTileGridController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.HUD.Grid2DFaceUber.Dispose);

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

    private void RebuildMesh(Grid2DModel model, TileGridViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B17;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x23 == 0) goto B11;
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        Mysekai.HUD.Grid2DFaceUber.SetupRenderer(/* … */);

    B17:
        TailCall(Sekai.Mysekai.HUD.WallTileGridController.RefreshFloatingGrid);

    B11:
        UnresolvedCall();
    }

    public void Refresh(Grid2DModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (x1 == 0) goto B5;
        if (x2 == 0) goto B17;
        TailCall(Sekai.Mysekai.HUD.WallTileGridController.RebuildMesh);

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    private void RefreshFloatingGrid(Grid2DModel model, TileGridViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B53:
        if (x27 == 0) goto B32;
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if ((w20 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x9 == 0) goto B24;

    B42:
        // cmp w20, #1
        if (ArmCondition.LT) goto B25;

    B55:
        if (x0 == 0) goto B32;
        // cmp x23, x8
        if (ArmCondition.LT) goto B58;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();

    B57:
        Mysekai.HUD.GridFactory.Create<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B58:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        // cmp x23, x9
        if (ArmCondition.HS) goto B39;
        if (x21 == 0) goto B32;
        if (x0 == 0) goto B32;
        Mysekai.HUD.FloatingGridFace.Refresh(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x25, x23
        if (ArmCondition.NE) goto B55;
        goto B25;

    B21:
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x9 != 0) goto B42;

    B24:

    B25:
        if (x0 == 0) goto B32;
        // cmp w8, w20
        if (ArmCondition.LE) goto B33;

    B52:
        // cmp w20, w8
        if (ArmCondition.GE) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B52;

    B32:
        UnresolvedCall();

    B33:
        return;

    B39:
        UnresolvedCall();
    }

    public void SetHide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetShow()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(GridBound bound, Grid2DModel model, GridType gridType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x24 == 0) goto B33;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B13;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B2;

    B33:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        Mysekai.HUD.GridFactory.Create<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x0 == 0) goto B31;
        UnityEngine.Transform.set_localPosition(/* … */);

    B13:
        _ = UnityEngine.Object.name;
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Object.set_name(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B17;
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.Data.MysekaiGraphicsConfig.GetMaterialRenderingSettings(/* … */);
        UnresolvedCall();

    B17:
        Mysekai.HUD.WallTileGridController.RebuildMesh(/* … */);
        goto B37;

    B18:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B20:
        if (w8 == 0) goto B29;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);

    B37:
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B31:
        UnresolvedCall();
    }

    public GridType get_GridType()
    {
        return Result();
    }

    private MaterialLibrary get_MaterialLibrary()
    {
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Grid2DModel get_Model()
    {
        return Result();
    }

    private MysekaiGridSettings get_Settings()
    {
        TailCall(Sekai.Mysekai.HUD.MysekaiGridManager.get_Settings);
    }

}
