// Sekai.Core.Live.PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>
namespace Sekai.Core.Live;

class PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>
{
    protected PostEffectTrackBase()
    {
        TailCall(Sekai.Core.Live.PostEffectTrackAsset..ctor);
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        _ = UnityEngine.Timeline.TrackAsset.clips;
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B6:
        Core.Live.PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>.SetParamTypeForClip(/* … */);
        // cmp x27, x8
        if (ArmCondition.LT) goto B6;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x21 == 0) goto B24;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B24;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        UnresolvedCall();
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        _ = UnityEngine.Timeline.TrackAsset.clips;
        if (x22 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public string GetDisplayLabel()
    {
        if ((w10 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B10;

    B2:

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    protected override void OnCreateClip(TimelineClip clip)
    {
        TailCall(Sekai.Core.Live.PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>.SetParamTypeForClip);
    }

    private void OnValidate()
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Timeline.TrackAsset.clips;
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B4:
        Core.Live.PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>.SetParamTypeForClip(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B4;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetParamType(TParamType paramType)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B7;
        _ = UnityEngine.Timeline.TrackAsset.clips;
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B4:
        Core.Live.PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>.SetParamTypeForClip(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B4;

    B5:
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    void Sekai_Core_Live_PostEffectTrackBase_object____Il2CppFullySharedGenericType____Il2CppFullySharedGenericStructType___SetParamTypeForClip (Sekai_Core_Live_PostEffectTrackBase_TMixerBehaviour__TClip__TParamType__o* __this, UnityEngine_Timeline_TimelineClip_o* clip, const MethodInfo_464DC24* method) // Native signature
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x27 == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        return;

    B20:
        UnresolvedCall();
    }

    void Sekai_Core_Live_PostEffectTrackBase_object____Il2CppFullySharedGenericType____Il2CppFullySharedGenericStructType___SetParamTypeForClip (Sekai_Core_Live_PostEffectTrackBase_TMixerBehaviour__TClip__TParamType__o* __this, const MethodInfo_464DBA0* method) // Native signature
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Timeline.TrackAsset.clips;
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B4:
        Core.Live.PostEffectTrackBase<object, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>.SetParamTypeForClip(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B4;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public Type SupportClipType()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(System.Type.GetTypeFromHandle);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(System.Type.GetTypeFromHandle);
    }

    public TParamType get_ParamType()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
