// Sekai.LivePerformance.ScreenChangeEffectMixerBehaviour
namespace Sekai.LivePerformance;

class ScreenChangeEffectMixerBehaviour
{
    public ScreenChangeEffectMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private TimelineClip GetCurrentClip(double time)
    {
        if (x20 == 0) goto B2;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B4;

    B2:

    B3:
        return Result();

    B4:
        goto B6;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B2;

    B6:
        if (x19 == 0) goto B10;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B5;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GE) goto B3;
        goto B5;

    B10:
        UnresolvedCall();
    }

    private void OnChangeClip(TimelineClip newCurrentClip)
    {
        LivePerformance.ScreenChangeEffectMixerBehaviour.StopParticle(/* … */);
        UnresolvedCall();
        TailCall(Sekai.LivePerformance.ScreenChangeEffectMixerBehaviour.PlayParticle);
    }

    private void OnEnterClip(TimelineClip newCurrentClip)
    {
        UnresolvedCall();
        TailCall(Sekai.LivePerformance.ScreenChangeEffectMixerBehaviour.PlayParticle);
    }

    private void OnExitClip()
    {
        LivePerformance.ScreenChangeEffectMixerBehaviour.StopParticle(/* … */);
        TailCall(Unresolved);
    }

    public override void OnGraphStart(Playable playable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        UnityEngine.GameObject.FindGameObjectWithTag(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x20 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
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
        if (x0 == 0) goto B8;
        TailCall(Sekai.LivePerformance.ScreenChangeEffectTrack.DestroyAllEffects);

    B8:
        UnresolvedCall();
    }

    private void PlayParticle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B49;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;

    B10:
        if (x20 == 0) goto B53;
        if (x22 == 0) goto B49;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B49;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;

    B16:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B49;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;

    B20:
        if (x21 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x21 == 0) goto B51;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B23;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        if (x8 == 0) goto B53;
        if (x20 == 0) goto B53;
        // fcmp s0, #0.0
        UnityEngine.ParticleSystem.Simulate(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        UnityEngine.ParticleSystem.Stop(/* … */);
        goto B39;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        LivePerformance.ScreenChangeEffectMixerBehaviour.SetupParticleProperty(/* … */);
        UnityEngine.ParticleSystem.Play(/* … */);

    B49:
        return;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:

    B53:
        UnresolvedCall();
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B65;
        goto B65;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B35;
        goto B67;

    B64:
        UnresolvedCall();
        goto B69;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B48;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Playables.PlayableExtensions.GetTime<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x21 == 0) goto B4;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B13;

    B4:

    B5:
        // cmp x23, x20
        if (ArmCondition.EQ) goto B9;
        if (x20 == 0) goto B19;
        if (x23 != 0) goto B19;

    B8:
        UnresolvedCall();
        LivePerformance.ScreenChangeEffectMixerBehaviour.PlayParticle(/* … */);

    B9:
        if (w8 == 0) goto B22;

    B10:
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();
        LivePerformance.ScreenChangeEffectMixerBehaviour.SimulateParticle(/* … */);

    B12:
        return;

    B13:
        goto B15;

    B14:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B4;

    B15:
        if (x20 == 0) goto B24;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B14;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.GE) goto B5;
        goto B14;

    B19:
        LivePerformance.ScreenChangeEffectMixerBehaviour.StopParticle(/* … */);
        if (x20 != 0) goto B8;
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B22:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        UnresolvedCall();
    }

    public void SetClips(TimelineClip[] clips)
    {
        TailCall(Unresolved);
    }

    public void SetParent(Transform parent)
    {
        TailCall(Unresolved);
    }

    private void SetupParticleProperty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B51;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B10:
        if (x20 == 0) goto B55;
        if (x22 == 0) goto B51;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B51;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B16:
        if (w8 == 0) goto B29;
        if (x8 == 0) goto B55;
        if (x22 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B52;
        _ = UnityEngine.ParticleSystem.main;
        UnityEngine.ParticleSystem.MainModule.set_duration(/* … */);
        goto B20;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        if (w8 != 0) goto B41;
        UnityEngine.Random.Range(/* … */);
        if (x22 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B53;
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        goto B32;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        if (w8 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;

    B43:
        if (x21 == 0) goto B55;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B55;
        UnityEngine.Transform.SetParent(/* … */);
        goto B48;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B47:
        if (x21 == 0) goto B55;

    B48:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B55;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B55;
        UnityEngine.Transform.set_localRotation(/* … */);

    B51:
        return;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B41;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        goto B70;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B29;
        UnresolvedCall();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SimulateParticle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B26;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B10:
        if (x20 == 0) goto B32;
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x20 == 0) goto B31;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B15;

    B26:
        return;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        // fcmp s0, #0.0
        UnityEngine.ParticleSystem.Simulate(/* … */);
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void StopParticle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B33;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B10:
        if (x19 == 0) goto B38;
        if (x21 == 0) goto B33;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B16:
        if (x19 == 0) goto B38;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x19 == 0) goto B37;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B19;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B33:
        return;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B35:
        if (x19 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public PlayableDirector get_PlayableDirector()
    {
        return Result();
    }

    public ScreenChangeEffectTrack get_ScreenChangeEffectTrack()
    {
        return Result();
    }

    public void set_PlayableDirector(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_ScreenChangeEffectTrack(ScreenChangeEffectTrack value)
    {
        TailCall(Unresolved);
    }

}
