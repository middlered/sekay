// Sekai.LivePerformance.EffectBehaviour
namespace Sekai.LivePerformance;

class EffectBehaviour
{
    public EffectBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private Transform FindCharacterPositionNote(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B21;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.GameObject.Find(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B21;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B6:
        if (x19 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B21:
        return Result();

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B10:
        if (x19 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w9 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetPlayState<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B4;
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B11;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B19;

    B11:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (x0 == 0) goto B27;
        UnityEngine.ParticleSystem.Stop(/* … */);
        return;

    B33:
        if (x0 == 0) goto B27;
        UnityEngine.ParticleSystem.Stop(/* … */);
        return;

    B19:
        if (x8 == 0) goto B27;

    B21:
        // cmp w20, w9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B27;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x8 != 0) goto B21;

    B27:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B50;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B50;

    B6:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B57;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.NE) goto B57;
        UnityEngine.Playables.PlayableExtensions.GetDuration<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B51;

    B54:
        // cmp w20, w9
        if (ArmCondition.GE) goto B57;
        if (x0 == 0) goto B51;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        if (x8 != 0) goto B54;
        goto B51;

    B57:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        UnityEngine.Transform.SetParent(/* … */);

    B13:
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        if (x0 == 0) goto B51;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B32;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B22:
        if (w8 == 0) goto B40;

    B23:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;
        goto B50;

    B32:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B33:
        if (x8 == 0) goto B51;

    B35:
        // cmp w20, w9
        if (ArmCondition.GE) goto B39;
        if (x0 == 0) goto B51;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x8 != 0) goto B35;

    B51:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B23;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B41:
        if (w8 == 0) goto B44;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B45;
        goto B50;

    B44:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B50;

    B45:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B48;
        if (x0 == 0) goto B51;
        UnityEngine.ParticleSystem.Simulate(/* … */);

    B48:
        if (x0 == 0) goto B51;
        UnityEngine.ParticleSystem.Play(/* … */);

    B50:
        return;
    }

    public override void OnGraphStart(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (w8 == 0) goto B9;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B17;
        LivePerformance.EffectBehaviour.FindCharacterPositionNote(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B14:
        UnityEngine.GameObject.Find(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B23;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B23:
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B36;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B6:
        if (w8 == 0) goto B26;
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B27;

    B36:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;

    B37:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B35;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B44;
        goto B23;

    B26:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B27:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B41;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B41;
        if (x0 == 0) goto B35;
        goto B43;

    B41:
        if (x0 == 0) goto B35;

    B43:
        UnityEngine.ParticleSystem.Simulate(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B37;
        goto B25;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:

    B23:
        if (x24 == 0) goto B35;
        UnityEngine.Transform.set_up(/* … */);

    B25:
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;

    B35:
        UnresolvedCall();
    }

    public void SetEffectInstance(GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        UnresolvedCall();
        if (w9 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.LT) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        if (x22 == 0) goto B34;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B14;
        UnityEngine.ParticleSystem.Stop(/* … */);
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B41;

    B14:
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);

    B41:
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x22 == 0) goto B34;
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.loop;
        if (w0 == 0) goto B19;

    B19:
        if (x8 == 0) goto B34;
        goto B22;

    B21:
        if (x8 == 0) goto B34;

    B22:
        // cmp w9, w10
        if (ArmCondition.GE) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (x22 != 0) goto B30;
        goto B34;

    B26:
        if (x22 == 0) goto B34;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B29;
        UnityEngine.ParticleSystem.Stop(/* … */);
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B30;

    B29:
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);

    B30:
        _ = UnityEngine.ParticleSystem.main;
        _ = UnityEngine.ParticleSystem.MainModule.loop;
        if (w0 == 0) goto B21;
        goto B21;

    B32:
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    public void SetParent(Transform parent)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        return;
    }

    public Action get_OnDestroy()
    {
        return Result();
    }

    public void set_OnDestroy(Action value)
    {
        TailCall(Unresolved);
    }

}
