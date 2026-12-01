// Sekai.LivePerformance.ScreenChangeEffectTrack
namespace Sekai.LivePerformance;

class ScreenChangeEffectTrack
{
    public ScreenChangeEffectTrack()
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

    public ScreenChangeEffectInstanceData CreateAndGetEffectInstanceData(GameObject effectPrefab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (x19 == 0) goto B16;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x21 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Object.set_hideFlags(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B16;
        LivePerformance.ScreenChangeEffectInstanceData.SetInstance(/* … */);
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x20 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:

    B15:
        return Result();

    B16:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        LivePerformance.ScreenChangeEffectTrack.DestroyAllEffects(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B69;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        goto B92;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B92;

    B9:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B92;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x0 == 0) goto B69;
        UnresolvedCall();
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B64;
        goto B22;

    B21:
        if (x20 == 0) goto B64;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if (x20 == 0) goto B66;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B65;
        if (x8 == 0) goto B39;
        // cmp w12, w11
        if (ArmCondition.HS) goto B41;

    B39:
        if (w8 != 0) goto B43;
        goto B42;

    B41:
        // cmp x10, x9
        if (w8 != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x20 == 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        LivePerformance.ScreenChangeEffectTrack.CreateAndGetEffectInstanceData(/* … */);
        UnresolvedCall();
        LivePerformance.ScreenChangeEffectClip.SetClipDisplayName(/* … */);
        goto B21;

    B49:
        if (x19 == 0) goto B57;

    B50:
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);

    B57:
        if (x0 != 0) goto B70;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B92;
        if (w20 != 0) goto B63;

    B92:
        if (w9 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);

    B63:
        return Result();

    B64:
        UnresolvedCall();
        goto B68;

    B65:
        UnresolvedCall();
        goto B68;

    B66:
        UnresolvedCall();
        goto B68;

    B67:
        UnresolvedCall();

    B68:

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;
        goto B84;

    B84:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B50;
        goto B57;

    B88:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DestroyAllEffects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B4;
        LivePerformance.ScreenChangeEffectInstanceData.DestroyInstance(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
