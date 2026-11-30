// Sekai.Mysekai.HUD.WallLineGridController
namespace Sekai.Mysekai.HUD;

class WallLineGridController
{
    static WallLineGridController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public WallLineGridController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateLineMesh(GridBound bound)
    {
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B50:
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B47;
        if (w8 == 0) goto B5;
        goto B6;

    B5:
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B40;

    B51:
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B47;
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x9 == 0) goto B47;
        if (w10 == 0) goto B48;
        if (x0 == 0) goto B47;
        Mysekai.HUD.GridLine.CreateMesh(/* … */);
        if (x8 == 0) goto B47;
        if (w9 == 0) goto B48;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.Object.set_name(/* … */);
        if (x8 == 0) goto B47;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        if (x0 == 0) goto B47;
        Mysekai.HUD.GridLine.CreateMesh(/* … */);
        if (x8 == 0) goto B47;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.Object.set_name(/* … */);
        if (x8 == 0) goto B47;
        // cmp w9, #2
        if (ArmCondition.LS) goto B48;
        if (x0 == 0) goto B47;
        Mysekai.HUD.GridLine.CreateMesh(/* … */);
        if (x8 == 0) goto B47;
        // cmp w9, #2
        if (ArmCondition.LS) goto B48;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.Object.set_name(/* … */);
        if (x8 == 0) goto B47;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        if (x0 == 0) goto B47;
        Mysekai.HUD.GridLine.CreateMesh(/* … */);
        if (x8 == 0) goto B47;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.Object.set_name(/* … */);
        return;

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B47;

    B42:
        // cmp x27, x8
        if (ArmCondition.GE) goto B51;
        _ = UnityEngine.Component.transform;
        Mysekai.HUD.GridFactory.CreateGridLine(/* … */);
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B45:
        // cmp x27, x8
        if (ArmCondition.HS) goto B48;
        UnresolvedCall();
        if (x24 != 0) goto B42;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B4;

    B3:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B6;

    B4:
        if (x0 == 0) goto B3;
        Mysekai.HUD.GridLine.Dispose(/* … */);
        goto B3;

    B6:
        return;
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
