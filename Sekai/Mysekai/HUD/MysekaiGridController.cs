// Sekai.Mysekai.HUD.MysekaiGridController
namespace Sekai.Mysekai.HUD;

class MysekaiGridController
{
    public MysekaiGridController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeLayoutType(MysekaiLayoutType layoutType)
    {
        Mysekai.HUD.MysekaiGridController.SetShowGrid(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B8;
        Mysekai.HUD.GridPoleController.SetShow(/* … */);
        return;

    B6:
        if (x0 == 0) goto B8;
        Mysekai.HUD.GridPoleController.SetHide(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public static MysekaiGridController Create(MysekaiSiteType siteType, Transform parent, GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Mysekai.HUD.GridFactory.Create<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x22 == 0) goto B9;
        Mysekai.HUD.MysekaiGridController.SetUp(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.SetParent(/* … */);

    B15:
        return Result();

    B9:
        UnresolvedCall();
    }

    private void CreateModel(GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.GridModel>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B6;
        Mysekai.HUD.FloorGridController.Dispose(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.HUD.WallGridController.Dispose);

    B8:
        return;
    }

    public void FillHidedFixtureGrid(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType)
    {
        if (x0 == 0) goto B2;
        Mysekai.HUD.GridModel.ResetFill(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.HUD.GridModel.SetFocus(/* … */);
        Mysekai.HUD.MysekaiGridController.RefreshGridView(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.HUD.GridPoleController.SetHide(/* … */);
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.RefreshGridView);

    B2:
        UnresolvedCall();
    }

    private bool GetLightPoleShow(LayoutEditEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x19 == 0) goto B7;
        // cmp w8, #0x10
        if (ArmCondition.HS) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ReAllocate(GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.GridModel>(/* … */);
        TailCall(Unresolved);
    }

    public void RefreshGridView(bool updateTile = true, bool updateLine = false, float fixtureStackHeight = 0)
    {
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Mysekai.HUD.WallGridController.RefreshTileView(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        Mysekai.HUD.FloorGridController.RefreshTileView(/* … */);
        if (w20 == 0) goto B40;
        if (x0 == 0) goto B35;
        Mysekai.HUD.FloorGridController.RefreshLineView(/* … */);
        if (x20 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 == 0) goto B40;
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B40:
        return;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;

    B32:
        if (x0 == 0) goto B35;
        Mysekai.HUD.WallLineGridController.CreateLineMesh(/* … */);
        return;

    B35:
        UnresolvedCall();
    }

    public void ResetFill()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.HUD.GridModel.ResetFill);

    B2:
        UnresolvedCall();
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, IEnumerable<GridBound> highlightBounds, MysekaiLayoutType layoutType, bool canPlaceFixture)
    {
        if (x0 == 0) goto B9;
        Mysekai.HUD.GridModel.SetFocus(/* … */);
        Mysekai.HUD.MysekaiGridController.RefreshGridView(/* … */);
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B6;
        if (x8 != 0) goto B7;
        goto B9;

    B6:
        if (x8 == 0) goto B9;

    B7:
        if (x0 == 0) goto B9;
        Mysekai.HUD.GridPoleController.Refresh(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType, bool canPlaceFixture)
    {
        if (x0 == 0) goto B5;
        Mysekai.HUD.GridModel.SetFocus(/* … */);
        Mysekai.HUD.MysekaiGridController.RefreshGridView(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetHide);

    B5:
        UnresolvedCall();
    }

    public void SetFocus(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType, bool canPlaceFixture, FixtureController editFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        Mysekai.HUD.GridModel.SetFocus(/* … */);
        if (x22 == 0) goto B24;
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (w8 == 0) goto B14;
        Mysekai.MysekaiFixtureUtility.GetUnderFixture(/* … */);
        if (x0 == 0) goto B15;

    B8:
        _ = Mysekai.FixtureController.StackHeight;
        Mysekai.HUD.MysekaiGridController.RefreshGridView(/* … */);
        if (x0 != 0) goto B16;
        goto B22;

    B24:
        Mysekai.HUD.MysekaiGridController.RefreshGridView(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetHide);

    B14:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.GetUnderFixture(/* … */);
        if (x0 != 0) goto B8;

    B15:
        Mysekai.HUD.MysekaiGridController.RefreshGridView(/* … */);
        if (x0 == 0) goto B22;

    B16:
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B19;
        if (x8 != 0) goto B20;
        goto B22;

    B19:
        if (x8 == 0) goto B22;

    B20:
        if (x0 == 0) goto B22;
        Mysekai.HUD.GridPoleController.Refresh(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public void SetHide()
    {
        if (x0 == 0) goto B6;
        Mysekai.HUD.FloorGridController.SetHide(/* … */);
        if (x0 == 0) goto B6;
        Mysekai.HUD.WallGridController.SetHide(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetHide);

    B6:
        UnresolvedCall();
    }

    public void SetShow(MysekaiLayoutType layoutType)
    {
        Mysekai.HUD.MysekaiGridController.SetShowGrid(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B8;
        Mysekai.HUD.GridPoleController.SetShow(/* … */);
        return;

    B6:
        if (x0 == 0) goto B8;
        Mysekai.HUD.GridPoleController.SetHide(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void SetShowGrid(MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B13;
        Mysekai.HUD.WallGridController.SetShow(/* … */);
        if (x0 != 0) goto B15;
        goto B13;

    B6:
        Mysekai.BitUtility.HasFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B13;
        Mysekai.HUD.FloorGridController.SetShow(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.HUD.WallGridController.SetHide(/* … */);
        return;

    B10:
        if (x0 == 0) goto B13;
        Mysekai.HUD.WallGridController.SetHide(/* … */);
        if (x0 == 0) goto B13;

    B15:
        Mysekai.HUD.FloorGridController.SetHide(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void SetShowLightPole(MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B12;
        Mysekai.HUD.GridPoleController.SetShow(/* … */);
        return;

    B16:
        if (x0 == 0) goto B12;
        Mysekai.HUD.GridPoleController.SetHide(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void SetUp(MysekaiSiteType siteType, GridBound bound)
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Mysekai.HUD.GridModel>(/* … */);
        UnresolvedCall();
        Mysekai.HUD.MysekaiGridController.SetupGridPole(/* … */);
        Mysekai.HUD.MysekaiGridController.SetupGrid(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.HUD.FloorGridController.SetHide(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.HUD.WallGridController.SetHide(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetHide);

    B10:
        UnresolvedCall();
    }

    private void SetupGrid(GridBound bound)
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.HUD.WallGridController.Setup(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.HUD.FloorGridController.Setup(/* … */);
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void SetupGridPole()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B9;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.Setup);

    B9:
        UnresolvedCall();
    }

    public void UpdateLightPole(LayoutEditEventData data)
    {
        Mysekai.HUD.MysekaiGridController.GetLightPoleShow(/* … */);
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetShow);

    B13:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.HUD.GridPoleController.SetHide);

    B9:
        UnresolvedCall();
    }

    public float get_FixtureStackHeight()
    {
        return Result();
    }

    private void set_FixtureStackHeight(float value)
    {
        return;
    }

}
