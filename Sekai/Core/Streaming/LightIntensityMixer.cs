// Sekai.Core.Streaming.LightIntensityMixer
namespace Sekai.Core.Streaming;

class LightIntensityMixer
{
    public LightIntensityMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B43;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B6:
        if (x8 == 0) goto B45;
        // cmp w9, #1
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B45;
        goto B13;

    B11:
        // cmp w8, #1
        if (ArmCondition.GE) goto B44;

    B12:
        if (x8 == 0) goto B45;

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B41;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B12;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B45;
        if (x25 == 0) goto B11;
        goto B22;

    B20:
        Core.Streaming.LightIntensityBehaviour.GetOverrideIntensityValue(/* … */);

    B21:
        if (x8 == 0) goto B45;

    B22:
        // cmp x26, x9
        if (ArmCondition.GE) goto B12;
        if (x9 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if (x8 == 0) goto B45;
        goto B29;

    B48:
        if (x8 == 0) goto B45;

    B29:
        if (x0 == 0) goto B45;
        // cmp w28, w8
        if (ArmCondition.GE) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B54;
        // cmp w9, #1
        if (ArmCondition.NE) goto B20;
        // cmp w10, w8
        if (ArmCondition.LE) goto B48;
        goto B20;

    B54:
        if (x11 == 0) goto B45;
        // cmp w9, #1
        if (ArmCondition.LT) goto B48;
        // cmp x26, x8
        if (ArmCondition.EQ) goto B20;

    B66:
        // cmp x10, x8
        if (ArmCondition.EQ) goto B48;
        // cmp x26, x12
        if (ArmCondition.NE) goto B66;
        // cmp x8, x9
        if (ArmCondition.HS) goto B48;
        goto B20;

    B35:
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B21;
        // cmp x26, x9
        if (ArmCondition.GE) goto B21;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        goto B21;

    B41:
        if (x0 == 0) goto B45;
        Core.Streaming.MeshLightGroup.SetIntensity(/* … */);

    B43:
        return;

    B44:

    B45:
        UnresolvedCall();
    }

    public void SetUp()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public MeshLightGroup get_MeshLightGroup()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_MeshLightGroup(MeshLightGroup value)
    {
        TailCall(Unresolved);
    }

}
