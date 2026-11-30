// Sekai.ScreenManager.BlurLayerTarget
namespace Sekai;

class ScreenManager.BlurLayerTarget
{
    public BlurLayerTarget(IBlurTarget target, GameObject targetObject, DisplayLayerType layerType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.LayerMask.NameToLayer(/* … */);
        TailCall(Sekai.Extensions.GameObjectExtensions.SetLayer);
    }

    public void AddCanvasCopyFrom(Canvas baseCanvas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.ComponentUtility.GetOrAddComponentCopyFrom<object>(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Canvas.sortingOrder;
        UnityEngine.Canvas.set_sortingOrder(/* … */);
        if (x20 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Utility.ComponentUtility.GetOrAddComponentCopyFrom<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public bool Equals(ScreenManager.BlurLayerTarget other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B5;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        return Result();
    }

    public void RemoveCanvasIfExists()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        TailCall(Sekai.Extensions.GameObjectExtensions.RemoveComponentIfExists<object>);
    }

    private void SetLayer(string layerName)
    {
        UnityEngine.LayerMask.NameToLayer(/* … */);
        TailCall(Sekai.Extensions.GameObjectExtensions.SetLayer);
    }

    public bool get_EnableBlur()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public bool get_ExistsTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Object.op_Inequality);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public DisplayLayerType get_LayerType()
    {
        return Result();
    }

    private IBlurTarget get_Target()
    {
        return Result();
    }

    public Canvas get_TargetCanvas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public GameObject get_TargetObject()
    {
        return Result();
    }

}
