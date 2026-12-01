// Sekai.UI.UIPartsMarqueeGroup
namespace Sekai.UI;

class UIPartsMarqueeGroup
{
    public UIPartsMarqueeGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x9 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x11 == 0) goto B6;
        if (ArmCondition.NE) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.UI.UIPartsMarqueeGroup.UpdateMarquee);

    B2:
        return;
    }

    private void UpdateMarquee()
    {
        if (x8 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;

    B3:
        if (x12 == 0) goto B10;
        if (ArmCondition.NE) goto B3;
        if ((w11 & (1UL << 0)) == 0) goto B22;

    B13:
        goto B15;

    B14:
        if (x8 == 0) goto B10;

    B15:
        // cmp w21, w9
        if (ArmCondition.GE) goto B22;
        if (x20 == 0) goto B10;
        UI.UIPartsMarquee.NeedsMarqueeMoveWidth(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B8:
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B10;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        goto B14;

    B22:
        return;

    B10:
        UnresolvedCall();
    }

    public bool get_EnableMarquee()
    {
        return Result();
    }

    public void set_EnableMarquee(bool value)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

}
