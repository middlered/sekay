// Sekai.MCData
namespace Sekai;

class MCData
{
    public MCData(MasterVirtualLiveSetlist setlist)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override List<string> GetDownloadAssetBundleNameList()
    {
        // Generated implementations: 7, 552 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B4:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetVirtualLivePerformerSeBundleName(/* … */);
        if (x19 == 0) goto B341;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B341;
        // cmp x8, #0
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetVirtualLivePerformerVoiceBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B341;
        Core.VirtualLive.MasterOfCeremonyData.GetEventArray(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B341;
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
        if (x21 == 0) goto B327;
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
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x21 == 0) goto B328;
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
        if (x0 == 0) goto B329;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        AssetBundleNames.GetVirtualLivePerformerBGMBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B21;

    B40:
        if (x22 == 0) goto B48;

    B41:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);

    B48:
        if (x21 != 0) goto B346;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B51;
        if (w23 != 0) goto B326;

    B51:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B54;
        if (x22 != 0) goto B58;
        goto B55;

    B54:
        UnresolvedCall();
        if (x22 != 0) goto B58;

    B55:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B341;
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        goto B65;

    B64:

    B65:
        CallIndirect(x8);

    B66:
        if (x21 == 0) goto B330;
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        goto B73;

    B72:

    B73:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        if (x21 == 0) goto B331;
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B81;

    B80:

    B81:
        CallIndirect(x8);
        if (x0 == 0) goto B332;
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        AssetBundleNames.GetVirtualLivePerformerMotionBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B66;

    B85:
        if (x22 == 0) goto B93;

    B86:
        if (x9 == 0) goto B90;

    B88:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B88;

    B90:
        UnresolvedCall();
        goto B92;

    B91:

    B92:
        CallIndirect(x8);

    B93:
        if (x21 != 0) goto B346;
        // cmp w23, #0xa
        if (ArmCondition.EQ) goto B96;
        if (w23 != 0) goto B326;

    B96:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B99;
        if (x22 != 0) goto B103;
        goto B100;

    B99:
        UnresolvedCall();
        if (x22 != 0) goto B103;

    B100:
        if (w9 != 0) goto B102;
        UnresolvedCall();

    B102:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B103:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B341;
        if (x9 == 0) goto B108;

    B106:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B109;
        if (ArmCondition.NE) goto B106;

    B108:
        UnresolvedCall();
        goto B110;

    B109:

    B110:
        CallIndirect(x8);

    B111:
        if (x21 == 0) goto B333;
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
        if ((w0 & (1UL << 0)) == 0) goto B130;
        if (x21 == 0) goto B334;
        if (x9 == 0) goto B124;

    B122:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B125;
        if (ArmCondition.NE) goto B122;

    B124:
        UnresolvedCall();
        goto B126;

    B125:

    B126:
        CallIndirect(x8);
        if (x0 == 0) goto B335;
        if (w8 != 0) goto B129;
        UnresolvedCall();

    B129:
        AssetBundleNames.GetVirtualLivePerformerMotionBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B111;

    B130:
        if (x22 == 0) goto B138;

    B131:
        if (x9 == 0) goto B135;

    B133:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B136;
        if (ArmCondition.NE) goto B133;

    B135:
        UnresolvedCall();
        goto B137;

    B136:

    B137:
        CallIndirect(x8);

    B138:
        if (x21 != 0) goto B346;
        // cmp w23, #0xe
        if (ArmCondition.EQ) goto B141;
        if (w23 != 0) goto B326;

    B141:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B143;
        UnresolvedCall();

    B143:
        if (x22 != 0) goto B147;
        if (w9 != 0) goto B146;
        UnresolvedCall();

    B146:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B147:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B341;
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
        if (x21 == 0) goto B336;
        if (x9 == 0) goto B160;

    B158:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B161;
        if (ArmCondition.NE) goto B158;

    B160:
        UnresolvedCall();
        goto B162;

    B161:

    B162:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B174;
        if (x21 == 0) goto B337;
        if (x9 == 0) goto B168;

    B166:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B169;
        if (ArmCondition.NE) goto B166;

    B168:
        UnresolvedCall();
        goto B170;

    B169:

    B170:
        CallIndirect(x8);
        if (x0 == 0) goto B338;
        if (w8 != 0) goto B173;
        UnresolvedCall();

    B173:
        AssetBundleNames.GetVirtualLivePerformerMotionBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B155;

    B174:
        if (x22 == 0) goto B182;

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

    B182:
        if (x21 != 0) goto B346;
        // cmp w23, #0x12
        if (ArmCondition.EQ) goto B185;
        if (w23 != 0) goto B326;

    B185:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B187;
        UnresolvedCall();

    B187:
        if (x22 != 0) goto B191;
        if (w9 != 0) goto B190;
        UnresolvedCall();

    B190:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B191:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B341;
        if (x9 == 0) goto B196;

    B194:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B197;
        if (ArmCondition.NE) goto B194;

    B196:
        UnresolvedCall();
        goto B198;

    B197:

    B198:
        CallIndirect(x8);
        if (x0 == 0) goto B218;

    B200:
        if (x9 == 0) goto B204;

    B202:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B205;
        if (ArmCondition.NE) goto B202;

    B204:
        UnresolvedCall();
        goto B206;

    B205:

    B206:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B219;
        if (x21 == 0) goto B340;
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
        if (x0 == 0) goto B339;
        if (w8 != 0) goto B217;
        UnresolvedCall();

    B217:
        AssetBundleNames.GetVirtualLivePerformerFacialBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x21 != 0) goto B200;

    B218:
        UnresolvedCall();
        goto B348;

    B219:
        if (x22 == 0) goto B227;

    B220:
        if (x9 == 0) goto B224;

    B222:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B225;
        if (ArmCondition.NE) goto B222;

    B224:
        UnresolvedCall();
        goto B226;

    B225:

    B226:
        CallIndirect(x8);

    B227:
        if (x21 != 0) goto B346;
        // cmp w23, #0x16
        if (ArmCondition.EQ) goto B230;
        if (w23 != 0) goto B326;

    B230:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B232;
        UnresolvedCall();

    B232:
        if (x22 != 0) goto B236;
        if (w9 != 0) goto B235;
        UnresolvedCall();

    B235:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B236:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B341;
        if (x9 == 0) goto B241;

    B239:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B242;
        if (ArmCondition.NE) goto B239;

    B241:
        UnresolvedCall();
        goto B243;

    B242:

    B243:
        CallIndirect(x8);

    B244:
        if (x21 == 0) goto B342;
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
        if ((w0 & (1UL << 0)) == 0) goto B263;
        if (x21 == 0) goto B343;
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
        if (x0 == 0) goto B344;
        if (w8 != 0) goto B262;
        UnresolvedCall();

    B262:
        AssetBundleNames.GetStageObjectBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B244;

    B263:
        if (x22 == 0) goto B271;

    B264:
        if (x9 == 0) goto B268;

    B266:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B269;
        if (ArmCondition.NE) goto B266;

    B268:
        UnresolvedCall();
        goto B270;

    B269:

    B270:
        CallIndirect(x8);

    B271:
        if (x21 != 0) goto B346;
        // cmp w23, #0x1a
        if (ArmCondition.EQ) goto B274;
        if (w23 != 0) goto B326;

    B274:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B276;
        UnresolvedCall();

    B276:
        if (x21 != 0) goto B280;
        if (w9 != 0) goto B279;
        UnresolvedCall();

    B279:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B280:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B282;
        UnresolvedCall();

    B282:
        if (x21 != 0) goto B286;
        if (w9 != 0) goto B285;
        UnresolvedCall();

    B285:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B286:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B341;
        if (x9 == 0) goto B291;

    B289:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B292;
        if (ArmCondition.NE) goto B289;

    B291:
        UnresolvedCall();
        goto B293;

    B292:

    B293:
        CallIndirect(x8);

    B294:
        if (x20 == 0) goto B345;
        if (x9 == 0) goto B299;

    B297:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B300;
        if (ArmCondition.NE) goto B297;

    B299:
        UnresolvedCall();
        goto B301;

    B300:

    B301:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B312;
        if (x20 == 0) goto B347;
        if (x9 == 0) goto B307;

    B305:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B308;
        if (ArmCondition.NE) goto B305;

    B307:
        UnresolvedCall();
        goto B309;

    B308:

    B309:
        CallIndirect(x8);
        if (w8 != 0) goto B311;
        UnresolvedCall();

    B311:
        AssetBundleNames.GetVirtualLivePerformerEffectBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B294;

    B312:
        if (x21 == 0) goto B320;

    B313:
        if (x9 == 0) goto B317;

    B315:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B318;
        if (ArmCondition.NE) goto B315;

    B317:
        UnresolvedCall();
        goto B319;

    B318:

    B319:
        CallIndirect(x8);

    B320:
        if (x20 != 0) goto B349;
        // cmp w22, #0x1f
        if (ArmCondition.EQ) goto B323;
        if (w22 != 0) goto B326;

    B323:
        if (w8 != 0) goto B325;
        UnresolvedCall();

    B325:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B326:
        return Result();

    B327:
        UnresolvedCall();
        goto B348;

    B328:
        UnresolvedCall();
        goto B348;

    B329:
        UnresolvedCall();
        goto B348;

    B330:
        UnresolvedCall();
        goto B348;

    B331:
        UnresolvedCall();
        goto B348;

    B332:
        UnresolvedCall();
        goto B348;

    B333:
        UnresolvedCall();
        goto B348;

    B334:
        UnresolvedCall();
        goto B348;

    B335:
        UnresolvedCall();
        goto B348;

    B336:
        UnresolvedCall();
        goto B348;

    B337:
        UnresolvedCall();
        goto B348;

    B338:
        UnresolvedCall();
        goto B348;

    B339:
        UnresolvedCall();
        goto B348;

    B340:
        UnresolvedCall();
        goto B348;

    B341:
        UnresolvedCall();

    B342:
        UnresolvedCall();
        goto B348;

    B343:
        UnresolvedCall();
        goto B348;

    B344:
        UnresolvedCall();
        goto B348;

    B345:
        UnresolvedCall();
        goto B348;

    B346:
        UnresolvedCall();

    B347:
        UnresolvedCall();

    B348:

    B349:
        UnresolvedCall();
        goto B363;
        goto B375;
        goto B387;
        goto B363;
        goto B363;
        goto B363;
        goto B363;
        goto B399;
        goto B375;
        goto B375;
        goto B375;
        goto B375;
        goto B375;
        goto B363;

    B363:
        // cmp w1, #1
        if (ArmCondition.NE) goto B367;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B313;
        goto B320;

    B367:
        UnresolvedCall();
        goto B432;
        goto B410;
        goto B387;
        goto B387;
        goto B387;
        goto B387;
        goto B387;
        goto B375;

    B375:
        // cmp w1, #1
        if (ArmCondition.NE) goto B379;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B264;
        goto B271;

    B379:
        UnresolvedCall();
        goto B432;
        goto B421;
        goto B399;
        goto B399;
        goto B399;
        goto B399;
        goto B399;
        goto B387;

    B387:
        // cmp w1, #1
        if (ArmCondition.NE) goto B391;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B220;
        goto B227;

    B391:
        UnresolvedCall();
        goto B432;
        goto B427;
        goto B410;
        goto B410;
        goto B410;
        goto B410;
        goto B410;
        goto B399;

    B399:
        // cmp w1, #1
        if (ArmCondition.NE) goto B403;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B175;
        goto B182;

    B403:
        UnresolvedCall();
        goto B432;
        goto B421;
        goto B421;
        goto B421;
        goto B421;
        goto B421;
        goto B410;

    B410:
        // cmp w1, #1
        if (ArmCondition.NE) goto B414;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B131;
        goto B138;

    B414:
        UnresolvedCall();
        goto B432;
        goto B427;
        goto B427;
        goto B427;
        goto B427;
        goto B427;
        goto B421;

    B421:
        // cmp w1, #1
        if (ArmCondition.NE) goto B425;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B86;
        goto B93;

    B425:
        UnresolvedCall();
        goto B432;
        goto B427;

    B427:
        // cmp w1, #1
        if (ArmCondition.NE) goto B431;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B41;
        goto B48;

    B431:
        UnresolvedCall();

    B432:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Setup()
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
        UnresolvedCall();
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
        CallConstructor<Core.VirtualLive.StageModelData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLivePerformerScenarioBundleName(/* … */);
        if (x8 == 0) goto B29;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x8 == 0) goto B29;
        System.String.Concat(/* … */);
        TailCall(Sekai.BaseVirtualLiveData.LogError);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        if (x0 == 0) goto B29;
        Core.VirtualLive.MasterOfCeremonyData.GetEventArray(/* … */);
        if (w8 == 0) goto B17;
        if (x21 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B29:
        UnresolvedCall();
    }

    public MasterOfCeremonyData get_MasterOfCeremonyData()
    {
        return Result();
    }

    private void set_MasterOfCeremonyData(MasterOfCeremonyData value)
    {
        TailCall(Unresolved);
    }

}
