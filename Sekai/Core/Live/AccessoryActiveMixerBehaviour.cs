// Sekai.Core.Live.AccessoryActiveMixerBehaviour
namespace Sekai.Core.Live;

class AccessoryActiveMixerBehaviour
{
    public AccessoryActiveMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        Core.Live.AccessoryActiveMixerBehaviour.RefreshMeshRenderer(/* … */);
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        UnityEngine.Playables.PlayableBehaviour.ProcessFrame(/* … */);
        Core.Live.AccessoryActiveMixerBehaviour.RefreshMeshRenderer(/* … */);
        return;
    }

    private void RefreshMeshRenderer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B33;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B29;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B7:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x9 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B12;

    B11:
        if (ArmCondition.EQ) goto B18;

    B12:
        if (x10 == 0) goto B30;
        if (x11 == 0) goto B30;
        if ((w11 & (1UL << 0)) != 0) goto B18;
        // fcmp d2, #0.0
        if (ArmCondition.LS) goto B11;
        // fcmp s2, #0.0
        if (ArmCondition.HI) goto B11;
        goto B19;

    B18:

    B19:
        if (x22 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B23;

    B35:
        UnityEngine.Renderer.set_enabled(/* … */);

    B22:
        // cmp x23, x8
        if (ArmCondition.GE) goto B29;

    B23:
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        goto B36;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B36:
        if (x19 != 0) goto B35;

    B30:
        UnresolvedCall();

    B29:
        return;
    }

    public void Setup(GameObject go)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B18;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B17:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        if (x20 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B10:
        if (x20 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B14:
        return;

    B15:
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
