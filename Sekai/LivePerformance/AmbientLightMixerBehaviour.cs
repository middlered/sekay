// Sekai.LivePerformance.AmbientLightMixerBehaviour
namespace Sekai.LivePerformance;

class AmbientLightMixerBehaviour
{
    public AmbientLightMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStart(Playable playable)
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
        if (ArmCondition.LT) goto B19;
        goto B23;

    B21:
        UnresolvedCall();

    B22:
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w21, w0
        if (ArmCondition.GE) goto B19;

    B23:
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B26:
        if (x22 == 0) goto B20;
        goto B21;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B13:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;
        goto B27;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B27:
        if (x22 == 0) goto B20;
        goto B21;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void Setup(SekaiAmbientLight stageAmbientLight)
    {
        TailCall(Unresolved);
    }

    public void Setup(SekaiCharacterAmbientLight characterAmbientLight)
    {
        TailCall(Unresolved);
    }

}
