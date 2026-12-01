// Sekai.Core.VirtualLive.MusicVideoManager
namespace Sekai.Core.VirtualLive;

class MusicVideoManager
{
    static MusicVideoManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnresolvedCall();
        System.Array.AsReadOnly<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public MusicVideoManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void BindClipObjects(List<PlayableDirector> playableDirectors)
    {
        // Generated implementations: 4, 584 bytes total.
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
        if (x20 == 0) goto B366;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B356;
        if ((w9 & (1UL << 0)) != 0) goto B397;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B397:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B360;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B359;
        // cmp w11, w10
        if (ArmCondition.LO) goto B359;
        // cmp x9, x8
        if (ArmCondition.NE) goto B359;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B17;
        if (x23 != 0) goto B398;
        goto B18;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B398;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B398:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B361;
        if (x9 == 0) goto B399;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B399:
        UnresolvedCall();
        goto B400;

    B27:

    B400:
        CallIndirect(x9);
        if (x0 != 0) goto B31;

    B29:
        UnresolvedCall();
        goto B365;

    B30:
        if (x22 == 0) goto B29;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B146;
        if (x22 == 0) goto B312;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        if (x0 == 0) goto B310;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B49;
        if (x23 != 0) goto B401;
        goto B50;

    B49:
        UnresolvedCall();
        if (x23 != 0) goto B401;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B401:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B311;
        if (x9 == 0) goto B402;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B402:
        UnresolvedCall();
        goto B403;

    B59:

    B403:
        CallIndirect(x9);

    B61:
        if (x22 == 0) goto B115;
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B68;

    B67:

    B68:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B102;
        if (x22 == 0) goto B117;
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        goto B76;

    B75:

    B76:
        CallIndirect(x8);
        if (x0 == 0) goto B119;
        if (x8 == 0) goto B114;
        // cmp w12, w11
        if (ArmCondition.LO) goto B114;
        // cmp x10, x9
        if (ArmCondition.NE) goto B114;
        if (x22 == 0) goto B118;
        if (x0 == 0) goto B116;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (x0 == 0) goto B121;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B86;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B97;

    B86:
        if (w8 != 0) goto B99;
        goto B98;

    B88:
        if (x0 == 0) goto B122;
        CallIndirect(x9);
        if (x0 == 0) goto B120;
        if (x9 == 0) goto B405;

    B92:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B95;
        if (ArmCondition.NE) goto B92;

    B405:
        UnresolvedCall();
        goto B406;

    B95:

    B406:
        CallIndirect(x9);
        LivePerformance.EffectBehaviour.SetParent(/* … */);
        goto B61;

    B97:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B99;

    B98:
        UnresolvedCall();

    B99:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (x23 == 0) goto B123;
        LivePerformance.EffectBehaviour.SetParent(/* … */);
        goto B61;

    B102:
        if (x22 == 0) goto B110;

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

    B110:
        if (x0 != 0) goto B313;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B30;
        if (w23 == 0) goto B30;
        goto B147;

    B114:
        UnresolvedCall();
        goto B365;

    B115:
        UnresolvedCall();
        goto B365;

    B116:
        UnresolvedCall();
        goto B365;

    B117:
        UnresolvedCall();
        goto B365;

    B118:
        UnresolvedCall();
        goto B365;

    B119:
        UnresolvedCall();
        goto B365;

    B120:
        UnresolvedCall();
        goto B365;

    B121:
        UnresolvedCall();
        goto B365;

    B122:
        UnresolvedCall();
        goto B365;

    B123:
        UnresolvedCall();
        goto B365;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;
        goto B143;

    B143:
        // cmp w22, #1
        if (ArmCondition.NE) goto B321;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B103;
        goto B110;

    B146:

    B147:
        if (x22 == 0) goto B155;

    B148:
        if (x9 == 0) goto B152;

    B150:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B153;
        if (ArmCondition.NE) goto B150;

    B152:
        UnresolvedCall();
        goto B154;

    B153:

    B154:
        CallIndirect(x8);

    B155:
        if (x0 != 0) goto B362;
        // cmp w23, #0xd
        if (ArmCondition.EQ) goto B158;
        if (w23 != 0) goto B356;

    B158:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B161;
        if (x22 != 0) goto B407;
        goto B162;

    B161:
        UnresolvedCall();
        if (x22 != 0) goto B407;

    B162:
        if (w9 != 0) goto B164;
        UnresolvedCall();

    B164:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B407:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B363;
        if (x9 == 0) goto B408;

    B168:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B171;
        if (ArmCondition.NE) goto B168;

    B408:
        UnresolvedCall();
        goto B409;

    B171:

    B409:
        CallIndirect(x9);
        if (x0 != 0) goto B175;

    B173:
        UnresolvedCall();
        goto B365;

    B174:
        if (x21 == 0) goto B173;

    B175:
        if (x9 == 0) goto B179;

    B177:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B180;
        if (ArmCondition.NE) goto B177;

    B179:
        UnresolvedCall();
        goto B181;

    B180:

    B181:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B298;
        if (x21 == 0) goto B316;
        if (x9 == 0) goto B187;

    B185:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B188;
        if (ArmCondition.NE) goto B185;

    B187:
        UnresolvedCall();
        goto B189;

    B188:

    B189:
        CallIndirect(x8);
        if (x0 == 0) goto B314;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B193;
        if (x22 != 0) goto B410;
        goto B194;

    B193:
        UnresolvedCall();
        if (x22 != 0) goto B410;

    B194:
        if (w9 != 0) goto B196;
        UnresolvedCall();

    B196:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B410:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B315;
        if (x9 == 0) goto B411;

    B200:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B203;
        if (ArmCondition.NE) goto B200;

    B411:
        UnresolvedCall();
        goto B412;

    B203:

    B412:
        CallIndirect(x9);
        goto B207;

    B206:
        LivePerformance.MeshBehaviour.SetTarget(/* … */);

    B207:
        if (x21 == 0) goto B264;
        if (x9 == 0) goto B212;

    B210:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B213;
        if (ArmCondition.NE) goto B210;

    B212:
        UnresolvedCall();
        goto B214;

    B213:

    B214:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B251;
        if (x21 == 0) goto B266;
        if (x9 == 0) goto B220;

    B218:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B221;
        if (ArmCondition.NE) goto B218;

    B220:
        UnresolvedCall();
        goto B222;

    B221:

    B222:
        CallIndirect(x8);
        if (x0 == 0) goto B268;
        if (x8 == 0) goto B263;
        // cmp w12, w11
        if (ArmCondition.LO) goto B263;
        // cmp x10, x9
        if (ArmCondition.NE) goto B263;
        if (x21 == 0) goto B267;
        if (x0 == 0) goto B265;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B234;
        if (x0 == 0) goto B270;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B232;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B244;

    B232:
        if (w8 != 0) goto B246;
        goto B245;

    B234:
        if (x0 == 0) goto B271;
        CallIndirect(x9);
        if (x0 == 0) goto B269;
        if (x9 == 0) goto B414;

    B238:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B241;
        if (ArmCondition.NE) goto B238;

    B414:
        UnresolvedCall();
        goto B415;

    B241:

    B415:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B206;
        UnresolvedCall();
        goto B206;

    B244:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B246;

    B245:
        UnresolvedCall();

    B246:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B207;
        if (x22 == 0) goto B272;
        if ((w8 & (1UL << 0)) != 0) goto B250;
        UnresolvedCall();

    B250:
        LivePerformance.MeshBehaviour.SetTarget(/* … */);
        goto B207;

    B251:
        if (x21 == 0) goto B259;

    B252:
        if (x9 == 0) goto B256;

    B254:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B257;
        if (ArmCondition.NE) goto B254;

    B256:
        UnresolvedCall();
        goto B258;

    B257:

    B258:
        CallIndirect(x8);

    B259:
        if (x0 != 0) goto B317;
        // cmp w22, #0xf
        if (ArmCondition.EQ) goto B174;
        if (w22 == 0) goto B174;
        goto B299;

    B263:
        UnresolvedCall();
        goto B365;

    B264:
        UnresolvedCall();
        goto B365;

    B265:
        UnresolvedCall();
        goto B365;

    B266:
        UnresolvedCall();
        goto B365;

    B267:
        UnresolvedCall();
        goto B365;

    B268:
        UnresolvedCall();
        goto B365;

    B269:
        UnresolvedCall();
        goto B365;

    B270:
        UnresolvedCall();
        goto B365;

    B271:
        UnresolvedCall();
        goto B365;

    B272:
        UnresolvedCall();
        goto B365;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;
        goto B295;

    B295:
        // cmp w22, #1
        if (ArmCondition.NE) goto B319;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B252;
        goto B259;

    B298:

    B299:
        if (x21 == 0) goto B307;

    B300:
        if (x9 == 0) goto B304;

    B302:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B305;
        if (ArmCondition.NE) goto B302;

    B304:
        UnresolvedCall();
        goto B306;

    B305:

    B306:
        CallIndirect(x8);

    B307:
        if (x0 != 0) goto B364;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        goto B356;

    B310:
        UnresolvedCall();
        goto B365;

    B311:
        UnresolvedCall();
        goto B365;

    B312:
        UnresolvedCall();
        goto B365;

    B313:
        UnresolvedCall();
        goto B365;

    B314:
        UnresolvedCall();
        goto B365;

    B315:
        UnresolvedCall();
        goto B365;

    B316:
        UnresolvedCall();
        goto B365;

    B317:
        UnresolvedCall();
        goto B365;

    B319:
        UnresolvedCall();
        goto B349;

    B321:
        UnresolvedCall();
        goto B353;
        goto B348;
        goto B352;
        goto B348;
        goto B352;
        goto B348;
        goto B353;
        goto B348;
        goto B348;
        goto B348;
        goto B348;
        goto B348;
        goto B352;
        goto B352;
        goto B352;
        goto B352;
        goto B352;
        goto B348;
        goto B352;
        goto B348;
        goto B352;
        goto B348;
        goto B352;
        goto B348;
        goto B348;
        goto B352;
        goto B352;

    B348:

    B349:
        // cmp w22, #1
        if (ArmCondition.NE) goto B368;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B300;
        goto B307;

    B352:

    B353:
        // cmp w22, #1
        if (ArmCondition.NE) goto B370;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B148;
        goto B155;

    B356:

    B357:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B367;
        return;

    B359:
        UnresolvedCall();
        goto B365;

    B360:
        UnresolvedCall();
        goto B365;

    B361:
        UnresolvedCall();
        goto B365;

    B362:
        UnresolvedCall();
        goto B365;

    B363:
        UnresolvedCall();
        goto B365;

    B364:
        UnresolvedCall();

    B365:

    B366:
        UnresolvedCall();

    B367:
        UnresolvedCall();

    B368:
        UnresolvedCall();
        goto B393;

    B370:
        UnresolvedCall();
        goto B393;
        UnresolvedCall();
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;
        goto B392;

    B392:

    B393:
        // cmp w22, #1
        if (ArmCondition.NE) goto B396;
        UnresolvedCall();
        UnresolvedCall();
        goto B357;

    B396:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindObjects(List<PlayableDirector> playableDirectors, MusicVideoData musicVideoData, StageModelData stageModelData, VirtualLiveAddonSettings addonSettings, int[] character3dIds)
    {
        // Generated implementations: 1, 16 bytes total.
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

    B2:
        if (x0 == 0) goto B247;
        CallIndirect(x9);
        if (x0 == 0) goto B247;
        if (x9 == 0) goto B268;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B268:
        UnresolvedCall();
        goto B327;

    B9:

    B327:
        CallIndirect(x9);
        if (w8 != 0) goto B329;
        UnresolvedCall();

    B329:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B272;
        if (x25 == 0) goto B247;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B247;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B247;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B247;
        // cmp w8, #1
        if (ArmCondition.LT) goto B272;

    B18:
        if (x26 == 0) goto B247;
        _ = UnityEngine.Object.name;
        if (x27 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B18;

    B272:
        if (x20 == 0) goto B247;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        goto B25;

    B24:
        // cmp w8, w9
        if (ArmCondition.GE) goto B43;

    B25:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B251;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B247;
        UnityEngine.Transform.SetParent(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B251;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B247;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B251;
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B251;
        if (x0 == 0) goto B247;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B247;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B39:
        if (x26 == 0) goto B247;
        _ = UnityEngine.Object.name;
        if (x27 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B39;
        goto B24;

    B43:
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B247;
        CallIndirect(x9);
        if (x0 == 0) goto B247;
        if (x9 == 0) goto B282;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B283;
        if (ArmCondition.NE) goto B50;

    B282:
        UnresolvedCall();
        CallIndirect(x9);
        if (x23 != 0) goto B336;
        goto B247;

    B283:
        CallIndirect(x9);
        if (x23 == 0) goto B247;

    B336:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B247;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x23 != 0) goto B285;
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B285:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B143;
        if (x25 == 0) goto B243;
        if (x22 == 0) goto B245;

    B66:
        if (x8 == 0) goto B247;
        if (x9 == 0) goto B247;
        // cmp w8, w10
        if (ArmCondition.HS) goto B251;
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w4, w8
        if (ArmCondition.HS) goto B251;
        if (x8 == 0) goto B247;
        Core.VirtualLive.MusicVideoManager.GetCharacterKey(/* … */);
        if (x0 == 0) goto B247;
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.HS) goto B251;
        if (x0 == 0) goto B247;
        if (x9 == 0) goto B294;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B295;
        if (ArmCondition.NE) goto B77;

    B294:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B82;
        goto B247;

    B295:
        CallIndirect(x9);
        if (x0 == 0) goto B247;

    B82:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B247;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B247;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B247;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B247;
        if (x8 == 0) goto B247;
        if (x8 == 0) goto B247;
        if (x25 == 0) goto B247;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x25 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Core.CharacterModel.SetupShadowController(/* … */);
        if (x0 == 0) goto B247;
        CallIndirect(x9);
        if (x0 == 0) goto B247;
        if (x9 == 0) goto B297;

    B100:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B298;
        if (ArmCondition.NE) goto B100;

    B297:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B105;
        goto B247;

    B298:
        CallIndirect(x9);
        if (x0 == 0) goto B247;

    B105:
        _ = UnityEngine.Component.transform;
        if (x24 == 0) goto B247;
        Core.CharacterShadowController.SetTargetLight(/* … */);
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x25 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B251;

    B109:
        if (x8 == 0) goto B247;
        // cmp w9, w8
        if (ArmCondition.GE) goto B139;
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B251;
        if (x8 == 0) goto B247;
        // cmp w9, w10
        if (ArmCondition.HS) goto B251;
        if (x0 == 0) goto B247;
        CallIndirect(x9);
        if (x0 == 0) goto B247;
        if (x9 == 0) goto B300;

    B118:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B301;
        if (ArmCondition.NE) goto B118;

    B300:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B123;
        goto B247;

    B301:
        CallIndirect(x9);
        if (x0 == 0) goto B247;

    B123:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B247;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B247;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B247;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B247;
        if (x8 == 0) goto B247;
        if (x8 == 0) goto B247;
        if (x28 == 0) goto B247;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        UnityEngine.GameObject.SetActive(/* … */);
        Core.MusicItemModel.set_FormationId(/* … */);
        Core.MusicItemModel.Setup(/* … */);
        Core.MusicItemModel.SetUseNonDefaultShader(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x26 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, w10
        if (ArmCondition.LO) goto B109;
        goto B251;

    B139:
        UnresolvedCall();
        if (x8 == 0) goto B247;
        if (x0 == 0) goto B247;
        Core.VirtualLive.LockOnModule.CheckAndSwapTargetIfSameCharacter(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneControlTrackName(/* … */);
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w23, w0
        if (ArmCondition.LT) goto B66;

    B143:
        if (x0 == 0) goto B247;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B145:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B219;
        if ((w9 & (1UL << 0)) != 0) goto B306;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B150;
        goto B151;

    B306:
        if ((w9 & (1UL << 0)) != 0) goto B151;

    B150:
        UnresolvedCall();

    B151:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B239;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B238;
        // cmp w11, w10
        if (ArmCondition.LO) goto B238;
        // cmp x10, x9
        if (ArmCondition.NE) goto B238;
        CallIndirect(x9);
        if (x0 == 0) goto B240;
        if (x9 == 0) goto B308;

    B158:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B161;
        if (ArmCondition.NE) goto B158;

    B308:
        UnresolvedCall();
        goto B309;

    B161:

    B309:
        CallIndirect(x9);
        if (x0 == 0) goto B187;

    B163:
        if (x9 == 0) goto B167;

    B165:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B168;
        if (ArmCondition.NE) goto B165;

    B167:
        UnresolvedCall();
        goto B169;

    B168:

    B169:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B188;
        if (x22 == 0) goto B201;
        if (x9 == 0) goto B175;

    B173:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B176;
        if (ArmCondition.NE) goto B173;

    B175:
        UnresolvedCall();
        goto B177;

    B176:

    B177:
        CallIndirect(x9);
        if (w8 != 0) goto B179;
        UnresolvedCall();

    B179:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x23 == 0) goto B200;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B185;
        if (w8 != 0) goto B183;
        UnresolvedCall();

    B183:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x23 == 0) goto B202;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B186;

    B185:

    B186:
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x22 != 0) goto B163;

    B187:
        UnresolvedCall();
        goto B242;

    B188:
        if (x22 == 0) goto B196;

    B189:
        if (x9 == 0) goto B193;

    B191:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B194;
        if (ArmCondition.NE) goto B191;

    B193:
        UnresolvedCall();
        goto B195;

    B194:

    B195:
        CallIndirect(x8);

    B196:
        if (x21 != 0) goto B241;
        // cmp w23, #0xe
        if (ArmCondition.EQ) goto B145;
        if (w23 == 0) goto B145;
        goto B310;

    B200:
        UnresolvedCall();
        goto B242;

    B201:
        UnresolvedCall();
        goto B242;

    B202:
        UnresolvedCall();
        goto B242;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B216;

    B216:
        // cmp w21, #1
        if (ArmCondition.NE) goto B322;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B189;
        goto B196;

    B219:

    B310:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B265;

    B338:
        // cmp w23, #0x14
        if (ArmCondition.EQ) goto B223;
        if (w23 != 0) goto B237;

    B223:
        if (x0 == 0) goto B247;
        CallIndirect(x9);
        if (x0 == 0) goto B247;
        if (x9 == 0) goto B313;

    B227:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B317;
        if (ArmCondition.NE) goto B227;

    B313:
        UnresolvedCall();
        CallIndirect(x9);
        if (w8 != 0) goto B233;

    B232:
        UnresolvedCall();

    B233:
        Core.Setup3DUtility.SetupVirtualLiveUtility.MuteMVPerformTracks(/* … */);
        if (x0 == 0) goto B247;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B316;
        UnresolvedCall();

    B316:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B237:
        return;

    B317:
        CallIndirect(x9);
        if (w8 != 0) goto B233;
        goto B232;

    B238:
        UnresolvedCall();
        goto B242;

    B239:
        UnresolvedCall();
        goto B242;

    B240:
        UnresolvedCall();
        goto B242;

    B241:
        UnresolvedCall();

    B242:

    B243:
        if (x8 == 0) goto B247;
        UnresolvedCall();

    B245:
        if (x8 == 0) goto B247;
        if (x9 != 0) goto B320;

    B247:
        UnresolvedCall();

    B320:
        // cmp w8, w10
        if (ArmCondition.HS) goto B251;
        if (x0 == 0) goto B247;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B251:
        UnresolvedCall();

    B322:
        UnresolvedCall();
        goto B263;
        goto B323;
        goto B323;
        goto B323;
        goto B323;
        goto B323;
        goto B323;
        goto B323;
        goto B323;
        goto B323;

    B323:

    B263:
        // cmp w21, #1
        if (ArmCondition.NE) goto B266;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B338;

    B265:
        UnresolvedCall();

    B266:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetCharacterKey(MotionInfo motionInfo, MasterGameCharacter character, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w21, #1
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        _ = MasterGameCharacter.IsFigureMan;
        // cmp w0, #0
        System.String.Format(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public void Load()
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
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B109;
        if (x9 == 0) goto B133;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B134;
        if (ArmCondition.NE) goto B6;

    B133:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B109;

    B134:
        CallIndirect(x9);
        if (x0 == 0) goto B109;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B109;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B109;
        if (x9 == 0) goto B136;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B137;
        if (ArmCondition.NE) goto B16;

    B136:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B21;
        goto B109;

    B137:
        CallIndirect(x9);
        if (x0 == 0) goto B109;

    B21:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B138:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B139;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B139:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B140;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B140:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B110;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B111;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B22;

    B41:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B109;
        if (x9 == 0) goto B142;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B143;
        if (ArmCondition.NE) goto B46;

    B142:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B51;
        goto B109;

    B143:
        CallIndirect(x9);
        if (x0 == 0) goto B109;

    B51:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B109;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B109;
        if (x9 == 0) goto B145;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B146;
        if (ArmCondition.NE) goto B56;

    B145:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B61;
        goto B109;

    B146:
        CallIndirect(x9);
        if (x0 == 0) goto B109;

    B61:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B109;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B109;
        if (x9 == 0) goto B148;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B149;
        if (ArmCondition.NE) goto B66;

    B148:
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 != 0) goto B126;
        goto B109;

    B149:
        CallIndirect(x9);
        if (x20 == 0) goto B109;

    B126:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B109;
        if (x9 == 0) goto B151;

    B130:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B152;
        if (ArmCondition.NE) goto B130;

    B151:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B71;
        goto B109;

    B152:
        CallIndirect(x9);
        if (x0 == 0) goto B109;

    B71:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B109;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B109;
        if (x9 == 0) goto B154;

    B76:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B155;
        if (ArmCondition.NE) goto B76;

    B154:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B81;
        goto B109;

    B155:
        CallIndirect(x9);
        if (x0 == 0) goto B109;

    B81:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B109;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B109;
        CallIndirect(x9);
        if (x0 == 0) goto B109;
        if (x9 == 0) goto B157;

    B86:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B158;
        if (ArmCondition.NE) goto B86;

    B157:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B91;
        goto B109;

    B158:
        CallIndirect(x9);
        if (x0 == 0) goto B109;

    B91:
        if (w8 == 0) goto B94;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B95;
        goto B105;

    B94:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B105;

    B95:
        if (w8 != 0) goto B97;

    B96:
        UnresolvedCall();

    B97:
        if (x0 == 0) goto B109;
        _ = System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.Count;
        // cmp w21, w0
        if (ArmCondition.GE) goto B105;
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        if (x0 == 0) goto B109;
        System.Collections.ObjectModel.ReadOnlyCollection<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B109;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (w8 != 0) goto B97;
        goto B96;

    B105:
        if (x0 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B161;
        UnresolvedCall();

    B161:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        return;

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();
        goto B112;

    B111:
        UnresolvedCall();

    B112:
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;

    B162:
        // cmp w1, #1
        if (ArmCondition.NE) goto B165;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B42;
        UnresolvedCall();

    B165:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void MCBindObjects(List<PlayableDirector> playableDirectors, StageObject stageObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B193;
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

    B193:
        if (w8 != 0) goto B195;
        UnresolvedCall();

    B195:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B160;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B160;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x23 == 0) goto B160;
        _ = UnityEngine.Object.name;
        if (x24 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w27, w8
        if (ArmCondition.LT) goto B7;

    B10:
        if (x8 == 0) goto B36;
        goto B13;

    B12:
        if (x8 == 0) goto B160;

    B13:
        // cmp w9, w8
        if (ArmCondition.GE) goto B36;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B160;
        // cmp w9, w10
        if (ArmCondition.HS) goto B161;
        if (x0 == 0) goto B160;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B160;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B160;
        UnityEngine.Transform.SetParent(/* … */);
        if (x8 == 0) goto B160;
        // cmp w9, w10
        if (ArmCondition.HS) goto B161;
        if (x0 == 0) goto B160;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B160;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B160;
        // cmp w9, w10
        if (ArmCondition.HS) goto B161;
        if (x0 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B160;
        // cmp w9, w10
        if (ArmCondition.HS) goto B161;
        if (x0 == 0) goto B160;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B160;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B32:
        if (x23 == 0) goto B160;
        _ = UnityEngine.Object.name;
        if (x24 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w28, w8
        if (ArmCondition.LT) goto B32;
        goto B12;

    B36:
        if (x0 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B160;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B160;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B142;
        if ((w9 & (1UL << 0)) != 0) goto B182;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B182:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B163;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B162;
        // cmp w11, w10
        if (ArmCondition.LO) goto B162;
        // cmp x10, x9
        if (ArmCondition.NE) goto B162;
        CallIndirect(x9);
        if (x0 == 0) goto B164;
        if (x9 == 0) goto B184;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B184:
        UnresolvedCall();
        goto B185;

    B57:

    B185:
        CallIndirect(x9);
        if (x0 != 0) goto B63;

    B59:
        UnresolvedCall();
        goto B166;

    B60:

    B61:
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);

    B62:
        if (x22 == 0) goto B59;

    B63:
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if (x22 == 0) goto B113;
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        goto B77;

    B76:

    B77:
        CallIndirect(x9);
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x0 == 0) goto B112;
        System.String.IndexOf(/* … */);
        if ((w8 & (1UL << 31)) != 0) goto B89;
        if (w9 != 0) goto B83;
        UnresolvedCall();

    B83:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x23 == 0) goto B114;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        _ = UnityEngine.Playables.PlayableBinding.streamName;
        if (x23 == 0) goto B115;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B61;

    B89:
        if (w9 != 0) goto B91;
        UnresolvedCall();

    B91:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x0 == 0) goto B199;
        // cmp w11, w10
        if (ArmCondition.HS) goto B200;

    B199:
        if (w8 != 0) goto B97;
        goto B96;

    B200:
        // cmp x9, x8
        if (w8 != 0) goto B97;

    B96:
        UnresolvedCall();

    B97:
        UnityEngine.Object.op_Implicit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if (x22 == 0) goto B116;
        goto B62;

    B100:
        if (x22 == 0) goto B108;

    B101:
        if (x9 == 0) goto B105;

    B103:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B106;
        if (ArmCondition.NE) goto B103;

    B105:
        UnresolvedCall();
        goto B107;

    B106:

    B107:
        CallIndirect(x8);

    B108:
        if (x21 != 0) goto B165;
        // cmp w23, #0xa
        if (ArmCondition.EQ) goto B41;
        if (w23 == 0) goto B41;
        goto B143;

    B112:
        UnresolvedCall();
        goto B166;

    B113:
        UnresolvedCall();
        goto B166;

    B114:
        UnresolvedCall();
        goto B166;

    B115:
        UnresolvedCall();
        goto B166;

    B116:
        UnresolvedCall();
        goto B166;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;

    B139:
        // cmp w21, #1
        if (ArmCondition.NE) goto B167;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B101;
        goto B108;

    B142:

    B143:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B180;

    B202:
        // cmp w23, #0x11
        if (ArmCondition.EQ) goto B145;
        if (w23 != 0) goto B159;

    B145:
        if (x0 == 0) goto B160;
        CallIndirect(x9);
        if (x0 == 0) goto B160;
        if (x9 == 0) goto B187;

    B149:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B191;
        if (ArmCondition.NE) goto B149;

    B187:
        UnresolvedCall();
        CallIndirect(x9);
        if (w8 != 0) goto B155;

    B154:
        UnresolvedCall();

    B155:
        Core.Setup3DUtility.SetupVirtualLiveUtility.MuteMVPerformTracks(/* … */);
        if (x0 == 0) goto B160;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B190;
        UnresolvedCall();

    B190:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B159:
        return;

    B191:
        CallIndirect(x9);
        if (w8 != 0) goto B155;
        goto B154;

    B160:
        UnresolvedCall();

    B161:
        UnresolvedCall();

    B162:
        UnresolvedCall();
        goto B166;

    B163:
        UnresolvedCall();
        goto B166;

    B164:
        UnresolvedCall();
        goto B166;

    B165:
        UnresolvedCall();

    B166:

    B167:
        UnresolvedCall();
        goto B178;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B177;

    B177:

    B178:
        // cmp w21, #1
        if (ArmCondition.NE) goto B181;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B202;

    B180:
        UnresolvedCall();

    B181:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void MCMeshTrackCharacterMute(List<PlayableDirector> playableDirectors)
    {
        // Generated implementations: 2, 292 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B175;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B167;
        if ((w9 & (1UL << 0)) != 0) goto B196;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B196:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B171;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B170;
        // cmp w11, w10
        if (ArmCondition.LO) goto B170;
        // cmp x9, x8
        if (ArmCondition.NE) goto B170;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B17;
        if (x22 != 0) goto B197;
        goto B18;

    B17:
        UnresolvedCall();
        if (x22 != 0) goto B197;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B197:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B172;
        if (x9 == 0) goto B198;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B198:
        UnresolvedCall();
        goto B199;

    B27:

    B199:
        CallIndirect(x9);
        if (x0 != 0) goto B31;

    B29:
        UnresolvedCall();
        goto B174;

    B30:
        if (x21 == 0) goto B29;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B132;
        if (x21 == 0) goto B145;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        if (x0 == 0) goto B146;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B49;
        if (x23 != 0) goto B200;
        goto B50;

    B49:
        UnresolvedCall();
        if (x23 != 0) goto B200;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B200:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B144;
        if (x9 == 0) goto B201;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B201:
        UnresolvedCall();
        goto B202;

    B59:

    B202:
        CallIndirect(x9);
        if (x0 != 0) goto B64;

    B61:
        UnresolvedCall();
        goto B174;

    B62:

    B63:
        if (x22 == 0) goto B61;

    B64:
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B70;

    B69:

    B70:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B96;
        if (x22 == 0) goto B110;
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
        if (x0 == 0) goto B109;
        if (x8 == 0) goto B108;
        // cmp w12, w11
        if (ArmCondition.LO) goto B108;
        // cmp x10, x9
        if (ArmCondition.NE) goto B108;
        if (x22 == 0) goto B111;
        if (x0 == 0) goto B112;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;
        if (x0 == 0) goto B113;
        CallIndirect(x9);
        if (x0 == 0) goto B114;
        if (x9 == 0) goto B204;

    B89:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B89;

    B204:
        UnresolvedCall();
        goto B205;

    B92:

    B205:
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();

    B95:
        LivePerformance.MeshBehaviour.SetTarget(/* … */);
        goto B63;

    B96:
        if (x21 == 0) goto B104;

    B97:
        if (x9 == 0) goto B101;

    B99:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B102;
        if (ArmCondition.NE) goto B99;

    B101:
        UnresolvedCall();
        goto B103;

    B102:

    B103:
        CallIndirect(x8);

    B104:
        if (x0 != 0) goto B147;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B30;
        if (w22 == 0) goto B30;
        goto B133;

    B108:
        UnresolvedCall();
        goto B174;

    B109:
        UnresolvedCall();
        goto B174;

    B110:
        UnresolvedCall();
        goto B174;

    B111:
        UnresolvedCall();
        goto B174;

    B112:
        UnresolvedCall();
        goto B174;

    B113:
        UnresolvedCall();
        goto B174;

    B114:
        UnresolvedCall();
        goto B174;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;

    B129:
        // cmp w21, #1
        if (ArmCondition.NE) goto B149;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B97;
        goto B104;

    B132:

    B133:
        if (x21 == 0) goto B141;

    B134:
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
        if (x0 != 0) goto B173;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        goto B167;

    B144:
        UnresolvedCall();
        goto B174;

    B145:
        UnresolvedCall();
        goto B174;

    B146:
        UnresolvedCall();
        goto B174;

    B147:
        UnresolvedCall();
        goto B174;

    B149:
        UnresolvedCall();
        goto B164;
        goto B163;
        goto B163;
        goto B164;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;

    B163:

    B164:
        // cmp w21, #1
        if (ArmCondition.NE) goto B177;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B134;
        goto B141;

    B167:

    B168:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B176;
        return;

    B170:
        UnresolvedCall();
        goto B174;

    B171:
        UnresolvedCall();
        goto B174;

    B172:
        UnresolvedCall();
        goto B174;

    B173:
        UnresolvedCall();

    B174:

    B175:
        UnresolvedCall();

    B176:
        UnresolvedCall();
        UnresolvedCall();

    B177:
        UnresolvedCall();
        goto B192;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;

    B191:

    B192:
        // cmp w21, #1
        if (ArmCondition.NE) goto B195;
        UnresolvedCall();
        UnresolvedCall();
        goto B168;

    B195:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ReleaseClipObjects(List<PlayableDirector> playableDirectors)
    {
        // Generated implementations: 1, 148 bytes total.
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

    B2:
        if (x19 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B4:
        UnresolvedCall();

    B5:
        CallIndirect(x8);

    B6:
        if (x19 != 0) goto B73;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if ((w9 & (1UL << 0)) != 0) goto B96;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B96:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B71;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B70;
        // cmp w11, w10
        if (ArmCondition.LO) goto B70;
        // cmp x9, x8
        if (ArmCondition.NE) goto B70;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B20;
        if (x20 != 0) goto B97;
        goto B21;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B97;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B97:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B72;
        if (x9 == 0) goto B98;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B98:
        UnresolvedCall();
        goto B99;

    B30:

    B99:
        CallIndirect(x9);
        if (x0 == 0) goto B50;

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
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x19 == 0) goto B59;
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
        if (x0 == 0) goto B58;
        // cmp w11, w10
        if (ArmCondition.LO) goto B58;
        // cmp x9, x8
        if (ArmCondition.NE) goto B58;
        LivePerformance.EffectTrack.DestroyEffects(/* … */);
        if (x19 != 0) goto B32;

    B50:
        UnresolvedCall();
        goto B74;

    B51:
        if (x20 == 0) goto B6;

    B52:
        if (x9 == 0) goto B4;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;
        goto B4;

    B57:
        goto B5;

    B58:
        UnresolvedCall();
        goto B74;

    B59:
        UnresolvedCall();
        goto B74;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w20, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B52;
        goto B6;

    B67:

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B76;
        return;

    B70:
        UnresolvedCall();
        goto B74;

    B71:
        UnresolvedCall();
        goto B74;

    B72:
        UnresolvedCall();
        goto B74;

    B73:
        UnresolvedCall();

    B74:

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        goto B92;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:

    B92:
        // cmp w20, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        goto B68;

    B95:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 == 0) goto B8;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Transform.SetParent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void UnbindObjects(MusicVideoData musicVideoData, StageModelData stageModelData, int[] character3dIds)
    {
        // Generated implementations: 1, 16 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B12;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B12:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x22 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B16:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Object.name;
        if (x23 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B16;

    B19:
        goto B22;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B21:
        // cmp w8, #3
        if (ArmCondition.GE) goto B32;

    B22:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;
        goto B29;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B29:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B20;

    B31:
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B41;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 == 0) goto B122;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;
        goto B41;

    B122:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B39:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B41:
        if (x21 == 0) goto B31;
        if (w8 == 0) goto B124;
        if (x1 != 0) goto B126;
        goto B46;

    B124:
        UnresolvedCall();
        if (x1 != 0) goto B126;

    B46:
        if (w9 != 0) goto B125;
        UnresolvedCall();

    B125:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B126:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B31;
        if (x9 == 0) goto B105;
        // cmp w8, #1
        if (ArmCondition.LT) goto B106;
        goto B54;

    B129:
        // cmp w8, w9
        if (ArmCondition.GE) goto B106;

    B54:
        if (x9 == 0) goto B31;
        if (x9 == 0) goto B31;
        // cmp w8, w10
        if (ArmCondition.HS) goto B117;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w4, w8
        if (ArmCondition.HS) goto B117;
        if (x8 == 0) goto B31;
        Core.VirtualLive.MusicVideoManager.GetCharacterKey(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B76;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B66;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B67;
        goto B76;

    B66:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B76;

    B67:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x24 == 0) goto B31;
        // cmp x9, x8
        if (ArmCondition.NE) goto B31;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B31;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B133;
        UnresolvedCall();

    B133:
        if (x0 == 0) goto B31;
        UnityEngine.Transform.set_position(/* … */);

    B76:
        goto B80;

    B135:
        UnresolvedCall();

    B136:
        CallIndirect(x9);

    B79:
        // cmp w8, #3
        if (ArmCondition.GE) goto B129;

    B80:
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B79;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B86;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B79;
        goto B87;

    B86:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B79;

    B87:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B91;
        // cmp x10, x9
        if (x0 != 0) goto B92;
        goto B31;

    B91:
        if (x0 == 0) goto B31;

    B92:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x23 == 0) goto B31;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B31;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B139;
        UnresolvedCall();

    B139:
        if (x0 == 0) goto B31;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        if (x9 == 0) goto B135;

    B101:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B104;
        if (ArmCondition.NE) goto B101;
        goto B135;

    B104:
        goto B136;

    B105:
        // cmp w8, #1
        if (ArmCondition.GE) goto B118;

    B106:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        Core.VirtualLive.LockOnModule.ClearTarget(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        if (x9 == 0) goto B143;

    B112:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B115;
        if (ArmCondition.NE) goto B112;

    B143:
        UnresolvedCall();
        goto B144;

    B115:

    B144:
        CallIndirect(x9);
        return;

    B117:
        UnresolvedCall();

    B118:
        if (x8 == 0) goto B31;
        UnresolvedCall();
    }

    public Dictionary<string, Object> get_TimelineBindingObject()
    {
        return Result();
    }

    private void set_TimelineBindingObject(Dictionary<string, Object> value)
    {
        TailCall(Unresolved);
    }

}
