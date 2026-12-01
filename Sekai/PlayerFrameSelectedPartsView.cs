// Sekai.PlayerFrameSelectedPartsView
namespace Sekai;

class PlayerFrameSelectedPartsView
{
    public PlayerFrameSelectedPartsView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void RefreshSelectedPart(PlayerFramePartPosition position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        goto B6;

    B4:
        // cmp x8, #4
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B5:
        if (x8 == 0) goto B15;

    B6:
        // cmp x25, x9
        if (ArmCondition.GE) goto B16;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        if (x8 == 0) goto B15;
        // cmp x25, x9
        if (ArmCondition.HS) goto B17;
        if (x8 == 0) goto B15;
        if (x0 != 0) goto B4;

    B15:
        UnresolvedCall();

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void Setup(Action<int> onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        goto B5;

    B4:
        if (x8 == 0) goto B15;

    B5:
        // cmp x21, x9
        if (ArmCondition.GE) goto B14;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x8 == 0) goto B15;
        // cmp x21, x9
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B15;
        PlayerFrameSelectedPartsVisibleItem.Setup(/* … */);
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
