// Sekai.UI.CustomLayoutElement
namespace Sekai.UI;

class CustomLayoutElement
{
    public CustomLayoutElement()
    {
        TailCall(UnityEngine.UI.LayoutElement..ctor);
    }

    public override int get_layoutPriority()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public override float get_preferredHeight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8

    B5:
        UnityEngine.UI.LayoutUtility.GetPreferredHeight(/* … */);
        // fcmp s0, s1
        return Result();

    B6:
        return Result();
    }

    public override float get_preferredWidth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8

    B5:
        UnityEngine.UI.LayoutUtility.GetPreferredWidth(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B7;

    B7:
        return Result();

    B8:
        return Result();
    }

    public override void set_layoutPriority(int value)
    {
        TailCall(UnityEngine.UI.LayoutElement.set_layoutPriority);
    }

    public override void set_preferredHeight(float value)
    {
        TailCall(UnityEngine.UI.LayoutElement.set_preferredHeight);
    }

    public override void set_preferredWidth(float value)
    {
        TailCall(UnityEngine.UI.LayoutElement.set_preferredWidth);
    }

}
