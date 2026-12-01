// Sekai.Core.Streaming.MirrorCloneMixerBehaviour
namespace Sekai.Core.Streaming;

class MirrorCloneMixerBehaviour
{
    public MirrorCloneMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterMixerBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

    public override void DisableProcess()
    {
        TailCall(Sekai.Core.Streaming.MirrorCloneMixerBehaviour.Unregister);
    }

    public override void EnableProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        Core.Streaming.MirrorCloneMixerBehaviour.ResolveCloneRoot(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B14;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B10:
        if (w8 == 0) goto B15;
        Core.Streaming.MirrorPortalManager.GetOrCreate(/* … */);
        if (w8 == 0) goto B16;

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        return;

    B15:
        UnresolvedCall();
        Core.Streaming.MirrorPortalManager.GetOrCreate(/* … */);
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B17:
        if (w8 == 0) goto B19;

    B19:
        if (x22 == 0) goto B24;
        Core.Streaming.MirrorPortalManager.AddClone(/* … */);
        TailCall(Unresolved);

    B21:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(UnityEngine.Debug.LogWarning);

    B24:
        UnresolvedCall();
    }

    public void Initialize(CharacterTrackAsset<TClip>.State state, Func<CharacterModel> characterModelGetter, string trackName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B7;
        goto B20;

    B6:

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B12;
        goto B20;

    B11:

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B17;
        goto B20;

    B16:

    B17:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B21;
        // cmp x9, x1
        if (ArmCondition.NE) goto B20;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B22;

    B20:
        UnresolvedCall();

    B21:

    B22:
        TailCall(Unresolved);
    }

    public override void OnGraphStart(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStart(/* … */);
        return;
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        Core.Streaming.MirrorCloneMixerBehaviour.Unregister(/* … */);
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy);
    }

    private GameObject ResolveCloneRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w8 == 0) goto B10;

    B10:
        if (x20 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        return Result();

    B12:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogWarning(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private void Unregister()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        if (w8 == 0) goto B13;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B9:
        return;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x20 == 0) goto B17;
        Core.Streaming.MirrorPortalManager.RemoveClone(/* … */);

    B16:
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

}
