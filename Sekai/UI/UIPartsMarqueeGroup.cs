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
        if (w8 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsMarqueeGroup.UpdateMarquee);

    B2:
        return;
    }

    private void UpdateMarquee()
    {
        if (x8 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x12 == 0) goto B10;
        // cmp w12, #0
        if (ArmCondition.NE) goto B3;
        if (w10 == 0) goto B11;

    B6:

    B7:
        // cmp w20, w9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B10;
        UI.UIPartsMarquee.Restart(/* … */);
        if (x8 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        return;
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
