// Sekai.Mysekai.HUD.FloorLineGridController
namespace Sekai.Mysekai.HUD;

class FloorLineGridController
{
    public FloorLineGridController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.HUD.GridLine.Dispose);

    B2:
        return;
    }

    public void RefreshView(GridBound bound)
    {
        if (x8 != 0) goto B11;
        _ = UnityEngine.Component.transform;
        Mysekai.HUD.GridFactory.CreateGridLine(/* … */);
        UnresolvedCall();

    B11:
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        if (x21 == 0) goto B9;
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        Mysekai.HUD.GridLine.CreateMesh(/* … */);
        return;

    B9:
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

    private MaterialLibrary get_MaterialLibrary()
    {
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
