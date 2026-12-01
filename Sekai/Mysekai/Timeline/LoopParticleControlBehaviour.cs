// Sekai.Mysekai.Timeline.LoopParticleControlBehaviour
namespace Sekai.Mysekai.Timeline;

class LoopParticleControlBehaviour
{
    public LoopParticleControlBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void InitializeParticleSystems()
    {
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w9 == 0) goto B34;

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        goto B7;

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B32;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x1 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        // cmp w9, #1
        if (ArmCondition.LT) goto B38;
        if (x22 == 0) goto B29;
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.duration;
        if (x23 == 0) goto B29;
        if (w8 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnityEngine.ParticleSystem.Stop(/* … */);
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.loop;
        if (w0 == 0) goto B19;

    B19:
        if (x8 == 0) goto B29;
        goto B22;

    B21:
        if (x8 == 0) goto B29;

    B22:
        // cmp w24, w9
        if (ArmCondition.GE) goto B38;
        if (x22 == 0) goto B29;
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.duration;
        if (x25 == 0) goto B29;
        // cmp w24, w8
        if (ArmCondition.HS) goto B30;
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.loop;
        if (w0 == 0) goto B21;
        goto B21;

    B38:

    B7:
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetPlayState<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B4;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B4;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B15;
        UnityEngine.ParticleSystem.Stop(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B45:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w9 == 0) goto B47;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B43;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B6:
        Mysekai.Timeline.LoopParticleControlBehaviour.InitializeParticleSystems(/* … */);
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B17;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B18;
        goto B42;

    B17:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B42;

    B18:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B49;
        goto B42;

    B21:
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B26;

    B23:
        // cmp w20, w9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B26;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        if (x8 != 0) goto B23;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B49:
        // cmp w8, #1
        if (ArmCondition.NE) goto B50;
        if (x8 == 0) goto B50;
        if (x9 == 0) goto B50;
        if (w9 == 0) goto B44;
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B50;
        UnresolvedCall();

    B50:
        if ((w8 & (1UL << 0)) == 0) goto B40;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B38;
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Simulate(/* … */);

    B38:
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B42;

    B40:
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Play(/* … */);

    B42:

    B43:
        return;

    B44:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        Mysekai.Timeline.LoopParticleControlBehaviour.InitializeParticleSystems(/* … */);
        return;
    }

    public override void OnPlayableCreate(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnPlayableCreate(/* … */);
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B24;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B10:
        if (w8 == 0) goto B13;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B23;

    B13:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B14:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B25;
        UnityEngine.ParticleSystem.Simulate(/* … */);
        goto B24;

    B18:
        if (x0 == 0) goto B25;
        UnityEngine.ParticleSystem.Simulate(/* … */);
        goto B22;

    B20:
        if (x0 == 0) goto B25;
        UnityEngine.ParticleSystem.Simulate(/* … */);

    B22:

    B23:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void SetTargetGameObject(GameObject obj)
    {
        TailCall(Unresolved);
    }

}
