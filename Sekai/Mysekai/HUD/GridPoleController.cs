// Sekai.Mysekai.HUD.GridPoleController
namespace Sekai.Mysekai.HUD;

class GridPoleController
{
    public GridPoleController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(Grid2DModel model, GridBound fixtureBound, GridBound roomBound)
    {
        if (x0 == 0) goto B10;
        Mysekai.HUD.FloorGridLightPole.SetPosition(/* … */);
        _ = Mysekai.HUD.MysekaiGridManager.Settings;
        if (x0 == 0) goto B10;
        if (x20 == 0) goto B10;
        if (w8 == 0) goto B7;
        if (x9 == 0) goto B10;
        if (x20 != 0) goto B15;
        goto B10;

    B7:
        if (x9 == 0) goto B10;
        if (x20 == 0) goto B10;

    B15:
        if (x0 == 0) goto B10;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B19:
        if (x0 == 0) goto B10;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B19;

    B21:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetHide()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetShow()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(Transform root)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

}
