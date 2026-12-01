// Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour
namespace Sekai.LivePerformance;

class SekaiManaBlackoutMixerBehaviour
{
    static SekaiManaBlackoutMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public SekaiManaBlackoutMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        return;
    }

    public override void OnGraphStop(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStop(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B34;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;

    B6:
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B34;
        goto B10;

    B9:
        if (x8 == 0) goto B35;

    B10:
        // cmp x22, x9
        if (ArmCondition.GE) goto B34;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B15:
        if (x20 == 0) goto B35;
        if (x8 == 0) goto B9;
        if (x24 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B21;

    B20:
        // cmp x25, x8
        if (ArmCondition.GE) goto B9;

    B21:
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;
        goto B25;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B25:
        if (x20 == 0) goto B35;
        if (w9 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;
        goto B30;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x20 == 0) goto B35;
        UnityEngine.Material.SetFloat(/* … */);
        goto B20;

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B44;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;

    B7:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B15;
        goto B10;

    B9:
        // cmp w22, w23
        if (ArmCondition.EQ) goto B16;

    B10:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B9;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B9;
        goto B9;

    B15:

    B16:
        if (x8 == 0) goto B44;
        if (x9 == 0) goto B44;
        goto B20;

    B19:
        if (x8 == 0) goto B45;

    B20:
        // cmp x21, x9
        if (ArmCondition.GE) goto B44;
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        goto B25;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B25:
        if (x20 == 0) goto B45;
        if (x8 == 0) goto B19;
        if (x23 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B31;

    B30:
        // cmp x25, x8
        if (ArmCondition.GE) goto B19;

    B31:
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;
        goto B35;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B35:
        if (x20 == 0) goto B45;
        if (w9 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;
        goto B40;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x20 == 0) goto B45;
        UnityEngine.Material.SetFloat(/* … */);
        goto B30;

    B44:
        return;

    B45:
        UnresolvedCall();
    }

    public void Setup(PlayableDirector director, SekaiManaTrack[] manaTracks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        if (x1 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        if (x21 == 0) goto B21;
        goto B9;

    B7:
        // cmp x22, x8
        if (ArmCondition.HS) goto B22;

    B8:
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.GE) goto B20;

    B9:
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x25 == 0) goto B21;
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B16;

    B13:
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;

    B14:
        // cmp x9, x8
        // cmp x22, x8
        if (ArmCondition.LO) goto B8;
        goto B22;

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        goto B14;

    B19:
        UnresolvedCall();
        TailCall(Unresolved);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

}
