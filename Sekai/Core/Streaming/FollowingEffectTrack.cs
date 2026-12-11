// Sekai.Core.Streaming.FollowingEffectTrack
namespace Sekai.Core.Streaming;

class FollowingEffectTrack
{
    public FollowingEffectTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    private void CreateEffectObject(FollowingEffectClip clip, Transform followTarget, Func<Transform> followTargetResolver)
    {
        // Generated implementations: 1, 32 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B28;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B9:
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B29;
        goto B24;

    B15:
        if (x24 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x24 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.set_hideFlags(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;

    B24:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        // Generated implementations: 1, 364 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B98;
        goto B11;

    B5:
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
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B98:
        if (w8 != 0) goto B99;
        UnresolvedCall();

    B99:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();

    B11:
        Core.Streaming.FollowingEffectTrack.DestroyEffects(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        goto B14;

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B78;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B100;
        goto B72;

    B21:
        CallIndirect(x9);
        if (x0 == 0) goto B72;

    B100:
        goto B24;

    B23:
        if (x25 == 0) goto B72;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (x25 == 0) goto B75;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B73;
        UnresolvedCall();
        if (x25 == 0) goto B74;
        if (x8 == 0) goto B42;
        // cmp w12, w11
        if (ArmCondition.HS) goto B44;

    B42:
        if (w8 != 0) goto B46;
        goto B45;

    B44:
        // cmp x10, x9
        if (w8 != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x27 == 0) goto B76;
        if (x1 == 0) goto B23;
        // cmp w8, #2
        if (ArmCondition.GT) goto B53;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B56;
        // cmp w8, #2
        if (ArmCondition.NE) goto B102;
        Core.Streaming.FollowingEffectTrack.ResolveBoneFollowTarget(/* … */);
        goto B58;

    B53:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B57;
        // cmp w8, #4
        if (ArmCondition.NE) goto B102;
        Core.Streaming.FollowingEffectTrack.ResolveMusicItemFollowTarget(/* … */);
        goto B58;

    B56:
        Core.Streaming.FollowingEffectTrack.ResolveObjectFollowTarget(/* … */);
        goto B58;

    B57:
        Core.Streaming.FollowingEffectTrack.ResolvePlayerFollowTarget(/* … */);

    B58:

    B102:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        Core.Streaming.FollowingEffectTrack.RenameClipDisplayName(/* … */);
        _ = UnityEngine.Timeline.TimelineClip.mixOutDuration;
        // fcmp d0, #0.0
        Core.Streaming.FollowingEffectTrack.CreateEffectObject(/* … */);
        goto B23;

    B60:
        if (x23 == 0) goto B68;

    B61:
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);

    B68:
        if (x22 != 0) goto B79;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);
        return Result();

    B72:
        UnresolvedCall();
        goto B77;

    B73:
        UnresolvedCall();
        goto B77;

    B74:
        UnresolvedCall();
        goto B77;

    B75:
        UnresolvedCall();
        goto B77;

    B76:
        UnresolvedCall();

    B77:

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B61;
        goto B68;

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DestroyEffect(FollowingEffectClip clip)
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        if (w9 == 0) goto B22;

    B6:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = UnityEngine.Application.isPlaying;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Destroy(/* … */);
        goto B7;

    B22:
        UnresolvedCall();
        goto B6;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static Transform FindChildRecursive(Transform parent, string childName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B11;

    B5:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Core.Streaming.FollowingEffectTrack.FindChildRecursive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.LT) goto B5;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private Transform FindMusicItemRoot(int characterIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B12;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B6:
        Core.Streaming.FollowingEffectTrack.WarnOnce(/* … */);
        goto B26;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x0 == 0) goto B27;
        Core.Streaming.StreamingLiveController.GetCharacterRoot(/* … */);
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B13:
        if (x21 == 0) goto B27;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B18;

    B17:
        // cmp x23, w8, sxtw
        if (ArmCondition.GE) goto B26;

    B18:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        goto B22;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B22:
        // cmp x23, x8
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        // cmp w9, w19
        if (ArmCondition.NE) goto B17;
        TailCall(UnityEngine.Component.get_transform);

    B26:
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private Transform GetCharacterRoot()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Streaming.StreamingLiveController.GetCharacterRoot);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private Transform GetDecorationRoot(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x0 == 0) goto B13;
        Core.Streaming.StreamingLiveController.GetDecorationByAssetName(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private Transform GetMusicItemRoot(int characterIndex, Dictionary<int, Transform> musicItemCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        return Result();

    B5:
        TailCall(Sekai.Core.Streaming.FollowingEffectTrack.FindMusicItemRoot);

    B6:
        Core.Streaming.FollowingEffectTrack.FindMusicItemRoot(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return Result();
    }

    private void OnDisable()
    {
        TailCall(Sekai.Core.Streaming.FollowingEffectTrack.DestroyEffects);
    }

    private void RenameClipDisplayName(TimelineClip clip, FollowingEffectClip asset)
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B30;
        if (x22 == 0) goto B30;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x19 == 0) goto B30;
        goto B26;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B9:
        // cmp w8, #2
        if (ArmCondition.GT) goto B14;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = UnityEngine.Object.name;
        goto B18;

    B14:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #4
        if (ArmCondition.NE) goto B20;
        System.String.IsNullOrEmpty(/* … */);
        // cmp w0, #0
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = UnityEngine.Object.name;

    B18:
        System.String.Format(/* … */);
        if (x19 != 0) goto B29;
        goto B30;

    B20:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Object.name;
        if (x19 != 0) goto B25;
        goto B30;

    B23:
        System.String.IsNullOrEmpty(/* … */);
        // cmp w0, #0
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B30;
        // cmp w8, #0
        _ = UnityEngine.Object.name;
        System.String.Format(/* … */);
        if (x19 == 0) goto B30;

    B25:

    B26:
        TailCall(Unresolved);

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = UnityEngine.Object.name;
        System.String.Format(/* … */);
        if (x19 == 0) goto B30;

    B29:
        UnresolvedCall();
        return;

    B30:
        UnresolvedCall();
    }

    private Transform ResolveBone(Transform characterTransform, CharacterBoneType boneType)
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
        if (x19 == 0) goto B43;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        // cmn w21, #1
        if (ArmCondition.EQ) goto B8;
        // cmn w21, #2
        if (ArmCondition.NE) goto B11;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B42;

    B8:
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        // cmp w0, #0
        goto B42;

    B11:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B24;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B15:
        if (x22 == 0) goto B43;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;
        goto B42;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B21:
        if (x22 == 0) goto B43;
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B24:
        _ = UnityEngine.Object.name;
        System.String.Format(/* … */);
        _ = UnityEngine.Object.name;
        System.String.Format(/* … */);
        goto B41;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B24;

    B26:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (x0 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B31;

    B30:
        // cmp x27, x8
        if (ArmCondition.GE) goto B40;

    B31:
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;
        goto B35;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B35:
        // cmp x27, x8
        if (ArmCondition.HS) goto B44;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B30;
        // cmp w27, w8
        if (ArmCondition.HS) goto B44;
        goto B42;

    B40:
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        System.String.Format(/* … */);

    B41:
        Core.Streaming.FollowingEffectTrack.WarnOnce(/* … */);

    B42:
        return Result();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    private Transform ResolveBoneFollowTarget(FollowingEffectBehaviour behaviour)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B12;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B6:
        goto B26;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        if (x0 == 0) goto B30;
        Core.Streaming.StreamingLiveController.GetCharacterRoot(/* … */);
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B13:
        if (x20 == 0) goto B30;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B30;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B27;
        goto B18;

    B17:
        _ = UnityEngine.Transform.childCount;
        // cmp w24, w0
        if (ArmCondition.GE) goto B27;

    B18:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B28;

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B29;

    B25:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B26:
        Core.Streaming.FollowingEffectTrack.WarnOnce(/* … */);
        return Result();

    B27:
        if (w8 != 0) goto B24;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;

    B29:
        TailCall(Sekai.Core.Streaming.FollowingEffectTrack.ResolveBone);

    B30:
        UnresolvedCall();
    }

    private Transform ResolveFollowTarget(FollowingEffectBehaviour behaviour, Dictionary<string, Transform> decoCache, Dictionary<int, Transform> musicItemCache)
    {
        if (x1 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.GT) goto B5;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.Core.Streaming.FollowingEffectTrack.ResolveBoneFollowTarget);

    B5:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #4
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.Core.Streaming.FollowingEffectTrack.ResolveMusicItemFollowTarget);

    B8:
        return Result();

    B9:
        TailCall(Sekai.Core.Streaming.FollowingEffectTrack.ResolveObjectFollowTarget);

    B10:
        TailCall(Sekai.Core.Streaming.FollowingEffectTrack.ResolvePlayerFollowTarget);

    B11:
        UnresolvedCall();
    }

    private Transform ResolveMusicItemFollowTarget(FollowingEffectBehaviour behaviour, Dictionary<int, Transform> musicItemCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        Core.Streaming.FollowingEffectTrack.GetMusicItemRoot(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        Core.Streaming.FollowingEffectTrack.WarnOnce(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        Core.Streaming.FollowingEffectTrack.FindChildRecursive(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B6;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        Core.Streaming.FollowingEffectTrack.WarnOnce(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private Transform ResolveObjectFollowTarget(FollowingEffectBehaviour behaviour, Dictionary<string, Transform> decoCache)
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B32;
        // cmp x9, #0
        if (x21 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B9:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Object.name;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B11:
        System.String.Format(/* … */);
        System.String.Format(/* … */);
        goto B22;

    B12:
        Core.Streaming.FollowingEffectTrack.GetDecorationRoot(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B14:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x21 == 0) goto B32;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B20:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B21:
        System.String.Format(/* … */);
        System.String.Format(/* … */);

    B22:
        Core.Streaming.FollowingEffectTrack.WarnOnce(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B25:
        if (x0 == 0) goto B32;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        Core.Streaming.FollowingEffectTrack.FindChildRecursive(/* … */);

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;
        System.String.Format(/* … */);
        System.String.Format(/* … */);
        Core.Streaming.FollowingEffectTrack.WarnOnce(/* … */);
        goto B23;

    B32:
        UnresolvedCall();
    }

    private Transform ResolvePlayerFollowTarget()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        Core.Streaming.StreamingLiveController.GetPlayerViewpointTransform(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        Core.Streaming.FollowingEffectTrack.WarnOnce(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private void WarnOnce(string key, string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B4:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w0 == 0) goto B7;
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Debug.LogWarning);

    B7:
        return;

    B8:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogWarning);

    B9:
        UnresolvedCall();
    }

}
