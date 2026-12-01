// Sekai.LivePerformance.CharacterShadowMixerBehaviour
namespace Sekai.LivePerformance;

class CharacterShadowMixerBehaviour
{
    public CharacterShadowMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStart(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;

    B13:
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w22, w0
        if (ArmCondition.LT) goto B13;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B48;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;

    B6:
        if (x8 == 0) goto B48;
        // cmp w23, #1
        if (ArmCondition.LT) goto B48;
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        goto B10;

    B42:
        // cmp x27, x22
        if (ArmCondition.EQ) goto B31;

    B10:
        if (x8 == 0) goto B36;
        // cmp x22, x9
        if (ArmCondition.HS) goto B37;
        if ((w28 & (1UL << 0)) == 0) goto B15;

    B13:
        if (x8 != 0) goto B21;
        goto B36;

    B15:
        if (x23 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Playables.PlayableDirector.time;
        // fcmp d8, d0
        if (ArmCondition.HI) goto B20;
        _ = UnityEngine.Timeline.TimelineClip.end;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Playables.PlayableDirector.time;
        // fcmp d8, d0
        if (ArmCondition.GE) goto B13;

    B20:
        if (x8 == 0) goto B36;

    B21:
        // cmp x22, x9
        if (ArmCondition.HS) goto B37;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;
        goto B26;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B26:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x23 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        // cmp x26, x22
        if (ArmCondition.NE) goto B42;
        goto B42;

    B31:
        if (x0 == 0) goto B36;
        Core.CharacterShadowController.SetDirectionalShadowData(/* … */);
        // cmp w8, w28
        if (ArmCondition.EQ) goto B48;
        if (x8 == 0) goto B36;

    B48:
        return;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    public void Setup(CharacterShadowController shadowController, PlayableDirector director, bool isAdjustShadowAlpha, TimelineClip[] clips)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w23, #1
        if (ArmCondition.LT) goto B21;
        goto B8;

    B6:
        // cmp w25, w8
        if (ArmCondition.HS) goto B24;

    B7:
        UnresolvedCall();
        // cmp w23, w25
        if (ArmCondition.EQ) goto B21;

    B8:
        if (x8 == 0) goto B23;
        // cmp w25, w9
        if (ArmCondition.HS) goto B24;
        if (x8 == 0) goto B23;
        if (x28 == 0) goto B23;
        if (x24 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B18;

    B15:
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;

    B16:
        // cmp x9, x8
        // cmp w25, w8
        if (ArmCondition.LO) goto B7;
        goto B24;

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        goto B16;

    B21:

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

}
