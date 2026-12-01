// Sekai.LivePerformance.SekaiManaTrack
namespace Sekai.LivePerformance;

class SekaiManaTrack
{
    static SekaiManaTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public SekaiManaTrack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        System.Guid.NewGuid(/* … */);
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B3:
        UnresolvedCall();
        System.Guid.NewGuid(/* … */);
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B137;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        goto B155;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B155;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B137;
        UnresolvedCall();
        if (x0 == 0) goto B137;
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B155;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);

    B21:
        if (x23 == 0) goto B115;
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
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x23 == 0) goto B116;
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
        if (x0 == 0) goto B117;
        if (x8 == 0) goto B114;
        // cmp w12, w11
        if (ArmCondition.LO) goto B114;
        // cmp x10, x9
        if (ArmCondition.NE) goto B114;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        System.IO.Path.GetFileNameWithoutExtension(/* … */);
        UnresolvedCall();
        goto B21;

    B43:
        if (x24 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x23 != 0) goto B118;
        // cmp w25, #6
        if (ArmCondition.EQ) goto B54;
        if (w25 != 0) goto B113;

    B54:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B137;
        UnresolvedCall();
        if (w8 == 0) goto B58;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B59;
        goto B62;

    B58:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;

    B59:
        if (x8 == 0) goto B137;
        if (x0 == 0) goto B137;
        UnresolvedCall();
        if (x8 == 0) goto B137;
        if (x9 == 0) goto B137;

    B62:
        if (x21 == 0) goto B137;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B65;
        // cmp w11, w10
        if (ArmCondition.HS) goto B68;

    B65:
        if (w8 == 0) goto B154;

    B153:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B76;
        goto B70;

    B68:
        // cmp x9, x8
        if (w8 != 0) goto B153;

    B154:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B76;

    B70:
        if (x22 == 0) goto B137;
        if (x8 == 0) goto B76;
        if (x8 == 0) goto B76;
        if (x9 == 0) goto B76;
        if (w9 == 0) goto B121;
        goto B77;

    B76:

    B77:
        if (w8 == 0) goto B90;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B91;

    B79:
        if (x23 == 0) goto B137;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        if (x0 == 0) goto B137;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B95;
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x0 == 0) goto B137;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Guid.op_Inequality(/* … */);
        if (w0 == 0) goto B95;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x0 != 0) goto B109;
        goto B137;

    B90:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B79;

    B91:
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        LivePerformance.SekaiManaTrack.RemoveTrackFromBindDict(/* … */);
        if (x0 != 0) goto B109;
        goto B137;

    B95:
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        if (x0 == 0) goto B137;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B103;
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x0 == 0) goto B120;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B103:
        if (w8 != 0) goto B105;

    B104:
        UnresolvedCall();

    B105:
        LivePerformance.SekaiManaTrack.RemoveTrackFromBindDict(/* … */);
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        if (x0 == 0) goto B119;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B137;

    B109:
        UnresolvedCall();

    B155:
        if (w9 != 0) goto B157;
        UnresolvedCall();

    B157:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);

    B113:
        return Result();

    B114:
        UnresolvedCall();
        goto B139;

    B115:
        UnresolvedCall();
        goto B139;

    B116:
        UnresolvedCall();
        goto B139;

    B117:
        UnresolvedCall();
        goto B139;

    B118:
        UnresolvedCall();

    B119:
        UnresolvedCall();
        goto B139;

    B120:
        UnresolvedCall();
        goto B139;

    B121:
        UnresolvedCall();
        goto B124;
        goto B132;
        goto B124;

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B152;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B105;
        goto B104;

    B130:
        UnresolvedCall();
        UnresolvedCall();
        goto B139;
        UnresolvedCall();
        goto B152;

    B132:
        // cmp w1, #1
        if (ArmCondition.NE) goto B152;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B136;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B109;

    B137:
        UnresolvedCall();

    B138:
        UnresolvedCall();
        UnresolvedCall();

    B139:
        UnresolvedCall();
        goto B152;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;

    B147:
        // cmp w1, #1
        if (ArmCondition.NE) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B44;
        goto B51;

    B151:
        UnresolvedCall();

    B152:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.LivePerformance.SekaiManaTrack.UnbindMovieMaterial);
    }

    private static void RemoveTrackFromBindDict(SekaiManaTrack trackAsset)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B61;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B61;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B85:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B59;
        System.Guid.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B60;
        UnresolvedCall();
        goto B10;

    B30:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        if (x19 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B87:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B33;

    B43:
        UnresolvedCall();
        goto B63;
        goto B46;
        goto B46;

    B46:
        // cmp w23, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnityEngine.Debug.LogError(/* … */);
        goto B33;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B81;

    B52:
        // cmp w21, #9
        if (ArmCondition.EQ) goto B54;
        if (w21 != 0) goto B58;

    B54:
        UnresolvedCall();
        if (w0 == 0) goto B57;
        // cmp w2, #1
        if (ArmCondition.LT) goto B58;
        System.Array.Clear(/* … */);
        goto B58;

    B57:

    B58:
        return;

    B59:
        UnresolvedCall();
        goto B63;

    B60:
        UnresolvedCall();
        goto B63;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();

    B63:
        goto B66;
        goto B78;
        goto B78;

    B66:
        UnresolvedCall();
        goto B79;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B78;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B31;
        goto B81;

    B77:
        UnresolvedCall();
        goto B83;

    B78:

    B79:
        // cmp w23, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B52;

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RequestSeekReset()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.LivePerformance.SekaiManaMixerBehaviour.RequestSeekReset);

    B2:
        return;
    }

    public void SetResolver(IManaResolver resolver)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B51;
        if (x9 == 0) goto B66;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B5;

    B66:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B46;

    B68:
        CallIndirect(x9);
        if (x0 == 0) goto B46;

    B10:
        goto B12;

    B11:
        if (x20 == 0) goto B46;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B29;
        // cmp w12, w11
        if (ArmCondition.HS) goto B31;

    B29:
        if (w8 != 0) goto B33;
        goto B32;

    B31:
        // cmp x10, x9
        if (w8 != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B49;
        LivePerformance.SekaiManaClip.SetResolver(/* … */);
        goto B11;

    B36:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B52;
        return;

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetUpManaMaterial()
    {
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B4:
        if (x0 == 0) goto B7;
        LivePerformance.SekaiManaMixerBehaviour.SetUpManaMaterial(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B4;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void UnbindMovieMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        LivePerformance.SekaiManaTrack.RemoveTrackFromBindDict(/* … */);
        if (x19 == 0) goto B10;

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        LivePerformance.SekaiManaTrack.RemoveTrackFromBindDict(/* … */);
        if (x19 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:
        TailJumpIndirect(x2);
    }

    private IManaResolver get_Resolver()
    {
        return Result();
    }

    private void set_Resolver(IManaResolver value)
    {
        TailCall(Unresolved);
    }

}
