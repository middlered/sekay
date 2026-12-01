// Sekai.Live.VolumeMixerBehaviour
namespace Sekai.Live;

class VolumeMixerBehaviour
{
    public VolumeMixerBehaviour()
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

    B2:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B12;
        goto B14;

    B5:
        // cmp w21, w22
        if (ArmCondition.EQ) goto B12;

    B14:
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B7;
        goto B5;

    B12:
        return;

    B7:
        UnresolvedCall();
    }

}
