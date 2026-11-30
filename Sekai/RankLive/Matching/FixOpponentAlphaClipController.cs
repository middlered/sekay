// Sekai.RankLive.Matching.FixOpponentAlphaClipController
namespace Sekai.RankLive.Matching;

class FixOpponentAlphaClipController
{
    static FixOpponentAlphaClipController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public FixOpponentAlphaClipController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void PassThresholdToShader(Material material, float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.Material.SetFloat);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void StartFadeOut()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void Update()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Sekai.RankLive.Matching.FixOpponentAlphaClipController.PassThresholdToShader);

    B2:
        UnresolvedCall();
    }

    public void add_OnStartFadeOut(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public void remove_OnStartFadeOut(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

}
