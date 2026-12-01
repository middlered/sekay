// Sekai.EventLiveResult.EventResultScore
namespace Sekai.EventLiveResult;

class EventResultScore
{
    public EventResultScore()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public IEnumerator Play(bool skip)
    {
        // Generated implementations: 6, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Setup(EventResultScore.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B25;
        EventUtility.GetIconSprite(/* … */);
        if (x21 == 0) goto B25;
        UnityEngine.UI.Image.set_sprite(/* … */);
        EventUtility.GetIconSprite(/* … */);
        if (x21 == 0) goto B25;
        UnityEngine.UI.Image.set_sprite(/* … */);
        EventUtility.GetIconSprite(/* … */);
        if (x21 == 0) goto B25;
        UnityEngine.UI.Image.set_sprite(/* … */);
        EventUtility.GetIconSprite(/* … */);
        if (x21 == 0) goto B25;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        TailJumpIndirect(x3);

    B25:
        UnresolvedCall();
    }

}
