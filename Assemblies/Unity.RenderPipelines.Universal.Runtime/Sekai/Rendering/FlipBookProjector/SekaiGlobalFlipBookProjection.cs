// Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection
namespace Sekai.Rendering.FlipBookProjector;

class SekaiGlobalFlipBookProjection
{
    public static void Set(ISekaiGlobalFlipBookProjectorData projectorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B9;
        if (x9 != 0) goto B10;
        goto B13;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(UnityEngine.Debug.LogWarning);

    B9:
        UnresolvedCall();
        if (x9 == 0) goto B13;

    B10:

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalTexture(/* … */);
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
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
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
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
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
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalColor(/* … */);
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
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
        UnityEngine.Shader.SetGlobalFloat(/* … */);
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
        UnityEngine.Shader.SetGlobalFloat(/* … */);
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
        UnityEngine.Shader.SetGlobalFloat(/* … */);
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
        UnityEngine.Shader.SetGlobalFloat(/* … */);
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
        if (x9 == 0) goto B91;

    B89:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B89;

    B91:
        UnresolvedCall();
        goto B93;

    B92:

    B93:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (x9 == 0) goto B97;

    B95:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B98;
        if (ArmCondition.NE) goto B95;

    B97:
        UnresolvedCall();
        goto B99;

    B98:

    B99:
        CallIndirect(x8);
        if (x9 == 0) goto B103;

    B101:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B104;
        if (ArmCondition.NE) goto B101;

    B103:
        UnresolvedCall();
        goto B105;

    B104:

    B105:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (x9 == 0) goto B109;

    B107:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B110;
        if (ArmCondition.NE) goto B107;

    B109:
        UnresolvedCall();
        goto B111;

    B110:

    B111:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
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
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x9 == 0) goto B121;

    B119:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B122;
        if (ArmCondition.NE) goto B119;

    B121:
        UnresolvedCall();
        goto B123;

    B122:

    B123:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x9 == 0) goto B127;

    B125:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B128;
        if (ArmCondition.NE) goto B125;

    B127:
        UnresolvedCall();
        goto B129;

    B128:

    B129:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x9 == 0) goto B133;

    B131:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B134;
        if (ArmCondition.NE) goto B131;

    B133:
        UnresolvedCall();
        goto B135;

    B134:

    B135:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x9 == 0) goto B139;

    B137:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B140;
        if (ArmCondition.NE) goto B137;

    B139:
        UnresolvedCall();
        goto B141;

    B140:

    B141:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x9 == 0) goto B145;

    B143:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B146;
        if (ArmCondition.NE) goto B143;

    B145:
        UnresolvedCall();
        goto B147;

    B146:

    B147:
        CallIndirect(x8);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (x9 == 0) goto B151;

    B149:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B152;
        if (ArmCondition.NE) goto B149;

    B151:
        UnresolvedCall();
        goto B153;

    B152:

    B153:
        CallIndirect(x8);
        TailCall(UnityEngine.Shader.SetGlobalFloat);
    }

}
