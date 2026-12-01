// Sekai.Scripts.FixtureIdleAnimationController
namespace Sekai.Scripts;

class FixtureIdleAnimationController
{
    public FixtureIdleAnimationController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BindAnimator(FixtureIdleAnimation fixtureIdleAnimation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B55;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;

    B6:
        if (x19 == 0) goto B59;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B79;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B11;

    B79:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B56;

    B81:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B16:
        goto B18;

    B17:
        if (x22 == 0) goto B56;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x22 == 0) goto B57;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B17;
        // cmp w9, w11
        if (ArmCondition.LO) goto B35;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B43;

    B35:
        // cmp w9, w11
        if (ArmCondition.LO) goto B17;

    B36:
        // cmp x8, x10
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x21 == 0) goto B60;
        if (x0 == 0) goto B61;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        goto B17;

    B43:
        if (x0 == 0) goto B58;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        // cmp w9, w11
        if (ArmCondition.LO) goto B17;
        goto B36;

    B46:
        if (x20 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x19 != 0) goto B63;

    B55:
        return;

    B56:
        UnresolvedCall();
        goto B62;

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindFixtureCharacter(FixtureIdleAnimation fixtureIdleAnimation)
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
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        goto B62;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;

    B97:
        if (x22 == 0) goto B68;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        CallIndirect(x9);
        if (x0 == 0) goto B68;
        if (x9 == 0) goto B99;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B101;
        if (ArmCondition.NE) goto B11;

    B99:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B63;

    B101:
        CallIndirect(x9);
        if (x0 == 0) goto B63;

    B16:
        goto B18;

    B17:
        if (x22 == 0) goto B63;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if (x22 == 0) goto B64;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x9);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = UnityEngine.Playables.PlayableBinding.outputTargetType;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x22 == 0) goto B65;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = UnityEngine.Playables.PlayableBinding.outputTargetType;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x22 == 0) goto B66;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        goto B17;

    B53:
        if (x20 == 0) goto B61;

    B54:
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);

    B61:
        if (x19 != 0) goto B69;

    B62:
        return;

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;

    B102:
        // cmp w1, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B54;
        goto B61;

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private HashSet<string> CollectSeBundle()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B4:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B145;

    B141:
        UnresolvedCall();
        goto B145;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B10:
        if (x0 == 0) goto B114;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B114;
        if (x9 == 0) goto B143;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B147;
        if (ArmCondition.NE) goto B14;

    B143:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B26;
        goto B108;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B18:
        if (w8 == 0) goto B141;

    B145:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B146;
        UnresolvedCall();

    B146:
        CP.LogUtility.LogError(/* … */);
        goto B138;

    B147:
        CallIndirect(x9);
        if (x0 == 0) goto B108;

    B26:
        goto B28;

    B27:
        if (x20 == 0) goto B108;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B129;
        if (x20 == 0) goto B109;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x0 == 0) goto B110;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B111;
        if (x9 == 0) goto B149;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B149:
        UnresolvedCall();
        goto B150;

    B49:

    B150:
        CallIndirect(x9);
        if (x0 != 0) goto B53;

    B51:
        UnresolvedCall();
        goto B113;

    B52:
        if (x20 == 0) goto B51;

    B53:
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if (x20 == 0) goto B92;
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
        if (x0 == 0) goto B91;
        if (x8 == 0) goto B70;
        // cmp w12, w11
        if (ArmCondition.HS) goto B72;

    B70:
        if (w8 != 0) goto B74;
        goto B73;

    B72:
        // cmp x10, x9
        if (w8 != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B52;
        if (x20 == 0) goto B93;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (x19 == 0) goto B94;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B52;

    B79:
        if (x21 == 0) goto B87;

    B80:
        if (x9 == 0) goto B84;

    B82:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B82;

    B84:
        UnresolvedCall();
        goto B86;

    B85:

    B86:
        CallIndirect(x8);

    B87:
        if (x20 != 0) goto B112;
        // cmp w26, #3
        if (ArmCondition.EQ) goto B27;
        if (w26 == 0) goto B27;
        goto B129;

    B91:
        UnresolvedCall();
        goto B113;

    B92:
        UnresolvedCall();
        goto B113;

    B93:
        UnresolvedCall();
        goto B113;

    B94:
        UnresolvedCall();
        goto B113;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;
        goto B105;

    B105:
        // cmp w1, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B80;
        goto B87;

    B108:
        UnresolvedCall();
        goto B113;

    B109:
        UnresolvedCall();
        goto B113;

    B110:
        UnresolvedCall();
        goto B113;

    B111:
        UnresolvedCall();
        goto B113;

    B112:
        UnresolvedCall();

    B113:

    B114:
        UnresolvedCall();

    B115:
        UnresolvedCall();

    B116:
        goto B127;
        goto B123;
        goto B126;
        goto B126;
        goto B126;
        goto B126;
        goto B126;

    B123:
        goto B116;
        goto B126;
        goto B126;

    B126:

    B127:
        // cmp w20, #1
        if (ArmCondition.NE) goto B140;
        UnresolvedCall();
        UnresolvedCall();

    B129:
        if (x20 == 0) goto B137;
        if (x9 == 0) goto B134;

    B132:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B135;
        if (ArmCondition.NE) goto B132;

    B134:
        UnresolvedCall();
        goto B136;

    B135:

    B136:
        CallIndirect(x8);

    B137:
        if (x0 != 0) goto B139;

    B138:
        return Result();

    B139:
        UnresolvedCall();

    B140:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsAnimation()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Playables.PlayableDirector.extrapolationMode;
        // cmp w0, #2
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private void LoadSoundData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Scripts.FixtureIdleAnimationController.CollectSeBundle(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B20;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.LoadSoundBundle(/* … */);
        goto B5;

    B15:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B17;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.UnloadSoundBundle(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Play()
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
        TailCall(UnityEngine.Playables.PlayableDirector.Play);

    B8:
        UnresolvedCall();
    }

    public void SetPlayableDirector(PlayableDirector playableDirector)
    {
        TailCall(Unresolved);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B16;

    B5:
        if (w8 == 0) goto B17;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B23;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (x21 == 0) goto B23;

    B15:
        TailJumpIndirect(x4);

    B16:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B18:
        UnresolvedCall();
        TailCall(Sekai.Scripts.FixtureIdleAnimationController.LoadSoundData);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B20:
        if (w8 == 0) goto B13;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B23:
        UnresolvedCall();
    }

    public void Stop()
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
        TailCall(UnityEngine.Playables.PlayableDirector.Stop);

    B8:
        UnresolvedCall();
    }

}
