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

    private void ApplyBlackout(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LivePerformance.SekaiManaBlackoutMixerBehaviour.ResolveMovieMaterialPlayers(/* … */);
        if (x8 == 0) goto B22;
        goto B6;

    B4:
        LivePerformance.SekaiManaBlackoutMixerBehaviour.ApplyBlackoutToMaterials(/* … */);

    B5:
        if (x8 == 0) goto B22;

    B6:
        // cmp x22, x9
        if (ArmCondition.GE) goto B21;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        if (x20 == 0) goto B22;
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B18;

    B14:
        LivePerformance.SekaiManaBlackoutMixerBehaviour.ApplyBlackoutToMaterials(/* … */);
        if (x8 == 0) goto B19;

    B15:
        if (w8 != 0) goto B4;
        goto B20;

    B17:
        if (w8 != 0) goto B14;

    B18:
        UnresolvedCall();
        LivePerformance.SekaiManaBlackoutMixerBehaviour.ApplyBlackoutToMaterials(/* … */);
        if (x8 != 0) goto B15;

    B19:
        if (w8 != 0) goto B4;

    B20:
        UnresolvedCall();
        goto B4;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private static void ApplyBlackoutToMaterials(CriManaMovieMaterial[] manaMovieMaterials, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B8;

    B5:
        if (x20 == 0) goto B20;
        UnityEngine.Material.SetFloat(/* … */);

    B7:
        // cmp x21, x8
        if (ArmCondition.GE) goto B19;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B12:
        if (x20 == 0) goto B20;
        if (w9 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B17:
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        TailCall(Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour.ApplyBlackout);
    }

    public override void OnGraphStop(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStop(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;

    B38:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B39:
        TailCall(Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour.ApplyBlackout);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        if (x8 == 0) goto B2;
        TailCall(Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour.ApplyBlackout);

    B2:
        return;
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

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        goto B44;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;

    B47:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B15;
        goto B10;

    B9:
        // cmp w22, w23
        if (ArmCondition.EQ) goto B51;

    B10:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B9;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B9;
        goto B9;

    B15:

    B51:
        LivePerformance.SekaiManaBlackoutMixerBehaviour.ApplyBlackout(/* … */);

    B44:
        return;
    }

    private void ResolveMovieMaterialPlayers()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B9;
        if (x1 == 0) goto B9;
        if (x9 == 0) goto B10;
        // cmp w9, w1
        if (ArmCondition.NE) goto B10;
        if (w9 == 0) goto B11;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B12;

    B9:
        UnresolvedCall();
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B7;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B12:
        return;

    B13:
        if (x8 == 0) goto B39;
        goto B17;

    B15:
        // cmp x26, x8
        if (ArmCondition.LO) goto B34;
        goto B40;

    B17:
        // cmp x26, x8
        if (ArmCondition.GE) goto B12;
        if (x8 == 0) goto B39;
        // cmp x26, x9
        if (ArmCondition.HS) goto B40;
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;

    B22:
        if (x8 != 0) goto B17;
        goto B39;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B25:
        if (x8 == 0) goto B39;
        // cmp x26, x9
        if (ArmCondition.HS) goto B40;
        if (x0 == 0) goto B39;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B15;
        // cmp w11, w10
        if (ArmCondition.LO) goto B32;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B36;

    B32:
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;

    B33:
        // cmp x9, x8
        // cmp x26, x8
        if (ArmCondition.HS) goto B40;

    B34:
        UnresolvedCall();
        if (x8 != 0) goto B17;
        goto B39;

    B36:
        UnresolvedCall();
        if (x0 == 0) goto B41;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        goto B33;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(PlayableDirector director, SekaiManaTrack[] manaTracks)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour.ResolveMovieMaterialPlayers);
    }

}
