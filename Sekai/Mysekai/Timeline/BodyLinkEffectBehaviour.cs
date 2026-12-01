// Sekai.Mysekai.Timeline.BodyLinkEffectBehaviour
namespace Sekai.Mysekai.Timeline;

class BodyLinkEffectBehaviour
{
    public BodyLinkEffectBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    internal void BindContext(BodyLinkEffectTrack track, PlayableDirector playableDirector)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Playables.PlayableDirector.add_stopped);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void DestroyEffectInstance(PlayableDirector director)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.DestroyImmediate(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;
    }

    private PlayerAvatarView GetPlayerAvatarView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B20:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B22:
        return Result();

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B8:
        if (x0 == 0) goto B13;
        Mysekai.Timeline.BodyLinkEffectTrack.GetBindingCharacter(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Inequality(/* … */);
        // cmp w0, #0
        return Result();

    B13:
        UnresolvedCall();
    }

    public void Initialize(BodyLinkEffectClip clip)
    {
        TailCall(Unresolved);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B4:
        if (w8 == 0) goto B10;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B8:
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x0 == 0) goto B13;
        UnityEngine.ParticleSystem.Stop(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B8;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        Mysekai.Timeline.BodyLinkEffectBehaviour.SpawnEffect(/* … */);

    B8:
        Mysekai.Timeline.BodyLinkEffectBehaviour.PlayEffect(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        TailCall(Sekai.Mysekai.Timeline.BodyLinkEffectBehaviour.SpawnEffect);
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        TailCall(Sekai.Mysekai.Timeline.BodyLinkEffectBehaviour.DestroyEffectInstance);

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.Playables.PlayableDirector.remove_stopped(/* … */);
        TailCall(Sekai.Mysekai.Timeline.BodyLinkEffectBehaviour.DestroyEffectInstance);

    B8:
        UnresolvedCall();
    }

    private void PlayEffect(Playable playable)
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
        if (x0 == 0) goto B10;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.ParticleSystem.Play);

    B10:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        return;
    }

    private void SpawnEffect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        if (x8 == 0) goto B51;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B17;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B15:
        Mysekai.Timeline.BodyLinkEffectBehaviour.GetPlayerAvatarView(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B17:
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B19:
        if (x8 == 0) goto B51;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B54;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B25;
        if (w8 != 0) goto B29;
        if (x21 == 0) goto B51;
        goto B30;

    B25:
        if (x21 == 0) goto B51;
        goto B30;

    B54:
        if (x21 == 0) goto B51;
        Mysekai.PlayerAvatarView.GetAvatarHead(/* … */);
        goto B30;

    B29:

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B36;
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TailCall(CP.LogUtility.LogError);

    B36:
        if (x8 == 0) goto B51;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x21 == 0) goto B51;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x21 == 0) goto B51;
        UnityEngine.Transform.set_localRotation(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (w8 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B51;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 == 0) goto B51;
        UnityEngine.ParticleSystem.set_randomSeed(/* … */);
        goto B49;

    B48:
        UnresolvedCall();

    B49:
        if (x0 == 0) goto B51;
        TailCall(UnityEngine.GameObject.SetActive);

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

}
