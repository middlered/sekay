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
        if (x8 == 0) goto B273;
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
        goto B273;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B17:
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B60;

    B20:
        if (w8 == 0) goto B61;

    B21:
        if (x8 != 0) goto B62;
        goto B273;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if (w8 == 0) goto B37;

    B26:
        if (x8 != 0) goto B38;
        goto B273;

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
        if (x8 == 0) goto B273;

    B38:
        if (x8 == 0) goto B273;
        if (x0 == 0) goto B273;
        Mysekai.Data.LightSettingsData.GetLightDirection(/* … */);
        if (w8 == 0) goto B43;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;
        goto B47;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B44:
        if (x8 == 0) goto B273;
        if (x0 == 0) goto B273;
        Mysekai.Data.LightSettingsData.GetLightDirection(/* … */);
        UnityEngine.Vector3.Slerp(/* … */);

    B47:
        if (x21 == 0) goto B273;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B273;
        UnityEngine.Transform.set_forward(/* … */);
        if (w8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B51:
        if (w8 == 0) goto B56;

    B52:
        if (x8 != 0) goto B57;
        goto B273;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B52;

    B56:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B57:
        if (x8 == 0) goto B273;
        // cmp w8, #2
        if (ArmCondition.HS) goto B278;
        UnityEngine.Light.set_shadows(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B60:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B61:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B62:
        if (w8 == 0) goto B73;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B74;

    B64:
        if (w8 == 0) goto B96;

    B65:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B97;

    B66:
        if (w8 == 0) goto B109;

    B67:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B110;

    B68:
        if (w8 == 0) goto B120;

    B69:
        if (w8 == 0) goto B121;

    B70:
        if (w8 == 0) goto B122;

    B71:
        if (w8 != 0) goto B145;
        goto B123;

    B73:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B74:
        if ((w8 & (1UL << 0)) == 0) goto B78;
        if (w8 == 0) goto B79;

    B76:
        if (x8 != 0) goto B80;
        goto B273;

    B78:
        UnresolvedCall();
        if (w8 != 0) goto B76;

    B79:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B80:
        if (x8 == 0) goto B273;
        if (w8 == 0) goto B84;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B85;
        goto B87;

    B84:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B87;

    B85:
        if (x8 == 0) goto B273;
        // cmp x8, #0

    B87:
        if (x22 == 0) goto B273;
        if (x21 == 0) goto B273;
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
        if (x8 == 0) goto B273;
        if (x0 == 0) goto B273;
        Mysekai.SiteTreasureShadowViewModel.Blit(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        Mysekai.Environment.Extension.BlendExtension.BlendWith(/* … */);
        if (w8 != 0) goto B65;

    B96:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B66;

    B97:
        if (x21 == 0) goto B273;
        if (w8 == 0) goto B103;
        if (w8 == 0) goto B104;

    B100:
        if (w8 == 0) goto B105;

    B101:
        if (x8 != 0) goto B106;
        goto B273;

    B103:
        UnresolvedCall();
        if (w8 != 0) goto B100;

    B104:
        UnresolvedCall();
        if (w8 != 0) goto B101;

    B105:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B106:
        if (w8 == 0) goto B127;
        if (w8 == 0) goto B128;

    B108:
        if (w8 != 0) goto B67;

    B109:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B68;

    B110:
        if (x8 == 0) goto B273;
        if (x22 == 0) goto B273;
        if (w8 == 0) goto B137;
        if (w8 == 0) goto B138;

    B114:
        if (w8 == 0) goto B139;

    B115:
        if (w8 == 0) goto B140;
        if (w8 == 0) goto B141;

    B117:
        Mysekai.Data.MysekaiGraphicsConfig.Object3DPreviewLightSettingsData.GetLightDirection(/* … */);
        if (w8 == 0) goto B142;
        if (w8 == 0) goto B143;

    B119:
        if (w8 != 0) goto B69;

    B120:
        UnresolvedCall();
        if (w8 != 0) goto B70;

    B121:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B122:
        UnresolvedCall();
        if (w8 != 0) goto B145;

    B123:
        if ((w8 & (1UL << 0)) == 0) goto B129;
        if (w8 == 0) goto B130;

    B125:
        if (x8 != 0) goto B131;
        goto B273;

    B127:
        UnresolvedCall();
        if (w8 != 0) goto B108;

    B128:
        UnresolvedCall();
        goto B108;

    B129:
        UnresolvedCall();
        if (w8 != 0) goto B125;

    B130:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B131:
        if (w8 == 0) goto B144;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B145;

    B133:
        if ((w8 & (1UL << 0)) == 0) goto B258;
        if (w8 == 0) goto B259;

    B135:
        if (x8 != 0) goto B260;
        goto B273;

    B137:
        UnresolvedCall();
        if (w8 != 0) goto B114;

    B138:
        UnresolvedCall();
        if (w8 != 0) goto B115;

    B139:
        UnresolvedCall();
        goto B115;

    B140:
        UnresolvedCall();
        if (w8 != 0) goto B117;

    B141:
        UnresolvedCall();
        goto B117;

    B142:
        UnresolvedCall();
        if (w8 != 0) goto B119;

    B143:
        UnresolvedCall();
        goto B119;

    B144:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B133;

    B145:
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B149;

    B148:
        UnresolvedCall();

    B149:
        if (w8 == 0) goto B152;
        if (x8 != 0) goto B153;
        goto B273;

    B152:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B153:
        if (w8 == 0) goto B156;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B157;
        goto B159;

    B156:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B159;

    B157:
        if (w8 == 0) goto B167;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B168;

    B159:
        if (w8 == 0) goto B182;

    B160:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B183;

    B161:
        if (w8 == 0) goto B188;

    B162:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B189;

    B163:
        if ((w8 & (1UL << 0)) == 0) goto B194;

    B164:
        if (w8 == 0) goto B195;

    B165:
        if (x8 != 0) goto B196;
        goto B273;

    B167:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B159;

    B168:
        if ((w8 & (1UL << 0)) == 0) goto B172;
        if (w8 == 0) goto B173;

    B170:
        if (x8 != 0) goto B174;
        goto B273;

    B172:
        UnresolvedCall();
        if (w8 != 0) goto B170;

    B173:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B174:
        if (x8 == 0) goto B273;
        if (w8 != 0) goto B177;
        UnresolvedCall();

    B177:
        if (x27 == 0) goto B273;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        if (x8 == 0) goto B273;
        if (x27 == 0) goto B273;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        if (x8 == 0) goto B273;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(/* … */);
        if (w8 != 0) goto B160;

    B182:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B161;

    B183:
        if (x8 == 0) goto B273;
        if (w8 != 0) goto B186;
        UnresolvedCall();

    B186:
        if (x21 == 0) goto B273;
        UnityEngine.Shader.SetGlobalTexture(/* … */);
        if (w8 != 0) goto B162;

    B188:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B163;

    B189:
        if (x8 == 0) goto B273;
        if (w8 != 0) goto B192;
        UnresolvedCall();

    B192:
        if (x21 == 0) goto B273;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B164;

    B194:
        UnresolvedCall();
        if (w8 != 0) goto B165;

    B195:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B196:
        if (w8 == 0) goto B201;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B202;

    B198:
        if (w8 == 0) goto B213;

    B199:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B214;
        goto B219;

    B201:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B198;

    B202:
        if ((w8 & (1UL << 0)) == 0) goto B206;
        if (w8 == 0) goto B207;

    B204:
        if (x8 != 0) goto B208;
        goto B273;

    B206:
        UnresolvedCall();
        if (w8 != 0) goto B204;

    B207:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B208:
        if (x8 == 0) goto B273;
        if (w8 != 0) goto B211;
        UnresolvedCall();

    B211:
        if (x21 == 0) goto B273;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        if (w8 != 0) goto B199;

    B213:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B219;

    B214:
        if (x8 == 0) goto B273;
        if (x21 == 0) goto B219;
        if (w8 != 0) goto B218;
        UnresolvedCall();

    B218:
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);

    B219:
        if (w8 == 0) goto B224;
        if (w8 == 0) goto B225;

    B221:
        if (w8 == 0) goto B226;

    B222:
        if (w8 != 0) goto B240;
        goto B227;

    B224:
        UnresolvedCall();
        if (w8 != 0) goto B221;

    B225:
        UnresolvedCall();
        if (w8 != 0) goto B222;

    B226:
        UnresolvedCall();
        if (w8 != 0) goto B240;

    B227:
        if ((w8 & (1UL << 0)) == 0) goto B231;
        if (w8 == 0) goto B232;

    B229:
        if (x8 != 0) goto B233;
        goto B273;

    B231:
        UnresolvedCall();
        if (w8 != 0) goto B229;

    B232:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B233:
        if (w8 == 0) goto B239;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B240;

    B235:
        if ((w8 & (1UL << 0)) == 0) goto B266;
        if (w8 == 0) goto B267;

    B237:
        if (x8 != 0) goto B268;
        goto B273;

    B239:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B235;

    B240:
        if (w8 != 0) goto B242;
        UnresolvedCall();

    B242:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x8 == 0) goto B273;

    B243:
        if (x8 == 0) goto B273;
        if ((w8 & (1UL << 0)) != 0) goto B247;
        UnityEngine.Shader.DisableKeyword(/* … */);
        if (w8 != 0) goto B249;
        goto B248;

    B247:
        UnityEngine.Shader.EnableKeyword(/* … */);
        if (w8 != 0) goto B249;

    B248:
        UnresolvedCall();

    B249:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        UnityEngine.Shader.SetGlobalColor(/* … */);
        UnityEngine.Shader.SetGlobalColor(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (w8 == 0) goto B256;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B257;

    B251:
        if (x8 == 0) goto B273;
        if (w8 != 0) goto B254;
        UnresolvedCall();

    B254:
        if (x19 == 0) goto B273;
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalFloat);

    B256:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B251;

    B257:
        return;

    B258:
        UnresolvedCall();
        if (w8 != 0) goto B135;

    B259:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B260:
        if (x8 == 0) goto B273;
        if (w8 != 0) goto B263;
        UnresolvedCall();

    B263:
        if (x21 == 0) goto B273;
        UnityEngine.Shader.SetGlobalTexture(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalVectorSafe(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B148;
        goto B149;

    B266:
        UnresolvedCall();
        if (w8 != 0) goto B237;

    B267:
        UnresolvedCall();
        if (x8 == 0) goto B273;

    B268:
        if (x8 == 0) goto B273;
        if (w8 != 0) goto B271;
        UnresolvedCall();

    B271:
        if (x21 == 0) goto B273;
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalColorSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        Mysekai.Rendering.MysekaiShaderUtility.SetGlobalFloatSafe(/* … */);
        UnityEngine.Shader.SetGlobalTexture(/* … */);
        if (x8 != 0) goto B243;

    B273:
        UnresolvedCall();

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
