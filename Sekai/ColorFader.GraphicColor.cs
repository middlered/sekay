// Sekai.ColorFader.GraphicColor
namespace Sekai;

class ColorFader.GraphicColor
{
    public GraphicColor()
    {
        TailCall(System.Object..ctor);
    }

    private void CollectTargets(Transform targetTrans)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B18;

    B6:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B18:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        goto B16;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if (x0 == 0) goto B17;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B13:
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B16;

    B15:
        UnityEngine.Transform.GetChild(/* … */);
        ColorFader.GraphicColor.CollectTargets(/* … */);
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.LT) goto B15;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void Init(GameObject targetObj, bool containChildren)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B4;
        _ = UnityEngine.GameObject.transform;
        TailCall(Sekai.ColorFader.GraphicColor.CollectTargets);

    B4:
        UnresolvedCall();
    }

    public Color get_TargetColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_TargetColor(Color value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        goto B5;

    B4:
        if (x0 == 0) goto B13;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x21 == 0) goto B13;
        CallIndirect(x9);
        goto B4;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

}
