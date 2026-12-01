// Sekai.Core.VirtualLive.MCTimelineUtil
namespace Sekai.Core.VirtualLive;

class MCTimelineUtil
{
    public MCTimelineUtil()
    {
        TailCall(System.Object..ctor);
    }

    public static T GetCharacterTrack<T>(int characterId, TimelineAsset timeline)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B46;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (x22 != 0) goto B21;
        goto B12;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B21;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w8 == 0) goto B41;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        if (w8 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x21 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B44;
        // cmp w8, w20
        if (ArmCondition.NE) goto B24;
        goto B58;

    B38:

    B58:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B53;

    B59:
        return Result();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<T> GetCharacterTracks<T>(int characterId, TimelineAsset timeline)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x21 == 0) goto B51;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (x22 != 0) goto B21;
        goto B12;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B21;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B44;
        if (w8 == 0) goto B45;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B51;
        if (w8 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x22 == 0) goto B47;
        UnresolvedCall();
        if (x1 == 0) goto B48;
        // cmp w8, w20
        if (ArmCondition.NE) goto B26;
        if (x21 == 0) goto B49;
        UnresolvedCall();
        goto B26;

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B43;

    B42:

    B43:
        return Result();

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<string> GetFacialKey<T>(int characterId, MCTimelineCharacterBaseTrack track)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B52;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        if (x21 == 0) goto B60;
        // cmp w8, w22
        if (ArmCondition.NE) goto B52;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B77;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B12;

    B77:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B17;
        goto B53;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B53;

    B17:
        goto B19;

    B18:
        if (x21 == 0) goto B53;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x21 == 0) goto B57;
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
        if (x0 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x21 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B18;
        if (x19 == 0) goto B58;
        UnresolvedCall();
        goto B18;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B61;

    B52:
        return Result();

    B53:
        UnresolvedCall();
        goto B59;

    B54:
        UnresolvedCall();
        goto B59;

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<string, string> GetLastMotion(int characterId, double time, TimelineAsset timeline)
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

    B2:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B151;
        if (x23 == 0) goto B111;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B111;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B149;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B149:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B109;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B8;
        if (x8 == 0) goto B8;
        // cmp w12, w11
        if (ArmCondition.LO) goto B8;
        // cmp x10, x9
        goto B8;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (w8 == 0) goto B48;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;

    B22:
        if (x19 == 0) goto B111;

    B151:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B154;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;
        goto B53;

    B154:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B53;

    B27:
        if (x23 == 0) goto B111;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B111;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B30:

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B155;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B156;

    B155:
        if ((w9 & (1UL << 0)) != 0) goto B156;

    B36:
        UnresolvedCall();

    B156:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B110;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B31;
        if (x8 == 0) goto B41;
        // cmp w12, w11
        if (ArmCondition.HS) goto B42;

    B41:
        goto B43;

    B42:
        // cmp x10, x9

    B43:
        _ = UnityEngine.Timeline.TimelineClip.end;
        goto B30;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B45:
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B157;
        goto B53;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B49:
        goto B104;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;

    B157:
        if (x23 == 0) goto B111;

    B53:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTracks<object>(/* … */);
        if (x0 == 0) goto B111;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        if ((w9 & (1UL << 0)) != 0) goto B158;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B158:
        if ((w9 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B106;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B107;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B64:

    B65:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if ((w9 & (1UL << 0)) != 0) goto B159;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B70;
        goto B71;

    B159:
        if ((w9 & (1UL << 0)) != 0) goto B71;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B91;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B65;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d9
        if (ArmCondition.LE) goto B65;
        if (x8 == 0) goto B76;
        // cmp w12, w11
        if (ArmCondition.HS) goto B77;

    B76:
        goto B78;

    B77:
        // cmp x10, x9

    B78:
        _ = UnityEngine.Timeline.TimelineClip.end;
        goto B64;

    B79:

    B80:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B108;
        // cmp w20, #0xf
        if (ArmCondition.EQ) goto B83;
        if (w20 != 0) goto B100;

    B83:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x21 == 0) goto B112;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;

    B89:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        goto B55;

    B91:
        UnresolvedCall();
        goto B166;
        goto B162;
        goto B162;
        goto B162;
        goto B162;
        goto B162;

    B162:
        // cmp w1, #1
        if (ArmCondition.NE) goto B167;
        UnresolvedCall();
        UnresolvedCall();
        goto B80;

    B99:

    B100:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B147;

    B164:
        // cmp w20, #0x14
        if (ArmCondition.EQ) goto B103;
        if (w20 != 0) goto B105;

    B103:

    B104:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B105:
        return Result();

    B106:
        UnresolvedCall();
        goto B166;

    B107:
        UnresolvedCall();
        goto B166;

    B108:
        UnresolvedCall();
        goto B166;

    B109:
        UnresolvedCall();
        goto B166;

    B110:
        UnresolvedCall();
        goto B166;

    B111:
        UnresolvedCall();

    B112:
        UnresolvedCall();

    B166:

    B167:
        UnresolvedCall();
        goto B169;
        goto B135;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B135;
        goto B135;
        goto B135;
        goto B171;
        goto B139;
        goto B139;
        goto B168;
        goto B171;
        goto B171;
        goto B171;
        goto B171;

    B168:

    B169:
        goto B171;
        goto B171;
        goto B139;
        goto B171;

    B135:
        // cmp w1, #1
        if (ArmCondition.NE) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B45;
        UnresolvedCall();

    B138:
        UnresolvedCall();
        goto B148;

    B139:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B142:
        UnresolvedCall();
        goto B148;

    B171:
        // cmp w1, #1
        if (ArmCondition.NE) goto B146;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B164;

    B147:
        UnresolvedCall();

    B146:
        UnresolvedCall();

    B148:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Vector3 GetLastPosition(int characterId, double time, TimelineAsset timeline)
    {
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B75:
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B27;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B8:
        if (x21 == 0) goto B60;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B77:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B57;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B11;
        if (x8 == 0) goto B11;
        // cmp w12, w11
        if (ArmCondition.LO) goto B11;
        // cmp x10, x9
        goto B11;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        if (w8 == 0) goto B49;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;

    B25:
        if (x21 == 0) goto B60;
        MCTimeline.CharacterSpawnClip.GetPosition(/* … */);

    B27:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B56;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B56;

    B31:
        if (x19 == 0) goto B60;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B58;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B34;
        if (x8 == 0) goto B34;
        // cmp w12, w11
        if (ArmCondition.LO) goto B34;
        // cmp x10, x9
        goto B34;

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B46:
        if (w8 == 0) goto B53;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;
        goto B56;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B79:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        goto B56;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;

    B54:
        if (x19 == 0) goto B60;
        MCTimeline.CharacterMoveClip.GetPosition(/* … */);

    B56:
        return Result();

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();
        goto B66;
        goto B66;
        goto B66;
        goto B70;
        goto B70;
        goto B70;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B46;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B74;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Vector3 GetLastRotate(int characterId, double time, TimelineAsset timeline, Vector3 lastPosition)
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

    B2:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B121;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B121;

    B6:
        if (x21 == 0) goto B93;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B119;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B119:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B89;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d11
        if (ArmCondition.HI) goto B9;
        if (x8 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.LO) goto B9;
        // cmp x10, x9
        goto B9;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B123;

    B23:
        if (x21 == 0) goto B93;
        MCTimeline.CharacterSpawnClip.GetPosition(/* … */);
        Core.VirtualLive.MCTimelineUtil.GetRotation(/* … */);

    B121:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B57;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B57;

    B29:
        if (x21 == 0) goto B93;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B32:

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B122:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B91;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d11
        if (ArmCondition.HI) goto B33;
        if (x8 == 0) goto B43;
        // cmp w12, w11
        if (ArmCondition.HS) goto B44;

    B43:
        goto B45;

    B44:
        // cmp x10, x9

    B45:
        _ = UnityEngine.Timeline.TimelineClip.end;
        goto B32;

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B47:
        if (w8 == 0) goto B54;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        goto B57;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B123:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        goto B129;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;

    B55:
        if (x21 == 0) goto B93;
        MCTimeline.CharacterMoveClip.GetPosition(/* … */);
        Core.VirtualLive.MCTimelineUtil.GetRotation(/* … */);

    B57:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B60;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B61;
        goto B127;

    B60:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B127;

    B61:
        if (x19 == 0) goto B93;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B64:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B78;
        if ((w9 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B69;
        goto B70;

    B124:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B90;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d11
        if (ArmCondition.HI) goto B64;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d12
        if (ArmCondition.LE) goto B64;
        if (x8 == 0) goto B75;
        // cmp w12, w11
        if (ArmCondition.HS) goto B76;

    B75:
        goto B77;

    B76:
        // cmp x10, x9

    B77:
        _ = UnityEngine.Timeline.TimelineClip.end;
        goto B64;

    B78:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B79:
        if (w8 == 0) goto B84;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B127;

    B81:
        if (x19 == 0) goto B93;
        Core.VirtualLive.MCTimelineUtil.GetRotation(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B86;
        goto B128;

    B84:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B81;

    B127:
        if ((w8 & (1UL << 0)) != 0) goto B128;

    B86:
        UnresolvedCall();

    B128:

    B129:
        return Result();

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();
        goto B105;
        goto B109;
        goto B105;
        goto B109;
        goto B109;
        goto B105;
        goto B105;
        goto B105;
        goto B109;
        goto B114;
        goto B114;
        goto B114;

    B105:
        // cmp w1, #1
        if (ArmCondition.NE) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B79;
        UnresolvedCall();

    B108:
        UnresolvedCall();
        goto B118;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B47;
        goto B116;

    B113:
        UnresolvedCall();
        goto B118;

    B114:
        // cmp w1, #1
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B21;

    B116:
        UnresolvedCall();

    B117:
        UnresolvedCall();

    B118:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<string> GetMotionKey<T>(int characterId, MCTimelineCharacterBaseTrack track)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B52;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B7:
        if (x21 == 0) goto B60;
        // cmp w8, w22
        if (ArmCondition.NE) goto B52;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B77;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B12;

    B77:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B17;
        goto B53;

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B53;

    B17:
        goto B19;

    B18:
        if (x21 == 0) goto B53;

    B19:
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x21 == 0) goto B57;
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
        if (x0 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x21 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B18;
        if (x19 == 0) goto B58;
        UnresolvedCall();
        goto B18;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B61;

    B52:
        return Result();

    B53:
        UnresolvedCall();
        goto B59;

    B54:
        UnresolvedCall();
        goto B59;

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<string> GetMoveMotionKey(int characterId, MCTimelineCharacterBaseTrack track)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B51;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B6:
        if (x20 == 0) goto B59;
        // cmp w8, w21
        if (ArmCondition.NE) goto B51;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B59;
        if (x9 == 0) goto B78;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B11;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B53;

    B80:
        CallIndirect(x9);
        if (x0 == 0) goto B53;

    B16:
        goto B18;

    B17:
        if (x20 == 0) goto B53;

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
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x20 == 0) goto B55;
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
        if (x0 == 0) goto B54;
        if (x20 == 0) goto B52;
        // cmp w11, w10
        if (ArmCondition.LO) goto B52;
        // cmp x9, x8
        if (ArmCondition.NE) goto B52;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x19 == 0) goto B56;
        UnresolvedCall();

    B39:
        _ = MCTimeline.CharacterMoveClip.MoveKey;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B17;
        _ = MCTimeline.CharacterMoveClip.MoveKey;
        if (x19 == 0) goto B57;
        UnresolvedCall();
        goto B17;

    B42:
        if (x21 == 0) goto B50;

    B43:
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);

    B50:
        if (x20 != 0) goto B60;

    B51:
        return Result();

    B52:
        UnresolvedCall();
        goto B58;

    B53:
        UnresolvedCall();
        goto B58;

    B54:
        UnresolvedCall();
        goto B58;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B43;
        goto B50;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static TimelineClip GetPenlightColorSetting(TimelineAsset timeline, double time)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B112:
        if (x0 == 0) goto B122;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B119;
        if (x19 == 0) goto B120;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B122;

    B115:
        if (x9 == 0) goto B116;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B123;
        if (ArmCondition.NE) goto B8;

    B116:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B124;

    B18:
        goto B20;

    B19:
        if (x20 == 0) goto B77;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        if (x20 == 0) goto B125;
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
        if (x0 == 0) goto B78;
        // cmp w11, w10
        if (ArmCondition.LO) goto B78;
        // cmp x9, x8
        if (ArmCondition.NE) goto B78;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        if (x19 == 0) goto B50;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B117:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B67;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B40;
        // fcmp d0, d1
        if (ArmCondition.PL) goto B40;
        goto B39;

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B61;
        if ((w9 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B118:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B66;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B50;
        goto B39;

    B59:

    B60:
        goto B62;

    B61:

    B62:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B126;
        // cmp w25, #3
        if (ArmCondition.EQ) goto B19;
        if (w25 == 0) goto B19;
        goto B98;

    B66:

    B67:
        UnresolvedCall();
        goto B83;
        goto B70;
        goto B70;

    B70:
        goto B75;
        goto B74;
        goto B74;
        goto B74;

    B74:

    B75:
        // cmp w20, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        goto B60;

    B119:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B120:
        if (w9 != 0) goto B121;
        UnresolvedCall();

    B121:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B115;

    B122:
        UnresolvedCall();

    B123:
        CallIndirect(x9);
        if (x0 != 0) goto B18;

    B124:

    B77:
        UnresolvedCall();
        goto B83;

    B78:
        UnresolvedCall();
        goto B83;

    B79:
        UnresolvedCall();
        goto B83;

    B125:
        UnresolvedCall();
        goto B83;

    B126:
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();
        goto B96;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;

    B95:

    B96:
        // cmp w20, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();

    B98:
        if (x20 == 0) goto B106;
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

    B106:
        if (x0 != 0) goto B108;
        return Result();

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float GetRotation(string direction, Vector3 directionPos, Vector3 position, VirtualLivePerformerBundleBuildData builedData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        goto B12;

    B9:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B11:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B12:
        return Result();

    B13:
        if (x19 == 0) goto B17;
        VirtualLive.VirtualLivePerformerBundleBuildData.GetPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B17:
        UnresolvedCall();
    }

    public static bool IsSpawnedCharacter(int characterId, TimelineAsset timeline, double time)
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

    B2:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B19;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B6:
        if (x21 == 0) goto B38;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B9;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B46;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        goto B46;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;

    B23:
        if (x19 == 0) goto B38;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B36;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B26;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B47;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        goto B44;
        goto B44;
        goto B44;
        goto B50;
        goto B50;
        goto B50;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B48;

    B46:

    B47:
        return Result();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B54;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void KeepLockOnCharacter(LockOnModule lockOnModule, CharacterModel character)
    {
        if (x0 == 0) goto B2;
        UnresolvedCall();
        Core.VirtualLive.LockOnModule.CheckAndSwapTargetIfSameCharacter(/* … */);

    B2:
        return;
    }

    public static void SetLightSetting(TimelineAsset timeline, IStageManager stageManager, double time, Dictionary<int, PerformerModel> performerModels)
    {
        // Generated implementations: 2, 328 bytes total.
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
        if (x25 == 0) goto B15;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B11;
        if (x23 == 0) goto B12;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B282:
        if (x9 == 0) goto B283;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B285;
        if (ArmCondition.NE) goto B8;

    B283:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B18;
        goto B217;

    B11:
        UnresolvedCall();
        if (x23 != 0) goto B5;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B282;

    B15:
        UnresolvedCall();

    B285:
        CallIndirect(x9);
        if (x0 == 0) goto B217;

    B18:
        goto B20;

    B19:
        if (x22 == 0) goto B217;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B270;
        if (x22 == 0) goto B218;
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
        if (x0 == 0) goto B216;
        // cmp w11, w10
        if (ArmCondition.LO) goto B216;
        // cmp x9, x8
        if (ArmCondition.NE) goto B216;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B219;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if ((w9 & (1UL << 0)) != 0) goto B286;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B286:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B179;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B39;
        if (x8 == 0) goto B178;
        // cmp w12, w11
        if (ArmCondition.LO) goto B178;
        // cmp x10, x9
        if (ArmCondition.NE) goto B178;
        if (w9 == 0) goto B53;
        // cmp w9, #1
        if (ArmCondition.NE) goto B39;
        goto B39;

    B53:
        goto B39;

    B54:

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B220;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B77;
        if (x25 == 0) goto B227;
        if (x0 == 0) goto B225;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B223;
        if (x8 == 0) goto B229;
        if (x20 == 0) goto B228;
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

    B77:
        if (w8 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;
        if (x24 == 0) goto B226;
        if (x20 == 0) goto B224;
        if (x9 == 0) goto B86;

    B84:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B87;
        if (ArmCondition.NE) goto B84;

    B86:
        UnresolvedCall();
        goto B88;

    B87:

    B88:
        CallIndirect(x8);

    B89:
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B92;
        if (x23 != 0) goto B287;
        goto B93;

    B92:
        UnresolvedCall();
        if (x23 != 0) goto B287;

    B93:
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B287:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B221;
        if (x9 == 0) goto B288;

    B99:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B102;
        if (ArmCondition.NE) goto B99;

    B288:
        UnresolvedCall();
        goto B289;

    B102:

    B289:
        CallIndirect(x9);
        if (x0 != 0) goto B108;

    B104:
        UnresolvedCall();
        goto B230;

    B105:
        UnresolvedCall();

    B106:
        CallIndirect(x8);

    B107:
        if (x22 == 0) goto B104;

    B108:
        if (x9 == 0) goto B112;

    B110:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B113;
        if (ArmCondition.NE) goto B110;

    B112:
        UnresolvedCall();
        goto B114;

    B113:

    B114:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B163;
        if (x22 == 0) goto B180;
        if (x9 == 0) goto B120;

    B118:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B121;
        if (ArmCondition.NE) goto B118;

    B120:
        UnresolvedCall();
        goto B122;

    B121:

    B122:
        CallIndirect(x8);
        if (x0 == 0) goto B177;
        // cmp w11, w10
        if (ArmCondition.LO) goto B177;
        // cmp x9, x8
        if (ArmCondition.NE) goto B177;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B181;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B127:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B144;
        if ((w9 & (1UL << 0)) != 0) goto B290;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B132;
        goto B133;

    B290:
        if ((w9 & (1UL << 0)) != 0) goto B133;

    B132:
        UnresolvedCall();

    B133:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B138;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B127;
        if (x8 == 0) goto B127;
        // cmp w12, w11
        if (ArmCondition.LO) goto B127;
        // cmp x10, x9
        goto B127;

    B138:
        UnresolvedCall();
        goto B230;
        goto B142;
        goto B142;
        goto B142;

    B142:
        // cmp w1, #1
        if (ArmCondition.NE) goto B175;
        UnresolvedCall();
        UnresolvedCall();

    B144:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B182;
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B107;
        if (x20 == 0) goto B184;
        if (x9 == 0) goto B153;

    B151:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B154;
        if (ArmCondition.NE) goto B151;

    B153:
        UnresolvedCall();
        goto B155;

    B154:

    B155:
        CallIndirect(x8);
        if (x0 == 0) goto B185;
        if (x24 == 0) goto B183;
        if (x9 == 0) goto B105;

    B159:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B162;
        if (ArmCondition.NE) goto B159;
        goto B105;

    B162:
        goto B106;

    B163:
        if (x22 == 0) goto B171;

    B164:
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

    B171:
        if (x0 != 0) goto B222;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B19;
        if (w23 == 0) goto B19;
        goto B270;

    B175:

    B176:
        UnresolvedCall();
        goto B211;

    B177:
        UnresolvedCall();
        goto B230;

    B178:
        UnresolvedCall();
        goto B230;

    B179:
        UnresolvedCall();
        goto B230;

    B180:
        UnresolvedCall();
        goto B230;

    B181:
        UnresolvedCall();
        goto B230;

    B182:
        UnresolvedCall();
        goto B230;

    B183:
        UnresolvedCall();
        goto B230;

    B184:
        UnresolvedCall();
        goto B230;

    B185:
        UnresolvedCall();
        goto B230;
        goto B176;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B210;
        goto B208;
        goto B208;
        goto B210;
        goto B208;
        goto B208;
        goto B210;
        goto B210;

    B208:
        // cmp w1, #1
        if (ArmCondition.NE) goto B214;
        UnresolvedCall();
        UnresolvedCall();
        goto B55;

    B210:

    B211:
        // cmp w23, #1
        if (ArmCondition.NE) goto B232;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B164;
        goto B171;

    B214:

    B215:
        UnresolvedCall();
        goto B268;

    B216:
        UnresolvedCall();
        goto B230;

    B217:
        UnresolvedCall();
        goto B230;

    B218:
        UnresolvedCall();
        goto B230;

    B219:
        UnresolvedCall();
        goto B230;

    B220:
        UnresolvedCall();
        goto B230;

    B221:
        UnresolvedCall();
        goto B230;

    B222:
        UnresolvedCall();
        goto B230;

    B223:
        UnresolvedCall();
        goto B230;

    B224:
        UnresolvedCall();
        goto B230;

    B225:
        UnresolvedCall();
        goto B230;

    B226:
        UnresolvedCall();
        goto B230;

    B227:
        UnresolvedCall();
        goto B230;

    B228:
        UnresolvedCall();
        goto B230;

    B229:
        UnresolvedCall();

    B230:
        UnresolvedCall();
        goto B215;

    B232:
        UnresolvedCall();
        goto B268;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;

    B267:

    B268:
        // cmp w23, #1
        if (ArmCondition.NE) goto B281;
        UnresolvedCall();
        UnresolvedCall();

    B270:
        if (x19 == 0) goto B278;
        if (x9 == 0) goto B275;

    B273:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B276;
        if (ArmCondition.NE) goto B273;

    B275:
        UnresolvedCall();
        goto B277;

    B276:

    B277:
        CallIndirect(x8);

    B278:
        if (x0 != 0) goto B280;
        return;

    B280:
        UnresolvedCall();

    B281:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void SetMotion(int characterId, PerformerModel character, TimelineAsset timeline)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        Core.VirtualLive.MCTimelineUtil.GetMoveMotionKey(/* … */);
        if (x24 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        Core.VirtualLive.MCTimelineUtil.GetFacialKey<object>(/* … */);
        if (x21 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B10:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTracks<object>(/* … */);
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x24 == 0) goto B21;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B131;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B131:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.MCTimelineUtil.GetMotionKey<object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        Core.VirtualLive.MCTimelineUtil.GetFacialKey<object>(/* … */);
        if (x21 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B13;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B67;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B132:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B25:
        Core.VirtualLive.MCTimelineUtil.GetMotionKey<object>(/* … */);
        if (x24 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        Core.VirtualLive.MCTimelineUtil.GetFacialKey<object>(/* … */);
        if (x21 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B30;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B29:
        if (x24 == 0) goto B66;

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B39;

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B133;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B128;

    B133:
        if ((w9 & (1UL << 0)) != 0) goto B128;

    B37:
        UnresolvedCall();

    B128:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.PerformerModel.SetupMotion(/* … */);
        goto B32;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B69;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        if (x21 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B51;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B134;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B129;

    B134:
        if ((w9 & (1UL << 0)) != 0) goto B129;

    B49:
        UnresolvedCall();

    B129:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.PerformerModel.SetupFacial(/* … */);
        goto B44;

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B74;

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B53:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B62;

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B135;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B60;
        goto B130;

    B135:
        if ((w9 & (1UL << 0)) != 0) goto B130;

    B60:
        UnresolvedCall();

    B130:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.PerformerModel.SetupFootMotion(/* … */);
        goto B55;

    B62:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B79;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        return;

    B65:
        UnresolvedCall();
        goto B88;

    B66:
        UnresolvedCall();

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();
        goto B85;

    B69:
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        goto B88;

    B74:
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
        goto B88;

    B79:
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();
        goto B88;

    B84:

    B85:
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.MCTimelineUtil.GetMotionKey<object>(/* … */);
        UnresolvedCall();

    B88:
        goto B136;
        goto B136;
        goto B115;
        goto B119;
        goto B123;
        goto B115;
        goto B119;
        goto B123;
        goto B136;
        goto B115;
        goto B119;
        goto B123;
        goto B136;
        goto B136;
        goto B115;
        goto B119;
        goto B123;
        goto B136;
        goto B115;
        goto B119;
        goto B123;
        goto B136;
        goto B136;

    B136:
        // cmp w1, #1
        if (ArmCondition.NE) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B132;
        UnresolvedCall();

    B138:
        UnresolvedCall();
        goto B127;

    B115:
        // cmp w1, #1
        if (ArmCondition.NE) goto B118;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B64;
        UnresolvedCall();

    B118:
        UnresolvedCall();
        goto B127;

    B119:
        // cmp w1, #1
        if (ArmCondition.NE) goto B122;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();

    B122:
        UnresolvedCall();
        goto B127;

    B123:
        // cmp w1, #1
        if (ArmCondition.NE) goto B126;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B41;
        UnresolvedCall();

    B126:
        UnresolvedCall();

    B127:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
