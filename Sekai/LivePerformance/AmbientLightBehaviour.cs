// Sekai.LivePerformance.AmbientLightBehaviour
namespace Sekai.LivePerformance;

class AmbientLightBehaviour
{
    public AmbientLightBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void GetParameter(out Color color, out float intensity)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x8 == 0) goto B10;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x8 != 0) goto B4;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        return;
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        LivePerformance.AmbientLightBehaviour.GetParameter(/* … */);
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s1, s0
        if (ArmCondition.PL) goto B7;
        goto B8;

    B7:
        // fcmp s0, s1
        // fcmp s0, #0.0

    B8:
        LivePerformance.AmbientLightBehaviour.SetParameter(/* … */);
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;
    }

    private void SetParameter(Color color, float intensity)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x8 == 0) goto B10;

    B13:
        goto B12;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x8 != 0) goto B13;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        return;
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
