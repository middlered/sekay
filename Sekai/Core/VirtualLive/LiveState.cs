// Sekai.Core.VirtualLive.LiveState
namespace Sekai.Core.VirtualLive;

class LiveState
{
    static LiveState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public LiveState(LiveData liveData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.StateBase>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void BindingAction(List<PlayableDirector> playableDirectors)
    {
        // Generated implementations: 26, 3364 bytes total.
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
        if (x20 == 0) goto B947;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B4;

    B1030:
        UnresolvedCall();

    B1031:
        CallIndirect(x8);

    B1032:
        if (x20 != 0) goto B1142;

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B927;
        if ((w9 & (1UL << 0)) != 0) goto B1153;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B1153:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B933;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B930;
        // cmp w11, w10
        if (ArmCondition.LO) goto B930;
        // cmp x9, x8
        if (ArmCondition.NE) goto B930;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B17;
        if (x22 != 0) goto B1154;
        goto B18;

    B17:
        UnresolvedCall();
        if (x22 != 0) goto B1154;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1154:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B931;
        if (x9 == 0) goto B1155;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B1155:
        UnresolvedCall();
        goto B1156;

    B27:

    B1156:
        CallIndirect(x9);
        if (x0 != 0) goto B31;

    B29:
        UnresolvedCall();
        goto B946;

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
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if (x21 == 0) goto B767;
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
        if (x0 == 0) goto B768;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B49;
        if (x22 != 0) goto B1157;
        goto B50;

    B49:
        UnresolvedCall();
        if (x22 != 0) goto B1157;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1157:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B766;
        if (x9 == 0) goto B1158;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B1158:
        UnresolvedCall();
        goto B1159;

    B59:

    B1159:
        CallIndirect(x9);
        if (x0 == 0) goto B81;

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
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if (x21 == 0) goto B97;
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B75;

    B74:

    B75:
        CallIndirect(x8);
        if (x0 == 0) goto B95;
        if (x8 == 0) goto B94;
        // cmp w12, w11
        if (ArmCondition.LO) goto B94;
        // cmp x10, x9
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B96;
        LivePerformance.JumpTimeBehaviour.Setup(/* … */);
        if (x21 != 0) goto B61;

    B81:
        UnresolvedCall();
        goto B946;

    B82:
        if (x21 == 0) goto B90;

    B83:
        if (x9 == 0) goto B87;

    B85:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B85;

    B87:
        UnresolvedCall();
        goto B89;

    B88:

    B89:
        CallIndirect(x8);

    B90:
        if (x0 != 0) goto B769;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B30;
        if (w22 == 0) goto B30;
        goto B110;

    B94:
        UnresolvedCall();
        goto B946;

    B95:
        UnresolvedCall();
        goto B946;

    B96:
        UnresolvedCall();
        goto B946;

    B97:
        UnresolvedCall();
        goto B946;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;
        goto B106;

    B106:
        // cmp w21, #1
        if (ArmCondition.NE) goto B805;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B83;
        goto B90;

    B109:

    B110:
        if (x21 == 0) goto B118;

    B111:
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

    B118:
        if (x0 != 0) goto B932;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B121;
        if (w22 != 0) goto B927;

    B121:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B124;
        if (x22 != 0) goto B1160;
        goto B125;

    B124:
        UnresolvedCall();
        if (x22 != 0) goto B1160;

    B125:
        if (w9 != 0) goto B127;
        UnresolvedCall();

    B127:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1160:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B935;
        if (x9 == 0) goto B1161;

    B131:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B134;
        if (ArmCondition.NE) goto B131;

    B1161:
        UnresolvedCall();
        goto B1162;

    B134:

    B1162:
        CallIndirect(x9);
        if (x0 != 0) goto B138;

    B136:
        UnresolvedCall();
        goto B946;

    B137:
        if (x21 == 0) goto B136;

    B138:
        if (x9 == 0) goto B142;

    B140:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B143;
        if (ArmCondition.NE) goto B140;

    B142:
        UnresolvedCall();
        goto B144;

    B143:

    B144:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B216;
        if (x21 == 0) goto B771;
        if (x9 == 0) goto B150;

    B148:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B151;
        if (ArmCondition.NE) goto B148;

    B150:
        UnresolvedCall();
        goto B152;

    B151:

    B152:
        CallIndirect(x8);
        if (x0 == 0) goto B772;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B156;
        if (x22 != 0) goto B1163;
        goto B157;

    B156:
        UnresolvedCall();
        if (x22 != 0) goto B1163;

    B157:
        if (w9 != 0) goto B159;
        UnresolvedCall();

    B159:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1163:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B770;
        if (x9 == 0) goto B1164;

    B163:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B166;
        if (ArmCondition.NE) goto B163;

    B1164:
        UnresolvedCall();
        goto B1165;

    B166:

    B1165:
        CallIndirect(x9);
        if (x0 == 0) goto B188;

    B168:
        if (x9 == 0) goto B172;

    B170:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B173;
        if (ArmCondition.NE) goto B170;

    B172:
        UnresolvedCall();
        goto B174;

    B173:

    B174:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B189;
        if (x21 == 0) goto B203;
        if (x9 == 0) goto B180;

    B178:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B181;
        if (ArmCondition.NE) goto B178;

    B180:
        UnresolvedCall();
        goto B182;

    B181:

    B182:
        CallIndirect(x8);
        if (x0 == 0) goto B202;
        if (x8 == 0) goto B201;
        // cmp w12, w11
        if (ArmCondition.LO) goto B201;
        // cmp x10, x9
        if (ArmCondition.NE) goto B201;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B204;
        LivePerformance.PenlightTimeBehaviour.Setup(/* … */);
        if (x21 != 0) goto B168;

    B188:
        UnresolvedCall();
        goto B946;

    B189:
        if (x21 == 0) goto B197;

    B190:
        if (x9 == 0) goto B194;

    B192:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B195;
        if (ArmCondition.NE) goto B192;

    B194:
        UnresolvedCall();
        goto B196;

    B195:

    B196:
        CallIndirect(x8);

    B197:
        if (x0 != 0) goto B773;
        // cmp w22, #0xc
        if (ArmCondition.EQ) goto B137;
        if (w22 == 0) goto B137;
        goto B217;

    B201:
        UnresolvedCall();
        goto B946;

    B202:
        UnresolvedCall();
        goto B946;

    B203:
        UnresolvedCall();
        goto B946;

    B204:
        UnresolvedCall();
        goto B946;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;
        goto B213;

    B213:
        // cmp w21, #1
        if (ArmCondition.NE) goto B803;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B190;
        goto B197;

    B216:

    B217:
        if (x21 == 0) goto B225;

    B218:
        if (x9 == 0) goto B222;

    B220:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B223;
        if (ArmCondition.NE) goto B220;

    B222:
        UnresolvedCall();
        goto B224;

    B223:

    B224:
        CallIndirect(x8);

    B225:
        if (x0 != 0) goto B934;
        // cmp w22, #0x11
        if (ArmCondition.EQ) goto B228;
        if (w22 != 0) goto B927;

    B228:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B231;
        if (x22 != 0) goto B1166;
        goto B232;

    B231:
        UnresolvedCall();
        if (x22 != 0) goto B1166;

    B232:
        if (w9 != 0) goto B234;
        UnresolvedCall();

    B234:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1166:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B936;
        if (x9 == 0) goto B1167;

    B238:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B241;
        if (ArmCondition.NE) goto B238;

    B1167:
        UnresolvedCall();
        goto B1168;

    B241:

    B1168:
        CallIndirect(x9);
        if (x0 != 0) goto B245;

    B243:
        UnresolvedCall();
        goto B946;

    B244:
        if (x21 == 0) goto B243;

    B245:
        if (x9 == 0) goto B249;

    B247:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B250;
        if (ArmCondition.NE) goto B247;

    B249:
        UnresolvedCall();
        goto B251;

    B250:

    B251:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B323;
        if (x21 == 0) goto B775;
        if (x9 == 0) goto B257;

    B255:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B258;
        if (ArmCondition.NE) goto B255;

    B257:
        UnresolvedCall();
        goto B259;

    B258:

    B259:
        CallIndirect(x8);
        if (x0 == 0) goto B776;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B263;
        if (x22 != 0) goto B1169;
        goto B264;

    B263:
        UnresolvedCall();
        if (x22 != 0) goto B1169;

    B264:
        if (w9 != 0) goto B266;
        UnresolvedCall();

    B266:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1169:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B774;
        if (x9 == 0) goto B1170;

    B270:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B273;
        if (ArmCondition.NE) goto B270;

    B1170:
        UnresolvedCall();
        goto B1171;

    B273:

    B1171:
        CallIndirect(x9);
        if (x0 == 0) goto B295;

    B275:
        if (x9 == 0) goto B279;

    B277:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B280;
        if (ArmCondition.NE) goto B277;

    B279:
        UnresolvedCall();
        goto B281;

    B280:

    B281:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B296;
        if (x21 == 0) goto B310;
        if (x9 == 0) goto B287;

    B285:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B288;
        if (ArmCondition.NE) goto B285;

    B287:
        UnresolvedCall();
        goto B289;

    B288:

    B289:
        CallIndirect(x8);
        if (x0 == 0) goto B309;
        if (x8 == 0) goto B308;
        // cmp w12, w11
        if (ArmCondition.LO) goto B308;
        // cmp x10, x9
        if (ArmCondition.NE) goto B308;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B311;
        LivePerformance.ActionTimeBehaviour.Setup(/* … */);
        if (x21 != 0) goto B275;

    B295:
        UnresolvedCall();
        goto B946;

    B296:
        if (x21 == 0) goto B304;

    B297:
        if (x9 == 0) goto B301;

    B299:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B302;
        if (ArmCondition.NE) goto B299;

    B301:
        UnresolvedCall();
        goto B303;

    B302:

    B303:
        CallIndirect(x8);

    B304:
        if (x0 != 0) goto B777;
        // cmp w22, #0x13
        if (ArmCondition.EQ) goto B244;
        if (w22 == 0) goto B244;
        goto B324;

    B308:
        UnresolvedCall();
        goto B946;

    B309:
        UnresolvedCall();
        goto B946;

    B310:
        UnresolvedCall();
        goto B946;

    B311:
        UnresolvedCall();
        goto B946;
        goto B320;
        goto B320;
        goto B320;
        goto B320;
        goto B320;
        goto B320;
        goto B320;
        goto B320;

    B320:
        // cmp w21, #1
        if (ArmCondition.NE) goto B801;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B297;
        goto B304;

    B323:

    B324:
        if (x21 == 0) goto B332;

    B325:
        if (x9 == 0) goto B329;

    B327:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B330;
        if (ArmCondition.NE) goto B327;

    B329:
        UnresolvedCall();
        goto B331;

    B330:

    B331:
        CallIndirect(x8);

    B332:
        if (x0 != 0) goto B937;
        // cmp w22, #0x18
        if (ArmCondition.EQ) goto B335;
        if (w22 != 0) goto B927;

    B335:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B338;
        if (x22 != 0) goto B1172;
        goto B339;

    B338:
        UnresolvedCall();
        if (x22 != 0) goto B1172;

    B339:
        if (w9 != 0) goto B341;
        UnresolvedCall();

    B341:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1172:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B938;
        if (x9 == 0) goto B1173;

    B345:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B348;
        if (ArmCondition.NE) goto B345;

    B1173:
        UnresolvedCall();
        goto B1174;

    B348:

    B1174:
        CallIndirect(x9);
        if (x0 != 0) goto B352;

    B350:
        UnresolvedCall();
        goto B946;

    B351:
        if (x21 == 0) goto B350;

    B352:
        if (x9 == 0) goto B356;

    B354:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B357;
        if (ArmCondition.NE) goto B354;

    B356:
        UnresolvedCall();
        goto B358;

    B357:

    B358:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B430;
        if (x21 == 0) goto B779;
        if (x9 == 0) goto B364;

    B362:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B365;
        if (ArmCondition.NE) goto B362;

    B364:
        UnresolvedCall();
        goto B366;

    B365:

    B366:
        CallIndirect(x8);
        if (x0 == 0) goto B780;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B370;
        if (x22 != 0) goto B1175;
        goto B371;

    B370:
        UnresolvedCall();
        if (x22 != 0) goto B1175;

    B371:
        if (w9 != 0) goto B373;
        UnresolvedCall();

    B373:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1175:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B778;
        if (x9 == 0) goto B1176;

    B377:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B380;
        if (ArmCondition.NE) goto B377;

    B1176:
        UnresolvedCall();
        goto B1177;

    B380:

    B1177:
        CallIndirect(x9);
        if (x0 == 0) goto B402;

    B382:
        if (x9 == 0) goto B386;

    B384:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B387;
        if (ArmCondition.NE) goto B384;

    B386:
        UnresolvedCall();
        goto B388;

    B387:

    B388:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B403;
        if (x21 == 0) goto B417;
        if (x9 == 0) goto B394;

    B392:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B395;
        if (ArmCondition.NE) goto B392;

    B394:
        UnresolvedCall();
        goto B396;

    B395:

    B396:
        CallIndirect(x8);
        if (x0 == 0) goto B416;
        if (x8 == 0) goto B415;
        // cmp w12, w11
        if (ArmCondition.LO) goto B415;
        // cmp x10, x9
        if (ArmCondition.NE) goto B415;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B418;
        LivePerformance.ShoutTimeBehaviour.Setup(/* … */);
        if (x21 != 0) goto B382;

    B402:
        UnresolvedCall();
        goto B946;

    B403:
        if (x21 == 0) goto B411;

    B404:
        if (x9 == 0) goto B408;

    B406:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B409;
        if (ArmCondition.NE) goto B406;

    B408:
        UnresolvedCall();
        goto B410;

    B409:

    B410:
        CallIndirect(x8);

    B411:
        if (x0 != 0) goto B781;
        // cmp w22, #0x1a
        if (ArmCondition.EQ) goto B351;
        if (w22 == 0) goto B351;
        goto B431;

    B415:
        UnresolvedCall();
        goto B946;

    B416:
        UnresolvedCall();
        goto B946;

    B417:
        UnresolvedCall();
        goto B946;

    B418:
        UnresolvedCall();
        goto B946;
        goto B427;
        goto B427;
        goto B427;
        goto B427;
        goto B427;
        goto B427;
        goto B427;
        goto B427;

    B427:
        // cmp w21, #1
        if (ArmCondition.NE) goto B799;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B404;
        goto B411;

    B430:

    B431:
        if (x21 == 0) goto B439;

    B432:
        if (x9 == 0) goto B436;

    B434:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B437;
        if (ArmCondition.NE) goto B434;

    B436:
        UnresolvedCall();
        goto B438;

    B437:

    B438:
        CallIndirect(x8);

    B439:
        if (x0 != 0) goto B939;
        // cmp w22, #0x1f
        if (ArmCondition.EQ) goto B442;
        if (w22 != 0) goto B927;

    B442:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B445;
        if (x22 != 0) goto B1178;
        goto B446;

    B445:
        UnresolvedCall();
        if (x22 != 0) goto B1178;

    B446:
        if (w9 != 0) goto B448;
        UnresolvedCall();

    B448:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1178:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B941;
        if (x9 == 0) goto B1179;

    B452:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B455;
        if (ArmCondition.NE) goto B452;

    B1179:
        UnresolvedCall();
        goto B1180;

    B455:

    B1180:
        CallIndirect(x9);
        if (x0 != 0) goto B459;

    B457:
        UnresolvedCall();
        goto B946;

    B458:
        if (x21 == 0) goto B457;

    B459:
        if (x9 == 0) goto B463;

    B461:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B464;
        if (ArmCondition.NE) goto B461;

    B463:
        UnresolvedCall();
        goto B465;

    B464:

    B465:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B536;
        if (x21 == 0) goto B782;
        if (x9 == 0) goto B471;

    B469:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B472;
        if (ArmCondition.NE) goto B469;

    B471:
        UnresolvedCall();
        goto B473;

    B472:

    B473:
        CallIndirect(x8);
        if (x0 == 0) goto B783;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B477;
        if (x22 != 0) goto B1181;
        goto B478;

    B477:
        UnresolvedCall();
        if (x22 != 0) goto B1181;

    B478:
        if (w9 != 0) goto B480;
        UnresolvedCall();

    B480:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1181:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B784;
        if (x9 == 0) goto B1182;

    B484:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B487;
        if (ArmCondition.NE) goto B484;

    B1182:
        UnresolvedCall();
        goto B1183;

    B487:

    B1183:
        CallIndirect(x9);
        if (x0 == 0) goto B509;

    B489:
        if (x9 == 0) goto B493;

    B491:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B494;
        if (ArmCondition.NE) goto B491;

    B493:
        UnresolvedCall();
        goto B495;

    B494:

    B495:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B510;
        if (x21 == 0) goto B524;
        if (x9 == 0) goto B501;

    B499:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B502;
        if (ArmCondition.NE) goto B499;

    B501:
        UnresolvedCall();
        goto B503;

    B502:

    B503:
        CallIndirect(x8);
        if (x0 == 0) goto B523;
        if (x8 == 0) goto B522;
        // cmp w12, w11
        if (ArmCondition.LO) goto B522;
        // cmp x10, x9
        if (ArmCondition.NE) goto B522;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B525;
        UnresolvedCall();
        if (x21 != 0) goto B489;

    B509:
        UnresolvedCall();
        goto B946;

    B510:
        if (x21 == 0) goto B518;

    B511:
        if (x9 == 0) goto B515;

    B513:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B516;
        if (ArmCondition.NE) goto B513;

    B515:
        UnresolvedCall();
        goto B517;

    B516:

    B517:
        CallIndirect(x8);

    B518:
        if (x0 != 0) goto B785;
        // cmp w22, #0x21
        if (ArmCondition.EQ) goto B458;
        if (w22 == 0) goto B458;
        goto B537;

    B522:
        UnresolvedCall();
        goto B946;

    B523:
        UnresolvedCall();
        goto B946;

    B524:
        UnresolvedCall();
        goto B946;

    B525:
        UnresolvedCall();
        goto B946;
        goto B533;
        goto B533;
        goto B533;
        goto B533;
        goto B533;
        goto B533;
        goto B533;

    B533:
        // cmp w21, #1
        if (ArmCondition.NE) goto B797;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B511;
        goto B518;

    B536:

    B537:
        if (x21 == 0) goto B545;

    B538:
        if (x9 == 0) goto B542;

    B540:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B543;
        if (ArmCondition.NE) goto B540;

    B542:
        UnresolvedCall();
        goto B544;

    B543:

    B544:
        CallIndirect(x8);

    B545:
        if (x0 != 0) goto B940;
        // cmp w22, #0x26
        if (ArmCondition.EQ) goto B548;
        if (w22 != 0) goto B927;

    B548:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B551;
        if (x22 != 0) goto B1184;
        goto B552;

    B551:
        UnresolvedCall();
        if (x22 != 0) goto B1184;

    B552:
        if (w9 != 0) goto B554;
        UnresolvedCall();

    B554:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1184:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B942;
        if (x9 == 0) goto B1185;

    B558:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B561;
        if (ArmCondition.NE) goto B558;

    B1185:
        UnresolvedCall();
        goto B1186;

    B561:

    B1186:
        CallIndirect(x9);
        if (x0 != 0) goto B565;

    B563:
        UnresolvedCall();
        goto B946;

    B564:
        if (x21 == 0) goto B563;

    B565:
        if (x9 == 0) goto B569;

    B567:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B570;
        if (ArmCondition.NE) goto B567;

    B569:
        UnresolvedCall();
        goto B571;

    B570:

    B571:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B642;
        if (x21 == 0) goto B786;
        if (x9 == 0) goto B577;

    B575:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B578;
        if (ArmCondition.NE) goto B575;

    B577:
        UnresolvedCall();
        goto B579;

    B578:

    B579:
        CallIndirect(x8);
        if (x0 == 0) goto B787;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B583;
        if (x22 != 0) goto B1187;
        goto B584;

    B583:
        UnresolvedCall();
        if (x22 != 0) goto B1187;

    B584:
        if (w9 != 0) goto B586;
        UnresolvedCall();

    B586:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1187:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B788;
        if (x9 == 0) goto B1188;

    B590:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B593;
        if (ArmCondition.NE) goto B590;

    B1188:
        UnresolvedCall();
        goto B1189;

    B593:

    B1189:
        CallIndirect(x9);
        if (x0 == 0) goto B615;

    B595:
        if (x9 == 0) goto B599;

    B597:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B600;
        if (ArmCondition.NE) goto B597;

    B599:
        UnresolvedCall();
        goto B601;

    B600:

    B601:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B616;
        if (x21 == 0) goto B630;
        if (x9 == 0) goto B607;

    B605:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B608;
        if (ArmCondition.NE) goto B605;

    B607:
        UnresolvedCall();
        goto B609;

    B608:

    B609:
        CallIndirect(x8);
        if (x0 == 0) goto B629;
        if (x8 == 0) goto B628;
        // cmp w12, w11
        if (ArmCondition.LO) goto B628;
        // cmp x10, x9
        if (ArmCondition.NE) goto B628;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B631;
        UnresolvedCall();
        if (x21 != 0) goto B595;

    B615:
        UnresolvedCall();
        goto B946;

    B616:
        if (x21 == 0) goto B624;

    B617:
        if (x9 == 0) goto B621;

    B619:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B622;
        if (ArmCondition.NE) goto B619;

    B621:
        UnresolvedCall();
        goto B623;

    B622:

    B623:
        CallIndirect(x8);

    B624:
        if (x0 != 0) goto B789;
        // cmp w22, #0x28
        if (ArmCondition.EQ) goto B564;
        if (w22 == 0) goto B564;
        goto B643;

    B628:
        UnresolvedCall();
        goto B946;

    B629:
        UnresolvedCall();
        goto B946;

    B630:
        UnresolvedCall();
        goto B946;

    B631:
        UnresolvedCall();
        goto B946;
        goto B639;
        goto B639;
        goto B639;
        goto B639;
        goto B639;
        goto B639;
        goto B639;

    B639:
        // cmp w21, #1
        if (ArmCondition.NE) goto B795;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B617;
        goto B624;

    B642:

    B643:
        if (x21 == 0) goto B651;

    B644:
        if (x9 == 0) goto B648;

    B646:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B649;
        if (ArmCondition.NE) goto B646;

    B648:
        UnresolvedCall();
        goto B650;

    B649:

    B650:
        CallIndirect(x8);

    B651:
        if (x0 != 0) goto B943;
        // cmp w22, #0x2d
        if (ArmCondition.EQ) goto B654;
        if (w22 != 0) goto B927;

    B654:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B1034;
        if (x22 != 0) goto B1190;
        goto B658;

    B1034:
        UnresolvedCall();
        if (x22 != 0) goto B1190;

    B658:
        if (w9 != 0) goto B660;
        UnresolvedCall();

    B660:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1190:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B944;
        if (x9 == 0) goto B1191;

    B664:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B667;
        if (ArmCondition.NE) goto B664;

    B1191:
        UnresolvedCall();
        goto B1192;

    B667:

    B1192:
        CallIndirect(x9);
        if (x0 != 0) goto B671;

    B669:
        UnresolvedCall();
        goto B946;

    B1035:
        if (x21 == 0) goto B669;

    B671:
        if (x9 == 0) goto B675;

    B673:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B676;
        if (ArmCondition.NE) goto B673;

    B675:
        UnresolvedCall();
        goto B677;

    B676:

    B677:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B1104;
        if (x21 == 0) goto B790;
        if (x9 == 0) goto B683;

    B681:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B684;
        if (ArmCondition.NE) goto B681;

    B683:
        UnresolvedCall();
        goto B685;

    B684:

    B685:
        CallIndirect(x8);
        if (x0 == 0) goto B791;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (w8 == 0) goto B1039;
        if (x22 != 0) goto B1193;
        goto B1040;

    B1039:
        UnresolvedCall();
        if (x22 != 0) goto B1193;

    B1040:
        if (w9 != 0) goto B1042;
        UnresolvedCall();

    B1042:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1193:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B792;
        if (x9 == 0) goto B1194;

    B1046:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B1049;
        if (ArmCondition.NE) goto B1046;

    B1194:
        UnresolvedCall();
        goto B1195;

    B1049:

    B1195:
        CallIndirect(x9);
        if (x0 == 0) goto B1072;

    B1051:
        if (x9 == 0) goto B1055;

    B1053:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B1056;
        if (ArmCondition.NE) goto B1053;

    B1055:
        UnresolvedCall();
        goto B1057;

    B1056:

    B1057:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B1073;
        if (x21 == 0) goto B1086;
        if (x9 == 0) goto B1063;

    B1061:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B1064;
        if (ArmCondition.NE) goto B1061;

    B1063:
        UnresolvedCall();
        goto B1200;

    B1064:

    B1200:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B1088;
        UnresolvedCall();
        if (x22 == 0) goto B1087;
        if (x8 == 0) goto B1085;
        // cmp w12, w11
        if (ArmCondition.LO) goto B1085;
        // cmp x10, x9
        if (ArmCondition.NE) goto B1085;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B1089;
        UnresolvedCall();
        if (x21 != 0) goto B1051;

    B1072:
        UnresolvedCall();
        goto B946;

    B1073:
        if (x21 == 0) goto B1081;

    B1074:
        if (x9 == 0) goto B1078;

    B1076:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B1079;
        if (ArmCondition.NE) goto B1076;

    B1078:
        UnresolvedCall();
        goto B1080;

    B1079:

    B1080:
        CallIndirect(x8);

    B1081:
        if (x0 != 0) goto B793;
        // cmp w22, #0x2f
        if (ArmCondition.EQ) goto B1035;
        if (w22 == 0) goto B1035;
        goto B1105;

    B1085:
        UnresolvedCall();
        goto B946;

    B1086:
        UnresolvedCall();
        goto B946;

    B1087:
        UnresolvedCall();
        goto B946;

    B1088:
        UnresolvedCall();
        goto B946;

    B1089:
        UnresolvedCall();
        goto B946;
        goto B1101;
        goto B1101;
        goto B1101;
        goto B1101;
        goto B1101;
        goto B1101;
        goto B1101;
        goto B1101;
        goto B1101;
        goto B1101;
        goto B1101;

    B1101:
        // cmp w21, #1
        if (ArmCondition.NE) goto B807;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B1074;
        goto B1081;

    B1104:

    B1105:
        if (x21 == 0) goto B1113;

    B1106:
        if (x9 == 0) goto B1110;

    B1108:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B1111;
        if (ArmCondition.NE) goto B1108;

    B1110:
        UnresolvedCall();
        goto B1112;

    B1111:

    B1112:
        CallIndirect(x8);

    B1113:
        if (x0 != 0) goto B1141;
        // cmp w22, #0x34
        if (ArmCondition.EQ) goto B1116;
        if (w22 != 0) goto B927;

    B1116:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B689;
        if (x21 != 0) goto B1197;
        goto B690;

    B689:
        UnresolvedCall();
        if (x21 != 0) goto B1197;

    B690:
        if (w9 != 0) goto B692;
        UnresolvedCall();

    B692:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B1197:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B945;
        if (x9 == 0) goto B1198;

    B696:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B699;
        if (ArmCondition.NE) goto B696;

    B1198:
        UnresolvedCall();
        goto B1199;

    B699:

    B1199:
        CallIndirect(x9);
        if (x0 == 0) goto B1123;

    B701:
        if (x9 == 0) goto B705;

    B703:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B706;
        if (ArmCondition.NE) goto B703;

    B705:
        UnresolvedCall();
        goto B707;

    B706:

    B707:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B1124;
        if (x20 == 0) goto B736;
        if (x9 == 0) goto B728;

    B726:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B729;
        if (ArmCondition.NE) goto B726;

    B728:
        UnresolvedCall();
        goto B1117;

    B729:

    B1117:
        CallIndirect(x8);
        if (x8 == 0) goto B737;
        if (x8 == 0) goto B738;
        if (x0 == 0) goto B739;
        // cmp w11, w10
        if (ArmCondition.LO) goto B735;
        // cmp x9, x1
        if (ArmCondition.NE) goto B735;
        UnresolvedCall();
        if (x20 != 0) goto B701;

    B1123:
        UnresolvedCall();
        goto B946;

    B1124:
        if (x21 == 0) goto B1032;

    B1125:
        if (x9 == 0) goto B1030;

    B1127:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B1129;
        if (ArmCondition.NE) goto B1127;
        goto B1030;

    B1129:
        goto B1031;

    B735:
        UnresolvedCall();
        goto B946;

    B736:
        UnresolvedCall();
        goto B946;

    B737:
        UnresolvedCall();
        goto B946;

    B738:
        UnresolvedCall();
        goto B946;

    B739:
        UnresolvedCall();
        goto B946;

    B766:
        UnresolvedCall();
        goto B946;

    B767:
        UnresolvedCall();
        goto B946;

    B768:
        UnresolvedCall();
        goto B946;

    B769:
        UnresolvedCall();
        goto B946;

    B770:
        UnresolvedCall();
        goto B946;

    B771:
        UnresolvedCall();
        goto B946;

    B772:
        UnresolvedCall();
        goto B946;

    B773:
        UnresolvedCall();
        goto B946;

    B774:
        UnresolvedCall();
        goto B946;

    B775:
        UnresolvedCall();
        goto B946;

    B776:
        UnresolvedCall();
        goto B946;

    B777:
        UnresolvedCall();
        goto B946;

    B778:
        UnresolvedCall();
        goto B946;

    B779:
        UnresolvedCall();
        goto B946;

    B780:
        UnresolvedCall();
        goto B946;

    B781:
        UnresolvedCall();
        goto B946;

    B782:
        UnresolvedCall();
        goto B946;

    B783:
        UnresolvedCall();
        goto B946;

    B784:
        UnresolvedCall();
        goto B946;

    B785:
        UnresolvedCall();
        goto B946;

    B786:
        UnresolvedCall();
        goto B946;

    B787:
        UnresolvedCall();
        goto B946;

    B788:
        UnresolvedCall();
        goto B946;

    B789:
        UnresolvedCall();
        goto B946;

    B790:
        UnresolvedCall();
        goto B946;

    B791:
        UnresolvedCall();
        goto B946;

    B792:
        UnresolvedCall();
        goto B946;

    B793:
        UnresolvedCall();
        goto B946;

    B795:
        UnresolvedCall();
        goto B896;

    B797:
        UnresolvedCall();
        goto B902;

    B799:
        UnresolvedCall();
        goto B908;

    B801:
        UnresolvedCall();
        goto B914;

    B803:
        UnresolvedCall();
        goto B920;

    B805:
        UnresolvedCall();
        goto B924;

    B807:
        UnresolvedCall();
        goto B890;
        goto B889;
        goto B895;
        goto B901;
        goto B907;
        goto B913;
        goto B919;
        goto B923;
        goto B889;
        goto B895;
        goto B901;
        goto B907;
        goto B913;
        goto B919;
        goto B923;
        goto B889;
        goto B895;
        goto B901;
        goto B907;
        goto B913;
        goto B919;
        goto B923;
        goto B889;
        goto B889;
        goto B889;
        goto B889;
        goto B889;
        goto B895;
        goto B895;
        goto B895;
        goto B895;
        goto B895;
        goto B889;
        goto B901;
        goto B901;
        goto B901;
        goto B901;
        goto B901;
        goto B895;
        goto B907;
        goto B907;
        goto B907;
        goto B907;
        goto B907;
        goto B889;
        goto B901;
        goto B913;
        goto B913;
        goto B913;
        goto B913;
        goto B913;
        goto B895;
        goto B907;
        goto B919;
        goto B919;
        goto B919;
        goto B919;
        goto B919;
        goto B901;
        goto B913;
        goto B923;
        goto B923;
        goto B923;
        goto B923;
        goto B923;
        goto B907;
        goto B919;
        goto B913;
        goto B923;
        goto B919;
        goto B923;
        goto B889;
        goto B895;
        goto B901;
        goto B907;
        goto B913;
        goto B1138;
        goto B1138;
        goto B1138;
        goto B1138;
        goto B919;
        goto B923;
        goto B1138;
        goto B889;
        goto B889;
        goto B895;
        goto B895;

    B889:

    B890:
        // cmp w21, #1
        if (ArmCondition.NE) goto B961;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B1106;
        goto B1113;
        goto B901;
        goto B901;

    B895:

    B896:
        // cmp w21, #1
        if (ArmCondition.NE) goto B957;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B644;
        goto B651;
        goto B907;
        goto B907;

    B901:

    B902:
        // cmp w21, #1
        if (ArmCondition.NE) goto B955;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B538;
        goto B545;
        goto B913;
        goto B913;

    B907:

    B908:
        // cmp w21, #1
        if (ArmCondition.NE) goto B953;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B432;
        goto B439;
        goto B919;
        goto B919;

    B913:

    B914:
        // cmp w21, #1
        if (ArmCondition.NE) goto B951;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B325;
        goto B332;
        goto B923;
        goto B923;

    B919:

    B920:
        // cmp w21, #1
        if (ArmCondition.NE) goto B949;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B218;
        goto B225;

    B923:

    B924:
        // cmp w21, #1
        if (ArmCondition.NE) goto B959;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B111;
        goto B118;
        goto B1138;
        goto B1138;

    B1138:
        // cmp w21, #1
        if (ArmCondition.NE) goto B1143;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B1125;
        goto B1032;

    B927:

    B928:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B948;
        return;

    B930:
        UnresolvedCall();
        goto B946;

    B931:
        UnresolvedCall();
        goto B946;

    B932:
        UnresolvedCall();
        goto B946;

    B933:
        UnresolvedCall();
        goto B946;

    B934:
        UnresolvedCall();
        goto B946;

    B935:
        UnresolvedCall();
        goto B946;

    B936:
        UnresolvedCall();
        goto B946;

    B937:
        UnresolvedCall();
        goto B946;

    B938:
        UnresolvedCall();
        goto B946;

    B939:
        UnresolvedCall();
        goto B946;

    B940:
        UnresolvedCall();
        goto B946;

    B941:
        UnresolvedCall();
        goto B946;

    B942:
        UnresolvedCall();
        goto B946;

    B943:
        UnresolvedCall();
        goto B946;

    B944:
        UnresolvedCall();
        goto B946;

    B1141:
        UnresolvedCall();
        goto B946;

    B1142:
        UnresolvedCall();
        goto B946;

    B945:
        UnresolvedCall();

    B946:

    B947:
        UnresolvedCall();

    B948:
        UnresolvedCall();

    B1143:
        UnresolvedCall();
        goto B1024;

    B949:
        UnresolvedCall();
        goto B1024;

    B951:
        UnresolvedCall();
        goto B1024;

    B953:
        UnresolvedCall();
        goto B1024;

    B955:
        UnresolvedCall();
        goto B1024;

    B957:
        UnresolvedCall();
        goto B1024;

    B959:
        UnresolvedCall();
        goto B1024;

    B961:
        UnresolvedCall();
        goto B1024;
        UnresolvedCall();
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;
        goto B1023;

    B1023:

    B1024:
        // cmp w21, #1
        if (ArmCondition.NE) goto B1027;
        UnresolvedCall();
        UnresolvedCall();
        goto B928;

    B1027:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Execute(long timeMs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.Time(/* … */);
        if (x9 == 0) goto B28;
        if (x0 == 0) goto B28;
        Live.MusicScore.Update(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        Core.LiveMonitorManager.SetTime(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Core.SekaiGlobalFlipBookProjector.SetTime(/* … */);
        Core.CharacterModel.set_MusicTime(/* … */);
        // cmp w20, #0
        if (ArmCondition.GT) goto B11;
        // fcmp s9, #0.0
        if (ArmCondition.GT) goto B11;
        return;

    B11:
        Core.VirtualLive.LiveState.ExecutePerformance(/* … */);
        if (x8 == 0) goto B28;
        // cmp w9, #1
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Core.VirtualLive.AvatarManager.UpdateRhythm(/* … */);
        goto B32;

    B17:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Core.VirtualLive.AvatarManager.UpdateRhythm(/* … */);

    B32:
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B34;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B34:
        UnresolvedCall();
        goto B35;

    B26:

    B35:
        CallIndirect(x9);
        return;

    B28:
        UnresolvedCall();
    }

    private void ExecuteAmbientLightEvent(AmbientLightEvent ambientLightEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x20 == 0) goto B22;
        if ((w8 & (1UL << 31)) != 0) goto B25;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        if (x9 == 0) goto B24;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B24:
        UnresolvedCall();
        goto B32;

    B25:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B18:

    B32:
        TailJumpIndirect(x3);

    B20:

    B33:
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
    }

    private void ExecuteAvatarEvent(AvatarBehaviour.EventData avatarEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherAvatarMotion);

    B7:
        UnresolvedCall();
    }

    private void ExecuteAvatarEvent(AvatarEvent avatarEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherAvatarMotion);

    B7:
        UnresolvedCall();
    }

    private void ExecuteEffectEvent(EffectEvent effectEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.VirtualLive.LiveState.GetEventDurationTime(/* … */);
        Core.VirtualLive.LiveState.GetEventOffsetTime(/* … */);
        if (x19 == 0) goto B22;
        if ((w8 & (1UL << 31)) != 0) goto B24;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        if (x9 == 0) goto B23;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B23:
        UnresolvedCall();
        goto B31;

    B24:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B18:

    B31:
        TailJumpIndirect(x4);

    B20:

    B32:
        TailJumpIndirect(x3);

    B22:
        UnresolvedCall();
    }

    private void ExecuteExtensionModelAnimationEvent(ExtensionModelAnimationEvent extensionModelAnimationEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B13;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B13:
        UnresolvedCall();
        goto B14;

    B9:

    B14:
        TailJumpIndirect(x4);

    B11:
        UnresolvedCall();
    }

    private void ExecuteFogEvent(FogEvent fogEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B15;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B15:
        UnresolvedCall();
        goto B16;

    B10:

    B16:
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    private void ExecutePenlightEvent(PenlightBehaviour.EventData penlightEvent)
    {
        if (x8 == 0) goto B4;
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherPenlightColor);

    B4:
        UnresolvedCall();
    }

    private void ExecutePenlightEvent(PenlightEvent penlightEvent)
    {
        if (x8 == 0) goto B4;
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherPenlightColor);

    B4:
        UnresolvedCall();
    }

    private void ExecutePerformance(MusicScoreInfo info)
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
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x8 == 0) goto B47;
        goto B9;

    B7:
        Core.VirtualLive.LiveState.ExecuteAvatarEvent(/* … */);

    B8:
        if (x8 == 0) goto B47;

    B9:
        // cmp w21, w9
        if (ArmCondition.GE) goto B4;
        if (ArmCondition.HS) goto B48;
        if (x1 == 0) goto B47;
        // cmp w8, w9
        if (ArmCondition.LT) goto B4;
        if (ArmCondition.NE) goto B15;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B4;

    B15:
        // cmp w9, w11
        if (ArmCondition.LO) goto B17;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B7;

    B17:
        // cmp w9, w11
        if (ArmCondition.LO) goto B19;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B38;

    B19:
        // cmp w9, w11
        if (ArmCondition.LO) goto B21;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B41;

    B21:
        // cmp w9, w11
        if (ArmCondition.LO) goto B23;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B42;

    B23:
        // cmp w9, w11
        if (ArmCondition.LO) goto B25;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B43;

    B25:
        // cmp w9, w11
        if (ArmCondition.LO) goto B27;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B44;

    B27:
        // cmp w9, w11
        if (ArmCondition.LO) goto B29;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B45;

    B29:
        // cmp w9, w11
        if (ArmCondition.LO) goto B31;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B46;

    B31:
        // cmp w9, w11
        if (ArmCondition.LO) goto B33;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B37;

    B33:
        // cmp w9, w11
        if (ArmCondition.LO) goto B35;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B37;

    B35:
        // cmp w9, w11
        if (ArmCondition.LO) goto B8;
        // cmp x8, x10
        if (ArmCondition.NE) goto B8;

    B37:
        Core.VirtualLive.LiveState.ExecuteTimeEvent(/* … */);
        goto B8;

    B38:
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        Core.VirtualLive.AvatarManager.ChangeOtherPenlightColor(/* … */);
        goto B8;

    B41:
        Core.VirtualLive.LiveState.ExecuteSoundEffectEvent(/* … */);
        goto B8;

    B42:
        Core.VirtualLive.LiveState.ExecuteAmbientLightEvent(/* … */);
        goto B8;

    B43:
        Core.VirtualLive.LiveState.ExecuteFogEvent(/* … */);
        goto B8;

    B44:
        Core.VirtualLive.LiveState.ExecuteStageEvent(/* … */);
        goto B8;

    B45:
        Core.VirtualLive.LiveState.ExecuteExtensionModelAnimationEvent(/* … */);
        goto B8;

    B46:
        Core.VirtualLive.LiveState.ExecuteEffectEvent(/* … */);
        goto B8;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private void ExecuteSoundEffectEvent(SoundEffectBehaviour.EventData soundEffectEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlayIngameSEOneShot);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteSoundEffectEvent(SoundEffectEvent soundEffectEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlayIngameSEOneShot);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteStageEvent(StageEvent stageEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B30;
        if ((w8 & (1UL << 31)) != 0) goto B32;
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        if (x9 == 0) goto B31;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B17;

    B31:
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 != 0) goto B21;
        goto B30;

    B32:
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        CallIndirect(x9);
        if (x20 == 0) goto B30;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        TailJumpIndirect(x4);

    B28:

    B40:
        TailJumpIndirect(x4);

    B30:
        UnresolvedCall();
    }

    private void ExecuteTimeEvent(IPersistentEvent timeEvent)
    {
        Core.VirtualLive.LiveState.GetEventDurationTime(/* … */);
        Core.VirtualLive.LiveState.GetEventOffsetTime(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.LivePerformanceManager.OnTriggerTimeEvent);

    B2:
        UnresolvedCall();
    }

    public void FadeIn(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B31;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B6;

    B31:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B29;

    B33:
        CallIndirect(x9);
        if (x0 == 0) goto B29;

    B11:
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        if (x9 == 0) goto B35;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B35:
        UnresolvedCall();
        goto B36;

    B17:

    B36:
        CallIndirect(x9);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaNormal(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaCheer(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaNormalBuzzAndClap(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveGayaCheerBuzzAndClap(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailJumpIndirect(x2);

    B29:
        UnresolvedCall();
    }

    public void FadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B12;

    B11:
        TailCall(Sekai.Core.VirtualLive.LivePerformanceManager.TryChangeSekai);

    B15:
        CallIndirect(x9);
        if (x0 != 0) goto B11;

    B12:
        UnresolvedCall();
    }

    private float GetEventDurationTime(IPersistentEvent persistentEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B16;
        goto B41;

    B15:
        CallIndirect(x8);
        if (x21 == 0) goto B41;

    B16:
        Live.MusicScore.GetTimeFromBar(/* … */);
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
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B41;

    B42:
        // fcmp s9, s1
        Live.MusicScore.GetTimeFromBar(/* … */);
        return Result();

    B40:
        CallIndirect(x8);
        if (x20 != 0) goto B42;

    B41:
        UnresolvedCall();
    }

    private float GetEventOffsetTime(IPersistentEvent persistentEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B16;
        goto B18;

    B15:
        CallIndirect(x8);
        if (x22 == 0) goto B18;

    B16:
        Live.MusicScore.GetTimeFromBar(/* … */);
        if (x0 == 0) goto B18;
        Live.MusicScore.GetTimeFromBar(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    public void Init(long timeMs, LivePerformanceManager livePerformanceManager)
    {
        // Generated implementations: 9, 248 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B234;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x0 == 0) goto B234;
        CallIndirect(x9);
        if (x0 == 0) goto B234;
        if (x9 == 0) goto B245;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B246;
        if (ArmCondition.NE) goto B9;

    B245:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B247;
        goto B234;

    B246:
        CallIndirect(x9);
        if (x8 == 0) goto B234;

    B247:
        if ((w9 & (1UL << 0)) != 0) goto B311;
        if (x0 == 0) goto B234;
        Core.VirtualLive.LivePerformanceData.GetPerformanceArray(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B234;

    B311:

    B18:
        if (x8 == 0) goto B234;
        // cmp w23, w8
        if (ArmCondition.GE) goto B59;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B234;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x8 == 0) goto B234;
        if (x8 == 0) goto B234;
        // cmp w23, w9
        if (ArmCondition.HS) goto B304;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x21 == 0) goto B234;
        System.String.EndsWith(/* … */);
        if (w0 == 0) goto B39;
        if (x8 == 0) goto B234;
        if (w9 != 0) goto B315;
        UnresolvedCall();

    B315:
        VirtualLiveUtility.GetMusicVideoDataId(/* … */);
        if (x8 == 0) goto B234;
        if (x8 == 0) goto B234;
        if (w9 == 0) goto B318;
        AssetBundleNames.GetVirtualLiveTimelinelName(/* … */);
        if (w9 == 0) goto B260;

    B252:
        if (w9 != 0) goto B254;
        UnresolvedCall();

    B254:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B234;
        UnityEngine.Playables.PlayableDirector.set_playableAsset(/* … */);
        goto B255;

    B39:
        if (x20 == 0) goto B234;

    B255:
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (w9 == 0) goto B257;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B44;
        goto B52;

    B257:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B52;

    B44:
        if (x8 == 0) goto B234;
        if (x8 == 0) goto B234;
        // cmp w23, w9
        if (ArmCondition.HS) goto B304;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnityEngine.Playables.PlayableDirector.set_playableAsset(/* … */);

    B52:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B234;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B234;
        Live.LiveEffectTimelineManager.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B234;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B234;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B234;
        UnresolvedCall();
        if (x8 != 0) goto B18;
        goto B234;

    B318:
        UnresolvedCall();
        AssetBundleNames.GetVirtualLiveTimelinelName(/* … */);
        if (w9 != 0) goto B252;

    B260:
        UnresolvedCall();
        goto B252;

    B59:
        if (x0 == 0) goto B234;
        CallIndirect(x9);
        if (x8 == 0) goto B234;
        if (w8 != 0) goto B324;
        UnresolvedCall();

    B324:
        VirtualLiveUtility.GetMusicVideoDataId(/* … */);
        if (x20 == 0) goto B234;
        if (x9 == 0) goto B326;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B326:
        UnresolvedCall();
        goto B327;

    B68:

    B327:
        CallIndirect(x8);
        if (x9 == 0) goto B234;
        if (x8 == 0) goto B234;
        if (x0 == 0) goto B234;
        Core.VirtualLive.MusicVideoManager.BindObjects(/* … */);
        if (x8 == 0) goto B234;
        if ((w8 & (1UL << 0)) != 0) goto B178;
        if (x0 == 0) goto B234;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B330;
        if (x22 != 0) goto B334;
        goto B331;

    B330:
        UnresolvedCall();
        if (x22 != 0) goto B334;

    B331:
        if (w9 != 0) goto B333;
        UnresolvedCall();

    B333:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B334:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B337;
        if (x22 != 0) goto B341;
        goto B338;

    B337:
        UnresolvedCall();
        if (x22 != 0) goto B341;

    B338:
        if (w9 != 0) goto B340;
        UnresolvedCall();

    B340:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B341:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B234;
        if (x9 == 0) goto B346;

    B344:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B347;
        if (ArmCondition.NE) goto B344;

    B346:
        UnresolvedCall();
        goto B348;

    B347:

    B348:
        CallIndirect(x8);
        if (x0 == 0) goto B234;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B352;
        if (x1 != 0) goto B271;
        goto B353;

    B352:
        UnresolvedCall();
        if (x1 != 0) goto B271;

    B353:
        if (w9 != 0) goto B355;
        UnresolvedCall();

    B355:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B271:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B358;
        if (x1 != 0) goto B362;
        goto B359;

    B358:
        UnresolvedCall();
        if (x1 != 0) goto B362;

    B359:
        if (w9 != 0) goto B361;
        UnresolvedCall();

    B361:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B362:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B234;
        if (x9 == 0) goto B367;

    B365:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B368;
        if (ArmCondition.NE) goto B365;

    B367:
        UnresolvedCall();
        goto B369;

    B368:

    B369:
        CallIndirect(x8);
        if (x0 == 0) goto B234;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B274;
        if (x21 != 0) goto B371;
        goto B275;

    B274:
        UnresolvedCall();
        if (x21 != 0) goto B371;

    B275:
        if (w9 != 0) goto B276;
        UnresolvedCall();

    B276:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B371:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B374;
        if (x21 != 0) goto B378;
        goto B375;

    B374:
        UnresolvedCall();
        if (x21 != 0) goto B378;

    B375:
        if (w9 != 0) goto B377;
        UnresolvedCall();

    B377:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B378:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B234;
        if (x9 == 0) goto B94;

    B92:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B95;
        if (ArmCondition.NE) goto B92;

    B94:
        UnresolvedCall();
        goto B96;

    B95:

    B96:
        CallIndirect(x8);
        if (x0 == 0) goto B234;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B100;
        if (x22 != 0) goto B104;
        goto B101;

    B100:
        UnresolvedCall();
        if (x22 != 0) goto B104;

    B101:
        if (w9 != 0) goto B103;
        UnresolvedCall();

    B103:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B104:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B107;
        if (x22 != 0) goto B111;
        goto B108;

    B107:
        UnresolvedCall();
        if (x22 != 0) goto B111;

    B108:
        if (w9 != 0) goto B110;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B111:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B234;
        if (x9 == 0) goto B116;

    B114:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B117;
        if (ArmCondition.NE) goto B114;

    B116:
        UnresolvedCall();
        goto B118;

    B117:

    B118:
        CallIndirect(x8);
        if (x0 == 0) goto B234;
        CallIndirect(x9);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B278;
        if (x1 != 0) goto B379;
        goto B279;

    B278:
        UnresolvedCall();
        if (x1 != 0) goto B379;

    B279:
        if (w9 != 0) goto B280;
        UnresolvedCall();

    B280:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B379:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B234;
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
        CallIndirect(x8);

    B178:
        if (x8 == 0) goto B234;
        if (x9 == 0) goto B234;
        if (x9 == 0) goto B234;
        if (x0 == 0) goto B234;
        Core.VirtualLive.AvatarManager.RelayoutStage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B234;
        if (x8 == 0) goto B234;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B234;
        SoundManager.PlayVRBGM(/* … */);
        if (x8 == 0) goto B234;
        if (x8 == 0) goto B191;
        if (x9 == 0) goto B234;
        if (x9 == 0) goto B234;
        if (x0 == 0) goto B234;
        Core.VirtualLive.MusicPlayStack.Add(/* … */);

    B191:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B194;
        if (x8 == 0) goto B194;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B194:
        if ((w9 & (1UL << 0)) != 0) goto B302;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B198;
        goto B199;

    B302:
        if ((w9 & (1UL << 0)) != 0) goto B199;

    B198:
        UnresolvedCall();

    B199:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B234;
        MasterDataManager.GetMasterVirtualLiveBackgroundMusic(/* … */);
        if (x0 == 0) goto B205;
        if (x8 == 0) goto B234;
        if (x8 == 0) goto B205;
        if (x8 == 0) goto B234;
        Core.VirtualLive.MusicPlayStack.Add(/* … */);

    B205:
        if (x0 == 0) goto B234;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B207:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B215;
        if ((w9 & (1UL << 0)) != 0) goto B303;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B212;
        goto B213;

    B303:
        if ((w9 & (1UL << 0)) != 0) goto B213;

    B212:
        UnresolvedCall();

    B213:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B305;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        goto B207;

    B215:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B216:
        if (x8 == 0) goto B234;
        if (x0 == 0) goto B234;
        Core.VirtualLive.MusicVideoManager.BindClipObjects(/* … */);
        Core.VirtualLive.LiveState.BindingAction(/* … */);
        if (x8 == 0) goto B234;
        if (x0 == 0) goto B234;
        Core.VirtualLive.AvatarManager.StartAdjustRhythm(/* … */);
        if (w8 != 0) goto B222;
        UnresolvedCall();

    B222:
        AssetBundleNames.GetVirtualLivePerformerSeBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B234;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B226;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B234;
        SoundManager.LoadSoundBundle(/* … */);

    B226:
        if (x8 == 0) goto B234;
        if (x0 == 0) goto B234;
        ScreenLayerVirtualLiveFrontView.SetActiveItemSelector(/* … */);
        if (x8 == 0) goto B234;
        if (x8 == 0) goto B234;
        if (x8 == 0) goto B234;
        if (x0 == 0) goto B233;
        Core.VirtualLive.AutoOtherRoomAction.SetPlay(/* … */);

    B233:
        return;

    B234:
        UnresolvedCall();

    B304:
        UnresolvedCall();

    B305:
        UnresolvedCall();
        goto B239;
        goto B239;
        goto B239;

    B239:
        // cmp w1, #1
        if (ArmCondition.NE) goto B308;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B216;
        UnresolvedCall();

    B308:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Pause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.StopBGM(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void PreLoad(int index, LivePerformanceManager manager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B58:
        Core.VirtualLive.StateBase.PreLoad(/* … */);
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        AssetBundleNames.GetLiveMusicName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        SoundManager.LoadSoundBundle(/* … */);

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        CP.CRI.CriCore<object>.GetCueInfos(/* … */);
        if (x0 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B18;

    B17:
        // cmp x22, x8
        if (ArmCondition.GE) goto B23;

    B18:
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        System.String.Concat(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B41;
        // fcmp s0, s1
        goto B17;

    B23:
        // cmp x9, #0
        if (ArmCondition.GT) goto B34;
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B28:
        if (w8 == 0) goto B39;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);

    B34:
        if (x8 == 0) goto B41;
        if (x8 == 0) goto B41;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        Live.MusicScoreFactory.Create(/* … */);
        TailCall(Unresolved);

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B41:
        UnresolvedCall();
    }

    public void Resume(long timeMs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        System.String.Concat(/* … */);
        if (x21 == 0) goto B19;
        SoundManager.PlayVRBGM(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B18;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        goto B8;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Skip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Uninit(bool exit = false)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        SoundManager.StopBGM(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Core.VirtualLive.MusicVideoManager.ReleaseClipObjects(/* … */);
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B7:
        UnityEngine.Object.Destroy(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B59;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Core.VirtualLive.AvatarManager.EndAdjustRhythm(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B82;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B24;

    B82:
        UnresolvedCall();
        CallIndirect(x9);
        if (x9 != 0) goto B29;
        goto B56;

    B83:
        CallIndirect(x9);
        if (x9 == 0) goto B56;

    B29:
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Core.VirtualLive.MusicVideoManager.UnbindObjects(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B85;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B35;

    B85:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B40;
        goto B56;

    B86:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B40:
        CallIndirect(x9);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B88;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B43;

    B88:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B48;
        goto B56;

    B89:
        CallIndirect(x9);
        if (x8 == 0) goto B56;

    B48:

    B49:
        if (x8 == 0) goto B56;
        // cmp x20, x8
        if (ArmCondition.GE) goto B67;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        // cmp x20, x9
        if (ArmCondition.HS) goto B58;
        if (x0 == 0) goto B56;
        AssetManager.Dispose(/* … */);
        if (x8 != 0) goto B49;

    B56:
        UnresolvedCall();

    B67:
        UnityEngine.Resources.UnloadUnusedAssets(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Core.VirtualLive.FarAvatarGroup.ResetPenlightVisibleOverride(/* … */);
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B91;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B74;

    B91:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B79;
        goto B56;

    B92:
        CallIndirect(x9);
        if (x0 == 0) goto B56;

    B79:
        SekaiGlobalSpotLight.Reset(/* … */);
        return;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        goto B93;
        goto B93;
        goto B93;
        goto B93;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public BaseVirtualLiveData get_LiveDate()
    {
        return Result();
    }

    public Nullable<int> get_StageId()
    {
        return Result();
    }

    private void set_StageId(Nullable<int> value)
    {
        return;
    }

}
