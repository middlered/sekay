// Sekai.Live.StageNode
namespace Sekai.Live;

class StageNode
{
    public StageNode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(NodeBase..ctor);
    }

    private void BindControlGroup(GameObject stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        CallIndirect(x9);
        if (x21 == 0) goto B10;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public override void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B312;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B312:
        if (x24 == 0) goto B172;
        if ((w12 & (1UL << 0)) == 0) goto B5;
        Core.StageFactory.CreateOverrideTextureDict(/* … */);
        goto B315;

    B5:

    B315:
        if (x8 == 0) goto B173;
        UnresolvedCall();
        if (x8 == 0) goto B174;
        UnresolvedCall();
        if (x8 == 0) goto B175;
        if (x0 == 0) goto B267;
        // cmp w9, #1
        if (ArmCondition.LT) goto B316;

    B259:
        if (x11 == 0) goto B366;
        if (x11 == 0) goto B201;
        // cmp w10, w12
        if (ArmCondition.HS) goto B168;
        // cmp w9, w10
        if (ArmCondition.NE) goto B259;

    B316:
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B32;

    B375:
        // cmp x19, x9
        if (ArmCondition.GE) goto B320;
        // cmp x19, x9
        if (ArmCondition.GE) goto B320;
        UnresolvedCall();
        CallConstructor<Core.CharacterAdjuster.CharacterAdjustData>(/* … */);
        if (x28 == 0) goto B377;
        UnresolvedCall();
        if (x0 == 0) goto B171;

    B377:
        // cmp x19, x8
        if (ArmCondition.HS) goto B169;
        UnresolvedCall();
        if (x8 != 0) goto B375;

    B27:
        UnresolvedCall();
        goto B308;

    B267:
        // cmp w9, #1
        if (ArmCondition.GE) goto B196;
        if (x8 == 0) goto B27;
        // cmp w8, #0
        if (ArmCondition.LE) goto B320;
        UnresolvedCall();
        goto B308;

    B32:
        // cmp w9, #1
        if (ArmCondition.LT) goto B320;
        // cmp w9, #1
        if (ArmCondition.GE) goto B204;

    B320:
        if ((w8 & (1UL << 0)) != 0) goto B378;
        UnresolvedCall();

    B378:
        if (x21 == 0) goto B176;
        // cmp w9, #1
        if (ArmCondition.NE) goto B334;
        if ((w8 & (1UL << 0)) != 0) goto B380;
        UnresolvedCall();
        if (x21 == 0) goto B197;

    B380:
        if ((w8 & (1UL << 0)) != 0) goto B382;
        UnresolvedCall();

    B382:
        if (x0 == 0) goto B185;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x8 == 0) goto B328;
        if ((w8 & (1UL << 0)) != 0) goto B335;

    B328:
        Core.StageFactory.LoadBaseStage(/* … */);
        if (x8 == 0) goto B330;
        Core.StageFactory.OverrideStageTextures(/* … */);

    B330:
        CallIndirect(x9);
        if (x0 == 0) goto B183;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B184;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Live.StageNode.BindControlGroup(/* … */);
        Core.CharacterAdjuster.AdjustGameObjects(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B338;
        _ = UnityEngine.GameObject.transform;
        goto B337;

    B334:
        if ((w8 & (1UL << 0)) == 0) goto B328;

    B335:
        if ((w8 & (1UL << 0)) == 0) goto B340;

    B337:
        Core.StageFactory.LoadLensFlareManager(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B272;
        goto B344;

    B338:
        if ((w8 & (1UL << 0)) != 0) goto B272;
        goto B344;

    B340:
        if ((w8 & (1UL << 0)) == 0) goto B344;

    B272:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x9 == 0) goto B186;
        if (x10 == 0) goto B187;
        if (x10 == 0) goto B188;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if (x9 == 0) goto B198;

    B41:
        if (x8 == 0) goto B189;
        if (x0 == 0) goto B190;
        _ = UnityEngine.Component.transform;
        Core.StageFactory.LoadHeightFog(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B344;
        if (x0 == 0) goto B199;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B344;
        CallIndirect(x9);
        if (x0 == 0) goto B202;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B203;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B344:
        _ = Rendering.PlanarReflectionPass.Instance;
        if (x0 == 0) goto B177;
        _ = Rendering.PlanarReflectionPass.Instance;
        if (x0 == 0) goto B178;
        Rendering.PlanarReflectionPass.SetShaderEnableKeyword(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B60;
        _ = Rendering.PlanarReflectionPass.Instance;
        if (x0 == 0) goto B191;

    B60:
        _ = Rendering.EffectDistortionManager.Instance;
        if (x0 == 0) goto B179;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        goto B65;

    B63:
        Core.StageFactory.LoadStageDecorations(/* … */);
        if (x8 == 0) goto B192;

    B65:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B77;
        Core.StageFactory.LoadStageDecorations(/* … */);
        if (x0 == 0) goto B364;
        if ((w8 & (1UL << 0)) == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B69:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B76;
        if ((w9 & (1UL << 0)) != 0) goto B284;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B74;
        goto B75;

    B284:
        if ((w9 & (1UL << 0)) != 0) goto B75;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        Core.StageFactory.OverrideStageTextures(/* … */);
        goto B69;

    B76:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B77:
        if (x0 == 0) goto B180;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B290;

    B80:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.CharacterAdjuster.AdjustGameObjects(/* … */);
        CallIndirect(x9);
        if (x26 == 0) goto B166;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B165;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B349;
        if (x28 != 0) goto B89;
        goto B86;

    B349:
        UnresolvedCall();
        if (x28 != 0) goto B89;

    B86:
        if (w9 != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B89:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B164;
        // cmp w8, #1
        if (ArmCondition.LT) goto B96;

    B92:
        CallIndirect(x9);
        if (x28 == 0) goto B160;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B159;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B161;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B92;

    B96:
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B167;
        // cmp w9, #1
        if (ArmCondition.LT) goto B102;

    B287:
        // cmp w8, w9
        if (ArmCondition.HS) goto B163;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B162;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B287;

    B102:
        Live.StageNode.BindControlGroup(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B80;

    B290:
        if ((w8 & (1UL << 0)) == 0) goto B124;
        if (x0 == 0) goto B356;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B106;
        goto B105;

    B356:
        if (w8 != 0) goto B106;

    B105:
        UnresolvedCall();

    B106:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B358;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B108:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B118;
        if ((w9 & (1UL << 0)) != 0) goto B292;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B113;
        goto B114;

    B292:
        if ((w9 & (1UL << 0)) != 0) goto B114;

    B113:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B170;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B108;

    B118:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B358:
        if (w8 != 0) goto B121;
        UnresolvedCall();

    B121:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B124;
        CallIndirect(x9);
        if (x0 == 0) goto B303;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B124:
        if (w8 != 0) goto B360;
        UnresolvedCall();

    B360:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B363;
        if (w8 != 0) goto B362;
        UnresolvedCall();

    B362:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B363:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B128;

    B244:

    B127:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B128:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B136;
        if ((w9 & (1UL << 0)) != 0) goto B294;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B133;
        goto B134;

    B294:
        if ((w9 & (1UL << 0)) != 0) goto B134;

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B127;
        UnresolvedCall();
        goto B244;

    B136:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B295:
        if ((w8 & (1UL << 0)) == 0) goto B296;
        if (w8 != 0) goto B140;
        UnresolvedCall();

    B140:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B296:
        if ((w8 & (1UL << 0)) == 0) goto B384;
        if (w8 != 0) goto B144;
        UnresolvedCall();

    B144:
        CP.GameObjectUtility.ChangeLayer(/* … */);

    B384:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B301;
        if ((w8 & (1UL << 0)) != 0) goto B385;
        UnresolvedCall();

    B385:
        if (x8 == 0) goto B393;
        if (x19 == 0) goto B395;
        UnresolvedCall();
        if (x0 == 0) goto B396;
        // cmp w21, w8
        if (ArmCondition.HS) goto B365;
        goto B392;

    B301:
        if ((w8 & (1UL << 0)) != 0) goto B390;
        UnresolvedCall();

    B390:
        if (x8 == 0) goto B394;

    B392:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B182;
        return;

    B159:
        UnresolvedCall();
        goto B308;

    B160:
        UnresolvedCall();
        goto B308;

    B161:
        UnresolvedCall();
        goto B308;

    B162:
        UnresolvedCall();
        goto B308;

    B163:
        UnresolvedCall();
        goto B308;

    B164:
        UnresolvedCall();
        goto B308;

    B165:
        UnresolvedCall();
        goto B308;

    B166:
        UnresolvedCall();
        goto B308;

    B167:
        UnresolvedCall();
        goto B308;

    B168:
        UnresolvedCall();
        goto B308;

    B169:
        UnresolvedCall();
        goto B308;

    B170:
        UnresolvedCall();
        goto B308;

    B171:
        UnresolvedCall();
        UnresolvedCall();
        goto B308;

    B172:
        UnresolvedCall();

    B173:
        UnresolvedCall();
        goto B308;

    B174:
        UnresolvedCall();
        goto B308;

    B175:
        UnresolvedCall();
        goto B308;

    B176:
        UnresolvedCall();
        goto B308;

    B177:
        UnresolvedCall();
        goto B308;

    B178:
        UnresolvedCall();
        goto B308;

    B179:
        UnresolvedCall();
        goto B308;

    B180:
        UnresolvedCall();
        goto B308;

    B182:
        UnresolvedCall();

    B183:
        UnresolvedCall();
        goto B308;

    B184:
        UnresolvedCall();
        goto B308;

    B185:
        UnresolvedCall();
        goto B308;

    B186:
        UnresolvedCall();
        goto B308;

    B187:
        UnresolvedCall();
        goto B308;

    B188:
        UnresolvedCall();
        goto B308;

    B189:
        UnresolvedCall();
        goto B308;

    B190:
        UnresolvedCall();
        goto B308;

    B191:
        UnresolvedCall();
        goto B308;

    B192:
        UnresolvedCall();
        goto B308;

    B364:
        UnresolvedCall();
        goto B308;

    B393:
        UnresolvedCall();
        goto B308;

    B394:
        UnresolvedCall();
        goto B308;

    B395:
        UnresolvedCall();
        goto B308;

    B396:
        UnresolvedCall();
        UnresolvedCall();
        goto B308;

    B365:
        UnresolvedCall();
        goto B308;

    B196:
        if (x8 != 0) goto B200;

    B366:
        UnresolvedCall();
        goto B308;

    B197:
        UnresolvedCall();
        goto B308;

    B198:
        UnresolvedCall();
        goto B308;

    B199:
        UnresolvedCall();
        goto B308;

    B303:
        UnresolvedCall();
        goto B308;

    B200:
        if (x8 != 0) goto B205;

    B201:
        UnresolvedCall();
        goto B308;

    B204:
        UnresolvedCall();
        CallConstructor<Core.CharacterAdjuster.CharacterAdjustData>(/* … */);
        UnresolvedCall();
        goto B308;

    B202:
        UnresolvedCall();
        goto B308;

    B203:
        UnresolvedCall();
        goto B308;

    B205:
        UnresolvedCall();
        goto B308;
        goto B212;
        goto B212;
        goto B212;
        goto B212;
        goto B212;
        goto B218;

    B212:
        // cmp w1, #1
        if (ArmCondition.NE) goto B368;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B358;
        UnresolvedCall();
        goto B308;

    B368:
        UnresolvedCall();
        goto B372;
        goto B218;

    B218:
        // cmp w1, #1
        if (ArmCondition.NE) goto B371;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B77;
        UnresolvedCall();
        goto B308;

    B371:
        UnresolvedCall();

    B372:
        UnresolvedCall();
        goto B306;
        goto B306;

    B306:
        // cmp w1, #1
        if (ArmCondition.NE) goto B309;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B295;
        UnresolvedCall();

    B308:

    B309:
        UnresolvedCall();
        UnresolvedCall();
        if (w1 == 0) goto B311;
        UnresolvedCall();

    B311:
        UnresolvedCall();
    }

    public override void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData, MusicVideoData parentMvData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if (x19 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B8:
        if (w8 == 0) goto B22;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        goto B19;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        if (x22 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        CallConstructor<Core.StageInfo>(/* … */);
        UnresolvedCall();

    B19:
        CallIndirect(x9);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private void SetupStageDecoration(StageInfo stageInfo, StageDecorationInfo[] stageDecorationInfos, List<GameObject> stageDecorationObjs, Dictionary<string, Texture2D> overrideTextureDict, bool overrideTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (w24 == 0) goto B10;
        if (ArmCondition.LT) goto B13;
        goto B17;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x24, x8
        if (ArmCondition.GE) goto B13;

    B17:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        Core.StageFactory.LoadStageDecoration(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        Core.StageFactory.OverrideStageTextures(/* … */);
        goto B7;

    B10:
        if (ArmCondition.LT) goto B13;

    B12:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        Core.StageFactory.LoadStageDecoration(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B12;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        NodeBase.Unload(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B15:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B18;

    B7:
        TailCall(Sekai.Rendering.EffectDistortionManager.Dispose);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B9:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B18:
        Scripts.Core.Common.Setup3D.SetupFlipBookProjectorUtility.ResetFlipBookProjector(/* … */);
        TailCall(Sekai.Rendering.EffectDistortionManager.Dispose);
    }

    public override string get_NodeName()
    {
        return Result();
    }

    protected override Dictionary<string, Object> get_TimelineBindingObject()
    {
        return Result();
    }

    protected override void set_TimelineBindingObject(Dictionary<string, Object> value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
