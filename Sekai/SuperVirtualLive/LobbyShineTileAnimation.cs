// Sekai.SuperVirtualLive.LobbyShineTileAnimation
namespace Sekai.SuperVirtualLive;

class LobbyShineTileAnimation
{
    public LobbyShineTileAnimation()
    {
        TailCall(System.Object..ctor);
    }

    public void Start(Action callback)
    {
        UnresolvedCall();
        if (x8 == 0) goto B17;
        goto B3;

    B2:
        if (x8 == 0) goto B17;

    B3:
        // cmp w22, w9
        if (ArmCondition.GE) goto B18;
        if (x25 == 0) goto B17;
        if (x8 == 0) goto B17;

    B7:
        // cmp x26, x9
        if (ArmCondition.GE) goto B2;
        if (x27 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B17;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 == 0) goto B17;
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        if (x8 != 0) goto B7;

    B17:
        UnresolvedCall();

    B18:
        // cmp w10, w9
        if (ArmCondition.HS) goto B27;
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B17;

    B22:
        // cmp x20, x9
        if (ArmCondition.GE) goto B26;
        if (x0 == 0) goto B17;
        SuperVirtualLive.LobbyShineTile.Play(/* … */);
        if (x8 != 0) goto B22;
        goto B17;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x8 == 0) goto B13;
        goto B3;

    B2:
        if (x8 == 0) goto B13;

    B3:
        // cmp w20, w9
        if (ArmCondition.GE) goto B12;
        if (x21 == 0) goto B13;
        if (x8 == 0) goto B13;
        goto B8;

    B7:
        if (x8 == 0) goto B13;

    B8:
        // cmp x22, x9
        if (ArmCondition.GE) goto B2;
        if (x9 == 0) goto B13;
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        goto B7;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B4;

    B3:
        return;

    B4:
        if (x8 == 0) goto B15;
        // cmp w9, w10
        if (ArmCondition.LT) goto B8;
        // cmp w9, w11
        if (ArmCondition.GE) goto B16;

    B8:
        // cmp w9, w10
        if (ArmCondition.HS) goto B21;
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B15;

    B12:
        // cmp x20, x9
        if (ArmCondition.GE) goto B3;
        if (x0 == 0) goto B15;
        SuperVirtualLive.LobbyShineTile.Play(/* … */);
        if (x8 != 0) goto B12;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s8, s0
        if (ArmCondition.MI) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
    }

}
