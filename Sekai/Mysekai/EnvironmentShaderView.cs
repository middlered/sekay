// Sekai.Mysekai.EnvironmentShaderView
namespace Sekai.Mysekai;

class EnvironmentShaderView
{
    public EnvironmentShaderView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static void BlendAdditiveColor(ref Color color, Color addColor, float intensity)
    {
        // fcmp s4, #0.0
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        UnityEngine.Mathf.LinearToGammaSpace(/* … */);
        return;
    }

    public void OnUpdate()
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
        if (x8 != 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B28;

    B6:
        if (x8 == 0) goto B419;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B19;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        if (x8 != 0) goto B17;
        goto B419;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B17:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B60;

    B20:
        if (w8 == 0) goto B61;

    B21:
        if (x8 != 0) goto B282;
        goto B419;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B26:
        if (x8 != 0) goto B38;
        goto B419;

    B28:
        if (x8 == 0) goto B274;
        if ((w8 & (1UL << 0)) == 0) goto B275;

    B30:
        if (w8 == 0) goto B276;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TailCall(CP.LogUtility.LogError);

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B37:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B38:
        if (x8 == 0) goto B419;
        if (x0 == 0) goto B419;
        Mysekai.Data.LightSettingsData.GetLightDirection(/* … */);
        if (w9 == 0) goto B281;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;
        goto B47;

    B281:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B44:
        if (x8 == 0) goto B419;
        if (x0 == 0) goto B419;
        Mysekai.Data.LightSettingsData.GetLightDirection(/* … */);
        UnityEngine.Vector3.Slerp(/* … */);

    B47:
        if (x21 == 0) goto B419;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B419;
        UnityEngine.Transform.set_forward(/* … */);
        if (w8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B51:
        if (w8 == 0) goto B56;

    B52:
        if (x8 != 0) goto B57;
        goto B419;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B52;

    B56:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B57:
        if (x8 == 0) goto B419;
        // cmp w8, #2
        if (ArmCondition.HS) goto B278;
        UnityEngine.Light.set_shadows(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B60:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B61:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B282:
        if (w9 == 0) goto B288;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B74;

    B62:
        if (w8 == 0) goto B293;

    B284:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B300;
        if (x0 == 0) goto B419;
        if (w8 == 0) goto B294;
        if ((w8 & (1UL << 0)) == 0) goto B104;

    B66:
        if (w8 == 0) goto B105;

    B101:
        if (x8 != 0) goto B295;
        goto B419;

    B288:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B62;

    B74:
        if ((w8 & (1UL << 0)) == 0) goto B78;
        if (w8 == 0) goto B79;

    B76:
        if (x8 != 0) goto B80;
        goto B419;

    B78:
        UnresolvedCall();
        if (w8 != 0) goto B76;

    B79:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B80:
        if (x8 == 0) goto B419;
        if (w9 == 0) goto B291;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B85;
        goto B292;

    B291:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B292;

    B85:
        if (x8 == 0) goto B419;
        // cmp x8, #0

    B292:
        if (x21 == 0) goto B419;
        if (x22 == 0) goto B419;
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        Mysekai.EnvironmentShaderView.BlendAdditiveColor(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        Mysekai.EnvironmentShaderView.BlendAdditiveColor(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        if (x8 == 0) goto B419;
        if (x0 == 0) goto B419;
        Mysekai.SiteTreasureShadowViewModel.Blit(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        if (w8 != 0) goto B284;

    B293:
        UnresolvedCall();
        goto B284;

    B294:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B66;

    B104:
        UnresolvedCall();
        if (w8 != 0) goto B101;

    B105:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B295:
        if ((w8 & (1UL << 0)) != 0) goto B297;
        UnresolvedCall();

    B297:
        if (w8 != 0) goto B299;
        UnresolvedCall();

    B299:

    B300:
        if (w9 == 0) goto B307;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B110;

    B302:
        if (w8 == 0) goto B315;

    B303:
        if ((w8 & (1UL << 0)) == 0) goto B172;

    B304:
        if (w8 == 0) goto B316;

    B305:
        if ((w8 & (1UL << 0)) == 0) goto B227;
        goto B240;

    B307:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B302;

    B110:
        if (x8 == 0) goto B419;
        if (x22 == 0) goto B419;
        if (w8 == 0) goto B335;
        if ((w8 & (1UL << 0)) == 0) goto B336;

    B113:
        if (w8 == 0) goto B337;

    B309:
        if ((w8 & (1UL << 0)) != 0) goto B311;
        UnresolvedCall();

    B311:
        if (w8 != 0) goto B313;
        UnresolvedCall();

    B313:
        Mysekai.Data.MysekaiGraphicsConfig.Object3DPreviewLightSettingsData.GetLightDirection(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B145;
        UnresolvedCall();

    B145:
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        if (w8 != 0) goto B303;

    B315:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B304;

    B172:
        UnresolvedCall();
        if (w8 != 0) goto B305;

    B316:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B240;

    B227:
        if ((w8 & (1UL << 0)) == 0) goto B231;
        if (w8 == 0) goto B232;

    B229:
        if (x8 != 0) goto B233;
        goto B419;

    B231:
        UnresolvedCall();
        if (w8 != 0) goto B229;

    B232:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B233:
        if (w8 == 0) goto B239;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B240;

    B235:
        if ((w8 & (1UL << 0)) == 0) goto B258;
        if (w8 == 0) goto B259;

    B237:
        if (x8 != 0) goto B260;
        goto B419;

    B239:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B235;

    B240:
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B318;

    B317:
        UnresolvedCall();

    B318:
        if (w8 == 0) goto B320;
        if (x8 != 0) goto B321;
        goto B419;

    B320:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B321:
        if (w9 == 0) goto B324;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B325;
        goto B327;

    B324:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B327;

    B325:
        if (w9 == 0) goto B338;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B339;

    B327:
        if (w9 == 0) goto B346;

    B328:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B347;

    B329:
        if (w8 == 0) goto B351;

    B330:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B352;

    B331:
        if ((w8 & (1UL << 0)) == 0) goto B356;

    B332:
        if (w8 == 0) goto B357;

    B333:
        if (x8 != 0) goto B358;
        goto B419;

    B335:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B113;

    B336:
        UnresolvedCall();
        if (w8 != 0) goto B309;

    B337:
        UnresolvedCall();
        goto B309;

    B338:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B327;

    B339:
        if ((w8 & (1UL << 0)) == 0) goto B266;
        if (w8 == 0) goto B267;

    B341:
        if (x8 != 0) goto B268;
        goto B419;

    B258:
        UnresolvedCall();
        if (w8 != 0) goto B237;

    B259:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B260:
        if (x8 == 0) goto B419;
        if (w8 != 0) goto B263;
        UnresolvedCall();

    B263:
        if (x21 == 0) goto B419;
        UnityEngine.Shader.SetGlobalTexture(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalVectorSafe(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B317;
        goto B318;

    B266:
        UnresolvedCall();
        if (w8 != 0) goto B341;

    B267:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B268:
        if (x8 == 0) goto B419;
        if (w8 != 0) goto B177;
        UnresolvedCall();

    B177:
        if (x27 == 0) goto B419;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        if (x8 == 0) goto B419;
        if (x27 == 0) goto B419;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        if (x8 == 0) goto B419;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(/* … */);
        if (w9 != 0) goto B328;

    B346:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B329;

    B347:
        if (x8 == 0) goto B419;
        if (w8 != 0) goto B350;
        UnresolvedCall();

    B350:
        if (x21 == 0) goto B419;
        UnityEngine.Shader.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B330;

    B351:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B331;

    B352:
        if (x8 == 0) goto B419;
        if (w8 != 0) goto B355;
        UnresolvedCall();

    B355:
        if (x21 == 0) goto B419;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B332;

    B356:
        UnresolvedCall();
        if (w8 != 0) goto B333;

    B357:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B358:
        if (w9 == 0) goto B363;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B364;

    B360:
        if (w9 == 0) goto B375;

    B361:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B376;
        goto B379;

    B363:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B360;

    B364:
        if ((w8 & (1UL << 0)) == 0) goto B368;
        if (w8 == 0) goto B369;

    B366:
        if (x8 != 0) goto B370;
        goto B419;

    B368:
        UnresolvedCall();
        if (w8 != 0) goto B366;

    B369:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B370:
        if (x8 == 0) goto B419;
        if (w8 != 0) goto B373;
        UnresolvedCall();

    B373:
        if (x21 == 0) goto B419;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        if (w9 != 0) goto B361;

    B375:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B379;

    B376:
        if (x8 == 0) goto B419;
        if (x21 == 0) goto B379;
        if (w8 != 0) goto B218;
        UnresolvedCall();

    B218:
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);

    B379:
        if (w8 == 0) goto B384;
        if ((w8 & (1UL << 0)) == 0) goto B385;

    B381:
        if (w8 == 0) goto B386;

    B382:
        if ((w8 & (1UL << 0)) == 0) goto B387;
        goto B400;

    B384:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B381;

    B385:
        UnresolvedCall();
        if (w8 != 0) goto B382;

    B386:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B400;

    B387:
        if ((w8 & (1UL << 0)) == 0) goto B391;
        if (w8 == 0) goto B392;

    B389:
        if (x8 != 0) goto B393;
        goto B419;

    B391:
        UnresolvedCall();
        if (w8 != 0) goto B389;

    B392:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B393:
        if (w8 == 0) goto B399;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B400;

    B395:
        if ((w8 & (1UL << 0)) == 0) goto B404;
        if (w8 == 0) goto B405;

    B397:
        if (x8 != 0) goto B406;
        goto B419;

    B399:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B395;

    B400:
        if (w8 != 0) goto B402;
        UnresolvedCall();

    B402:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 != 0) goto B408;
        goto B419;

    B404:
        UnresolvedCall();
        if (w8 != 0) goto B397;

    B405:
        UnresolvedCall();
        if (x8 == 0) goto B419;

    B406:
        if (x8 == 0) goto B419;
        if (w8 != 0) goto B271;
        UnresolvedCall();

    B271:
        if (x21 == 0) goto B419;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        UnityEngine.Shader.SetGlobalTexture(/* … */);
        if (x8 == 0) goto B419;

    B408:
        if (x8 == 0) goto B419;
        if ((w10 & (1UL << 0)) == 0) goto B412;
        UnityEngine.Shader.EnableKeyword(/* … */);
        if (w8 != 0) goto B414;
        goto B413;

    B412:
        UnityEngine.Shader.DisableKeyword(/* … */);
        if (w8 != 0) goto B414;

    B413:
        UnresolvedCall();

    B414:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        UnityEngine.Shader.SetGlobalColor(/* … */);
        UnityEngine.Shader.SetGlobalColor(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (w9 == 0) goto B418;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B257;

    B416:
        if (x8 == 0) goto B419;
        if (w8 != 0) goto B254;
        UnresolvedCall();

    B254:
        if (x19 == 0) goto B419;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalFloat);

    B418:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B416;

    B257:
        return;

    B274:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B275:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B276:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B419:
        UnresolvedCall();

    B278:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PrepareCrossFade(EnvironmentLoadData prevData, EnvironmentLoadData nextData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        if (x0 == 0) goto B8;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        System.String.op_Equality(/* … */);
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B5;

    B8:
        UnresolvedCall();
    }

    public void SetEnvironmentData(EnvironmentLoadData environmentLoadData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        if (x0 != 0) goto B8;
        goto B30;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B12:
        if (x8 != 0) goto B16;
        goto B30;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B16:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B18:
        if (w8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B20:
        if (w8 == 0) goto B27;

    B21:
        if (x8 != 0) goto B28;
        goto B30;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B24:
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B27:
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B28:
        if (x8 == 0) goto B30;
        TailCall(UnityEngine.Shader.SetGlobalInt);

    B30:
        UnresolvedCall();
    }

    public void Setup()
    {
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        TailCall(Unresolved);
    }

    private SiteEnvironmentConfig get_CurrentConfig()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public float get_FadeProgress()
    {
        return Result();
    }

    private void set_CurrentConfig(SiteEnvironmentConfig value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void set_FadeProgress(float value)
    {
        return;
    }

}
