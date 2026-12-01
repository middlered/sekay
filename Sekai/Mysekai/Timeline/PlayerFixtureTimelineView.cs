// Sekai.Mysekai.Timeline.PlayerFixtureTimelineView
namespace Sekai.Mysekai.Timeline;

class PlayerFixtureTimelineView
{
    public PlayerFixtureTimelineView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void BindComponent(PlayableDirector playableDirector)
    {
        TailCall(Unresolved);
    }

    private void BindEffects()
    {
        // Generated implementations: 9, 1388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B97;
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

    B97:
        if (x0 == 0) goto B150;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B150;
        // cmp w10, w9
        if (ArmCondition.LO) goto B186;
        // cmp x8, x1
        if (ArmCondition.NE) goto B186;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B224;
        if (x1 != 0) goto B227;
        goto B225;

    B224:
        UnresolvedCall();
        if (x1 != 0) goto B227;

    B225:
        if (w9 != 0) goto B226;
        UnresolvedCall();

    B226:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B227:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B229;
        if (x1 != 0) goto B232;
        goto B230;

    B229:
        UnresolvedCall();
        if (x1 != 0) goto B232;

    B230:
        if (w9 != 0) goto B231;
        UnresolvedCall();

    B231:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B232:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B150;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B150;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B150;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B99;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B100;

    B99:

    B100:
        CallIndirect(x8);
        if (x0 == 0) goto B67;
        goto B103;

    B102:
        if (x22 == 0) goto B67;

    B103:
        if (x9 == 0) goto B107;

    B105:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B108;
        if (ArmCondition.NE) goto B105;

    B107:
        UnresolvedCall();
        goto B109;

    B108:

    B109:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B124;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B68;
        if (x9 == 0) goto B115;

    B113:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B116;
        if (ArmCondition.NE) goto B113;

    B115:
        UnresolvedCall();
        goto B117;

    B116:

    B117:
        CallIndirect(x8);
        if (x22 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B102;
        if (x23 == 0) goto B178;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B102;
        if (x22 == 0) goto B181;
        _ = UnityEngine.Component.gameObject;
        if (x24 == 0) goto B182;
        UnityEngine.Playables.PlayableDirector.SetReferenceValue(/* … */);
        goto B102;

    B124:
        if (x22 == 0) goto B132;

    B125:
        if (x9 == 0) goto B129;

    B127:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B130;
        if (ArmCondition.NE) goto B127;

    B129:
        UnresolvedCall();
        goto B131;

    B130:

    B131:
        CallIndirect(x8);

    B132:
        if (x21 != 0) goto B187;
        // cmp w19, #6
        if (ArmCondition.EQ) goto B2;
        if (w19 != 0) goto B64;

    B2:
        if (x0 == 0) goto B150;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B150;
        // cmp w10, w9
        if (ArmCondition.LO) goto B186;
        // cmp x8, x1
        if (ArmCondition.NE) goto B186;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B146;
        if (x22 == 0) goto B147;

    B140:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B150;

    B233:
        if (x9 == 0) goto B234;

    B143:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B236;
        if (ArmCondition.NE) goto B143;

    B234:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B30;
        goto B175;

    B146:
        UnresolvedCall();
        if (x22 != 0) goto B140;

    B147:
        if (w9 != 0) goto B149;
        UnresolvedCall();

    B149:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B233;

    B150:
        UnresolvedCall();

    B236:
        CallIndirect(x9);
        if (x0 == 0) goto B175;

    B30:
        goto B32;

    B31:
        if (x21 == 0) goto B175;

    B32:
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
        if ((w0 & (1UL << 0)) == 0) goto B55;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B176;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B152;

    B45:

    B152:
        CallIndirect(x8);
        if (x22 == 0) goto B177;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;
        if (x23 == 0) goto B180;
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B179;
        if (x8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B167;

    B159:
        if (x24 == 0) goto B65;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B162;
        UnresolvedCall();

    B162:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B168;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B66;
        if (x8 != 0) goto B170;
        // cmp w19, w8
        if (ArmCondition.LT) goto B159;
        goto B168;

    B167:

    B168:
        if (w8 != 0) goto B172;

    B169:
        UnresolvedCall();
        goto B172;

    B170:
        if (w8 == 0) goto B70;
        if (w8 == 0) goto B169;

    B172:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x8 == 0) goto B184;
        if (x22 == 0) goto B183;
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B185;
        UnityEngine.Playables.PlayableDirector.SetReferenceValue(/* … */);
        goto B31;

    B55:
        if (x20 == 0) goto B63;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);

    B63:
        if (x19 != 0) goto B74;

    B64:
        return;

    B65:
        UnresolvedCall();
        goto B71;

    B66:
        UnresolvedCall();
        goto B71;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();
        goto B71;

    B69:
        UnresolvedCall();
        goto B71;

    B175:
        UnresolvedCall();
        goto B71;

    B176:
        UnresolvedCall();
        goto B71;

    B177:
        UnresolvedCall();
        goto B71;

    B178:
        UnresolvedCall();
        goto B71;

    B179:
        UnresolvedCall();
        goto B71;

    B180:
        UnresolvedCall();
        goto B71;

    B181:
        UnresolvedCall();
        goto B71;

    B182:
        UnresolvedCall();
        goto B71;

    B183:
        UnresolvedCall();
        goto B71;

    B184:
        UnresolvedCall();
        goto B71;

    B185:
        UnresolvedCall();
        goto B71;

    B186:
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:

    B187:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B240;
        goto B237;
        goto B237;
        goto B240;
        goto B240;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B240;
        goto B240;
        goto B240;
        goto B240;
        goto B240;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B240;
        goto B240;
        goto B240;
        goto B240;
        goto B237;
        goto B240;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B240;
        goto B237;
        goto B237;
        goto B237;

    B237:
        // cmp w1, #1
        if (ArmCondition.NE) goto B239;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B56;
        goto B63;

    B239:
        UnresolvedCall();
        goto B222;
        goto B240;
        goto B240;
        goto B240;

    B240:
        // cmp w1, #1
        if (ArmCondition.NE) goto B242;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B125;
        goto B132;

    B242:
        UnresolvedCall();

    B222:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindFixture(IFixtureTimelineView fixtureTimelineView)
    {
        // Generated implementations: 2, 264 bytes total.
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
        if (x0 == 0) goto B32;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B9;

    B6:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B30;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B12:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (w9 == 0) goto B35;
        if (x21 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x21 != 0) goto B39;

    B36:
        if (w10 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x19 == 0) goto B32;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B32;

    B29:
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B30:
        return;

    B31:
        CallIndirect(x8);
        if (x20 != 0) goto B29;

    B32:
        UnresolvedCall();
    }

    public void BindPlayer(ITimelinePlayerView playerAvatarPresenter)
    {
        // Generated implementations: 2, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B34;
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

    B34:
        if (x0 == 0) goto B93;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B93;
        CallIndirect(x9);
        if (w8 == 0) goto B8;
        if (x22 == 0) goto B9;

    B6:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B39;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B12:
        if (x0 == 0) goto B93;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B93;
        CallIndirect(x9);
        if (w9 == 0) goto B107;
        if (x21 != 0) goto B111;
        goto B108;

    B107:
        UnresolvedCall();
        if (x21 != 0) goto B111;

    B108:
        if (w10 != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B111:
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x19 == 0) goto B93;
        if (x9 == 0) goto B36;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B26;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B29;
        goto B93;

    B38:
        CallIndirect(x8);
        if (x21 == 0) goto B93;

    B29:
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B39:
        if (x0 == 0) goto B93;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B42;
        // cmp w11, w10
        if (ArmCondition.HS) goto B45;

    B42:
        if (w8 == 0) goto B46;

    B43:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B47;
        goto B30;

    B45:
        // cmp x9, x8
        if (w8 != 0) goto B43;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B47:
        if (x21 == 0) goto B93;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B93;
        if (x9 == 0) goto B113;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B113:
        UnresolvedCall();
        goto B114;

    B54:

    B114:
        CallIndirect(x9);

    B56:
        if (x21 == 0) goto B89;
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (x21 == 0) goto B90;
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);
        if (x19 == 0) goto B32;
        if (x9 == 0) goto B76;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;

    B76:
        UnresolvedCall();
        goto B78;

    B77:

    B78:
        CallIndirect(x8);
        if (x22 == 0) goto B91;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        goto B56;

    B80:
        if (x20 == 0) goto B88;

    B81:
        if (x9 == 0) goto B85;

    B83:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B83;

    B85:
        UnresolvedCall();
        goto B87;

    B86:

    B87:
        CallIndirect(x8);

    B88:
        if (x19 != 0) goto B94;

    B30:
        return;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();
        goto B92;

    B32:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;
        goto B115;

    B115:
        // cmp w1, #1
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B81;
        goto B88;

    B117:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CanExitFixtureTimeline(float startTime, float endTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Playables.PlayableDirector.state;
        if (w0 == 0) goto B4;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public void ChangeLoopFlag(bool state)
    {
        // Generated implementations: 2, 356 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B3;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B44;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B49;
        // cmp w11, w10
        if (ArmCondition.HS) goto B52;

    B49:
        if (w8 == 0) goto B53;

    B50:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B54;

    B52:
        // cmp x9, x8
        if (w8 != 0) goto B50;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B54:
        if (x20 == 0) goto B44;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B21;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B21:
        if (x20 == 0) goto B44;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        if (x1 != 0) goto B63;
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        if (x20 == 0) goto B42;
        // cmp w10, w9
        if (ArmCondition.LO) goto B60;
        // cmp x8, x1
        if (ArmCondition.NE) goto B60;
        if (w8 != 0) goto B58;

    B36:
        UnresolvedCall();

    B58:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B3:
        return;

    B38:
        _ = UnityEngine.Component.gameObject;
        if (w21 != 0) goto B44;
        Mysekai.Timeline.LoopFlagClip.IsLoopStarted(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w21 == 0) goto B41;
        Mysekai.Timeline.LoopFlagClip.SkipLoop(/* … */);
        return;

    B35:
        if (w8 != 0) goto B58;
        goto B36;

    B41:
        Mysekai.Timeline.LoopFlagClip.SetSkipLoopFlag(/* … */);
        return;

    B42:
        if (w8 != 0) goto B58;
        goto B36;

    B44:
        UnresolvedCall();

    B60:
        UnresolvedCall();
    }

    public List<string> CollectSeBundle()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B118;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B12:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B14:
        if (x20 == 0) goto B118;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B118;
        if (x9 == 0) goto B146;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B148;
        if (ArmCondition.NE) goto B18;

    B146:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B30;
        goto B112;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B22:
        if (w8 == 0) goto B10;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        goto B142;

    B148:
        CallIndirect(x9);
        if (x0 == 0) goto B112;

    B30:
        goto B32;

    B31:
        if (x20 == 0) goto B112;

    B32:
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
        if ((w0 & (1UL << 0)) == 0) goto B133;
        if (x20 == 0) goto B113;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if (x0 == 0) goto B114;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B115;
        if (x9 == 0) goto B150;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B150:
        UnresolvedCall();
        goto B151;

    B53:

    B151:
        CallIndirect(x9);
        if (x0 != 0) goto B57;

    B55:
        UnresolvedCall();
        goto B117;

    B56:
        if (x20 == 0) goto B55;

    B57:
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if (x20 == 0) goto B96;
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);
        if (x0 == 0) goto B95;
        if (x8 == 0) goto B74;
        // cmp w12, w11
        if (ArmCondition.HS) goto B76;

    B74:
        if (w8 != 0) goto B78;
        goto B77;

    B76:
        // cmp x10, x9
        if (w8 != 0) goto B78;

    B77:
        UnresolvedCall();

    B78:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B56;
        if (x20 == 0) goto B97;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;
        if (x19 == 0) goto B98;
        UnresolvedCall();
        goto B56;

    B83:
        if (x21 == 0) goto B91;

    B84:
        if (x9 == 0) goto B88;

    B86:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B86;

    B88:
        UnresolvedCall();
        goto B90;

    B89:

    B90:
        CallIndirect(x8);

    B91:
        if (x20 != 0) goto B116;
        // cmp w26, #3
        if (ArmCondition.EQ) goto B31;
        if (w26 == 0) goto B31;
        goto B133;

    B95:
        UnresolvedCall();
        goto B117;

    B96:
        UnresolvedCall();
        goto B117;

    B97:
        UnresolvedCall();
        goto B117;

    B98:
        UnresolvedCall();
        goto B117;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B84;
        goto B91;

    B112:
        UnresolvedCall();
        goto B117;

    B113:
        UnresolvedCall();
        goto B117;

    B114:
        UnresolvedCall();
        goto B117;

    B115:
        UnresolvedCall();
        goto B117;

    B116:
        UnresolvedCall();

    B117:

    B118:
        UnresolvedCall();

    B119:
        UnresolvedCall();

    B120:
        goto B131;
        goto B127;
        goto B130;
        goto B130;
        goto B130;
        goto B130;
        goto B130;

    B127:
        goto B120;
        goto B130;
        goto B130;

    B130:

    B131:
        // cmp w20, #1
        if (ArmCondition.NE) goto B144;
        UnresolvedCall();
        UnresolvedCall();

    B133:
        if (x20 == 0) goto B141;
        if (x9 == 0) goto B138;

    B136:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B139;
        if (ArmCondition.NE) goto B136;

    B138:
        UnresolvedCall();
        goto B140;

    B139:

    B140:
        CallIndirect(x8);

    B141:
        if (x0 != 0) goto B143;

    B142:
        return Result();

    B143:
        UnresolvedCall();

    B144:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B6:
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B7:
        return;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B13;
        TailCall(UnityEngine.Object.Destroy);

    B13:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public bool IsLoopStarted()
    {
        // Generated implementations: 2, 356 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if (w8 == 0) goto B39;

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        goto B29;

    B38:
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
        if (w8 != 0) goto B36;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B2:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B41;
        // cmp w11, w10
        if (ArmCondition.HS) goto B44;

    B41:
        if (w8 == 0) goto B45;

    B42:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        goto B46;

    B44:
        // cmp x9, x8
        if (w8 != 0) goto B42;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B46:
        if (x20 == 0) goto B33;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B50;
        goto B9;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B50;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B29:
        return Result();

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B16:
        if (x20 == 0) goto B33;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x1 != 0) goto B56;
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B56:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B33;
        // cmp w10, w9
        if (ArmCondition.LO) goto B31;
        // cmp x8, x1
        if (ArmCondition.NE) goto B31;
        Mysekai.Timeline.LoopFlagClip.IsLoopStarted(/* … */);
        return Result();

    B31:
        UnresolvedCall();

    B32:
        _ = UnityEngine.Component.gameObject;

    B33:
        UnresolvedCall();
    }

    public void MoveToLoopStart()
    {
        // Generated implementations: 1, 132 bytes total.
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
        if (x0 == 0) goto B60;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B60;
        // cmp w10, w9
        if (ArmCondition.LO) goto B61;
        // cmp x8, x1
        if (ArmCondition.NE) goto B61;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B56;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;

    B16:
        if (x20 == 0) goto B60;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B76;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B20;

    B76:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B25;
        goto B57;

    B78:
        CallIndirect(x9);
        if (x0 == 0) goto B57;

    B25:
        goto B27;

    B26:
        if (x20 == 0) goto B57;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B58;
        if (x9 == 0) goto B26;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;
        _ = UnityEngine.Timeline.TimelineClip.end;
        if (x20 == 0) goto B62;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        goto B26;

    B47:
        if (x20 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x19 != 0) goto B64;

    B56:
        return;

    B57:
        UnresolvedCall();
        goto B63;

    B58:
        UnresolvedCall();
        goto B63;

    B59:
        UnresolvedCall();
        goto B63;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:

    B64:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B48;
        goto B55;

    B74:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        return;
    }

    public void PlayForPlayer(float timeoutTime, bool startedFixtureTimelineOccured = false, CancellationToken ct)
    {
        _ = UnityEngine.Time.time;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Playables.PlayableDirector.set_extrapolationMode(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Playables.PlayableDirector.Resume(/* … */);
        if (w20 == 0) goto B6;
        TailCall(Sekai.Mysekai.Timeline.PlayerFixtureTimelineView.MoveToLoopStart);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Start()
    {
        Mysekai.Timeline.PlayerFixtureTimelineView.BindEffects(/* … */);
        Mysekai.Timeline.FixtureTimelineTrackOffsetSanitizer.Sanitize(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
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

    private void Update()
    {
        _ = UnityEngine.Time.deltaTime;
        return;
    }

    public void UpdateEffectData()
    {
        return;
    }

    public void UpdateEffectDataList(List<TimelineEffectData> dataList)
    {
        TailCall(Unresolved);
    }

    public void UpdateParticleEffectDataList(List<LoopParticleTimelineEffectData> dataList)
    {
        TailCall(Unresolved);
    }

    public UniTask<bool> WaitPlayEndForPlayer(CancellationToken ct)
    {
        // Async MoveNext: 1368 bytes, 78 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Exception..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Playables.PlayableDirector.Pause x1
        // Generated implementations: 3, 1748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
