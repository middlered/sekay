// Sekai.Core.Streaming.UniqueEffectTrack
namespace Sekai.Core.Streaming;

class UniqueEffectTrack
{
    public UniqueEffectTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    private void CreateEffectObject(UniqueEffectClip clip)
    {
        // Generated implementations: 2, 64 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        return;

    B15:
        if (x22 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        if (x22 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.set_hideFlags(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B25;
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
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

    B2:
        if (x8 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B4:
        Core.Streaming.UniqueEffectTrack.DestroyEffects(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B9;

    B7:
        Core.Streaming.UniqueEffectTrack.CreateEffectObject(/* … */);

    B8:
        // cmp w26, w8
        if (ArmCondition.GE) goto B21;

    B9:
        if (x24 == 0) goto B24;
        if (x8 == 0) goto B12;
        // cmp w12, w11
        if (ArmCondition.HS) goto B19;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (x25 == 0) goto B24;
        _ = UnityEngine.Timeline.TimelineClip.easeInDuration;
        if (x20 == 0) goto B24;
        _ = UnityEngine.Timeline.TimelineClip.easeOutDuration;
        if (x20 != 0) goto B7;
        goto B24;

    B19:
        // cmp x10, x9
        if (w8 != 0) goto B14;
        goto B13;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);

    B24:
        UnresolvedCall();
    }

    private void DestroyEffect(UniqueEffectClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        if (w8 == 0) goto B15;
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B16;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w8 != 0) goto B11;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.DestroyImmediate(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void DestroyEffects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B6:
        Core.Streaming.UniqueEffectTrack.DestroyEffect(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B6;

    B7:
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        TailCall(Sekai.Core.Streaming.UniqueEffectTrack.DestroyEffects);
    }

}
