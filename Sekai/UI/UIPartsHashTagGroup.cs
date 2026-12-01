// Sekai.UI.UIPartsHashTagGroup
namespace Sekai.UI;

class UIPartsHashTagGroup
{
    public UIPartsHashTagGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public float GetLayoutSpacing()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public float GetWidth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return Result();

    B5:
        _ = UnityEngine.RectTransform.rect;
        return Result();
    }

    public void Setup(UIPartsHashTagViewModel[] viewModels)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B10;
        UI.UIPartsHashTag.Setup(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
