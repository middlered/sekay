// Sekai.Mysekai.HUD.FloorGridLightPole
namespace Sekai.Mysekai.HUD;

class FloorGridLightPole
{
    public FloorGridLightPole()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetMaterial(Material bodyMaterial, Material lineMaterial)
    {
        if (x0 == 0) goto B7;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x20 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetPosition(GridBound fixtureBound, GridBound roomBound)
    {
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        Mysekai.ValueObjectConvertExtensions.GetLocation(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

}
