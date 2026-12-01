// Sekai.Core.Live.SpringManagerActiveMixerBehaviour
namespace Sekai.Core.Live;

class SpringManagerActiveMixerBehaviour
{
    public SpringManagerActiveMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        Core.Live.SpringManagerActiveMixerBehaviour.RefreshSpringManager(/* … */);
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        Core.Live.SpringManagerActiveMixerBehaviour.RefreshSpringManager(/* … */);
        return;
    }

    private void RefreshSpringManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x9 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B8;

    B7:
        if (ArmCondition.EQ) goto B27;

    B8:
        if (x10 == 0) goto B37;
        if (x11 == 0) goto B37;
        if ((w11 & (1UL << 0)) != 0) goto B27;
        // fcmp d2, #0.0
        if (ArmCondition.LS) goto B7;
        // fcmp s2, #0.0
        if (ArmCondition.HI) goto B7;
        if (x21 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B41;

    B16:
        // cmp x22, x8
        if (ArmCondition.GE) goto B38;

    B41:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        goto B21;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B21:
        if (x19 == 0) goto B37;
        _ = UnityEngine.Behaviour.enabled;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B25:
        UTJ.SpringManager.UpdateDynamics(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B25;
        goto B16;

    B27:
        if (x20 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B32;

    B31:
        // cmp x21, x8
        if (ArmCondition.GE) goto B38;

    B32:
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        goto B42;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B42:
        if (x19 == 0) goto B37;
        _ = UnityEngine.Behaviour.enabled;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B31;

    B38:
        return;

    B37:
        UnresolvedCall();
    }

    public void Setup(GameObject go)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B12;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B11:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x20 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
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

}
