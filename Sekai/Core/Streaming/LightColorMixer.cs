// Sekai.Core.Streaming.LightColorMixer
namespace Sekai.Core.Streaming;

class LightColorMixer
{
    public LightColorMixer()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if (w9 == 0) goto B38;

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B32;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B36;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B6:
        if (x8 == 0) goto B29;
        // cmp w11, #1
        if (ArmCondition.LT) goto B15;
        // cmp x10, #0x1c
        if (ArmCondition.LO) goto B44;
        // cmp x14, x12
        // ccmp x1, x0, #0, hs
        // ccmp x15, x13, #0, hs
        // ccmp x17, x16, #0, hs
        if (ArmCondition.LO) goto B44;

    B11:
        if (ArmCondition.NE) goto B11;
        if (x12 != 0) goto B13;
        goto B15;

    B44:

    B13:

    B14:
        if (ArmCondition.NE) goto B14;

    B15:
        if (x8 == 0) goto B29;
        goto B19;

    B17:
        // cmp w8, #1
        if (ArmCondition.GE) goto B33;

    B18:
        if (x8 == 0) goto B29;

    B19:
        // cmp w22, w8
        if (ArmCondition.GE) goto B30;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B18;
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B29;
        if (x23 == 0) goto B17;

    B26:
        // cmp x24, x9
        if (ArmCondition.GE) goto B18;
        if (x9 == 0) goto B29;
        Core.Streaming.LightColorBehaviour.GetColorValue(/* … */);
        if (x8 != 0) goto B26;

    B29:
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B29;
        Core.Streaming.MeshLightGroup.SetColor(/* … */);

    B32:
        return;

    B33:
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

    public Color[] get_ColorArray()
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
