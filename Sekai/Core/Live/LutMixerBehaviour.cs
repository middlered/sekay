// Sekai.Core.Live.LutMixerBehaviour
namespace Sekai.Core.Live;

class LutMixerBehaviour
{
    static LutMixerBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public LutMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B153;
        if (x0 == 0) goto B126;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B126;
        goto B7;

    B154:
        if (x8 == 0) goto B126;

    B7:
        // cmp w23, w9
        if (ArmCondition.GE) goto B127;
        if (x26 == 0) goto B126;
        if (x8 == 0) goto B11;
        // cmp w12, w11
        if (ArmCondition.HS) goto B24;

    B11:
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B154;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x25 == 0) goto B126;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B154;
        // cmp w24, #1
        if (ArmCondition.EQ) goto B26;
        if (w24 != 0) goto B125;
        if (x27 == 0) goto B126;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B33;

    B24:
        // cmp x10, x9
        if (w8 != 0) goto B13;
        goto B12;

    B26:
        if (x27 == 0) goto B126;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B60;

    B32:

    B33:
        CallIndirect(x8);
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
        if (x9 == 0) goto B155;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B41;

    B155:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B156;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B157;

    B156:

    B157:
        CallIndirect(x8);
        // cmp w8, #1
        if (ArmCondition.NE) goto B54;
        if (w8 != 0) goto B158;
        UnresolvedCall();

    B158:
        if (x9 == 0) goto B162;

    B160:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B160;

    B162:
        UnresolvedCall();
        goto B84;

    B54:
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B102;

    B59:

    B60:
        CallIndirect(x8);
        if (x9 == 0) goto B71;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B163;
        if (ArmCondition.NE) goto B62;

    B71:
        UnresolvedCall();
        goto B164;

    B163:

    B164:
        CallIndirect(x8);
        // cmp w8, #1
        if (ArmCondition.NE) goto B73;
        if (w8 == 0) goto B78;
        if (x9 != 0) goto B79;
        goto B82;

    B73:
        if (x9 == 0) goto B77;

    B75:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B95;
        if (ArmCondition.NE) goto B75;

    B77:
        UnresolvedCall();
        goto B96;

    B78:
        UnresolvedCall();
        if (x9 == 0) goto B82;

    B79:

    B80:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B101;
        if (ArmCondition.NE) goto B80;

    B82:
        UnresolvedCall();
        goto B182;

    B83:

    B84:
        CallIndirect(x8);
        if (x9 == 0) goto B169;

    B86:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B170;
        if (ArmCondition.NE) goto B86;
        goto B169;

    B89:

    B102:
        CallIndirect(x8);
        if (x9 == 0) goto B169;

    B167:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B170;
        if (ArmCondition.NE) goto B167;

    B169:
        UnresolvedCall();
        goto B171;

    B170:

    B171:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B173;
        UnresolvedCall();

    B173:
        if (x9 == 0) goto B177;

    B175:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B178;
        if (ArmCondition.NE) goto B175;

    B177:
        UnresolvedCall();
        goto B179;

    B178:

    B179:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B181;
        UnresolvedCall();

    B181:
        if (x9 == 0) goto B183;

    B92:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B107;
        if (ArmCondition.NE) goto B92;
        goto B183;

    B95:

    B96:
        CallIndirect(x8);
        if (x9 == 0) goto B183;

    B98:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B107;
        if (ArmCondition.NE) goto B98;
        goto B183;

    B101:

    B182:
        CallIndirect(x8);
        if (x9 == 0) goto B183;

    B104:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B107;
        if (ArmCondition.NE) goto B104;

    B183:
        UnresolvedCall();
        goto B184;

    B107:

    B184:
        CallIndirect(x8);

    B125:
        if (x8 != 0) goto B7;

    B126:
        UnresolvedCall();

    B127:
        if ((w27 & (1UL << 0)) == 0) goto B153;
        if (x9 == 0) goto B132;

    B130:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B133;
        if (ArmCondition.NE) goto B130;

    B132:
        UnresolvedCall();
        goto B134;

    B133:

    B134:
        CallIndirect(x8);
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
        if (x9 == 0) goto B144;

    B142:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B145;
        if (ArmCondition.NE) goto B142;

    B144:
        UnresolvedCall();
        goto B146;

    B145:

    B146:
        CallIndirect(x8);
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

    B153:
        return;
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

}
