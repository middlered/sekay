// Sekai.Core.Streaming.FollowingEffectMixerBehaviour
namespace Sekai.Core.Streaming;

class FollowingEffectMixerBehaviour
{
    public FollowingEffectMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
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
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;
        goto B5;

    B11:
        Core.Streaming.FollowingEffectBehaviour.ApplyMixedAlpha(/* … */);

    B12:
        Core.Streaming.FollowingEffectBehaviour.ApplyFadeAlpha(/* … */);

    B4:
        // cmp w21, w22
        if (ArmCondition.EQ) goto B9;

    B5:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.Playables.PlayableExtensions.GetPlayState<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B11;
        Core.Streaming.FollowingEffectBehaviour.ApplyMixedAlpha(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        goto B4;

    B9:
        return;
    }

}
