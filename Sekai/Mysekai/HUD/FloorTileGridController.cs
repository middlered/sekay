// Sekai.Mysekai.HUD.FloorTileGridController
namespace Sekai.Mysekai.HUD;

class FloorTileGridController
{
    public FloorTileGridController()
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B20;
        Mysekai.HUD.Grid2DFaceUber.Dispose(/* … */);

    B8:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        Mysekai.HUD.FloatingGridFace.Dispose(/* … */);
        goto B10;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RebuildMesh(Grid2DModel model, TileGridViewModel viewModel)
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
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x23 == 0) goto B11;
        Mysekai.HUD.Grid2DFaceUber.Setup(/* … */);

    B10:
        TailCall(Sekai.Mysekai.HUD.FloorTileGridController.RefreshFloatingGrid);

    B11:
        UnresolvedCall();
    }

    private void RefreshFloatingGrid(Grid2DModel model, TileGridViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B32;
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if ((w22 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x9 == 0) goto B24;

    B7:
        // cmp w22, #1
        if (ArmCondition.LT) goto B25;
        if (x21 == 0) goto B42;

    B49:
        if (x0 == 0) goto B32;
        // cmp x23, x8
        if (ArmCondition.LT) goto B51;
        _ = UnityEngine.Component.transform;
        Mysekai.HUD.GridFactory.CreateFloatingGridFace(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B51:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        // cmp x23, x9
        if (ArmCondition.HS) goto B47;
        if (x0 == 0) goto B32;
        Mysekai.HUD.FloatingGridFace.Refresh(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x26, x23
        if (ArmCondition.NE) goto B49;
        goto B25;

    B21:
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x9 != 0) goto B7;

    B24:

    B25:
        if (x0 == 0) goto B32;
        // cmp w8, w22
        if (ArmCondition.LE) goto B54;

    B28:
        // cmp w22, w8
        if (ArmCondition.GE) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B28;

    B32:
        UnresolvedCall();

    B54:
        if (w9 == 0) goto B56;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;
        goto B41;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B37:
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x21 == 0) goto B32;
        Mysekai.HUD.Grid2DFaceUber.Setup(/* … */);

    B41:
        return;

    B42:
        if (x21 == 0) goto B32;
        // cmp w8, #0
        if (ArmCondition.GT) goto B45;
        _ = UnityEngine.Component.transform;
        Mysekai.HUD.GridFactory.CreateFloatingGridFace(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B32;

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B32;

    B47:
        UnresolvedCall();
    }

    public void RefreshView(Grid2DModel model)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.HUD.FloorTileGridController.RefreshView);

    B5:
        UnresolvedCall();
    }

    public void RefreshView(Grid2DModel model, float fixtureStackHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B17;
        Mysekai.HUD.TileGridViewModel.RefreshViewModel(/* … */);
        TailCall(Sekai.Mysekai.HUD.FloorTileGridController.RebuildMesh);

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

    public void Setup(Grid2DModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B4;
        _ = UnityEngine.Component.transform;
        Mysekai.HUD.GridFactory.CreateGrid2DFaceUber(/* … */);
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.TileGridViewModel>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B8;
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        if (x0 == 0) goto B21;
        Mysekai.Data.MysekaiGraphicsConfig.GetMaterialRenderingSettings(/* … */);
        UnresolvedCall();

    B8:
        TailCall(Sekai.Mysekai.HUD.FloorTileGridController.RebuildMesh);

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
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
