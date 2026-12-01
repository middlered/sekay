// Sekai.VirtualLive.Info.Data.VirtualLiveInfoScheduleData
namespace Sekai.VirtualLive.Info.Data;

class VirtualLiveInfoScheduleData
{
    public VirtualLiveInfoScheduleData()
    {
        TailCall(System.Object..ctor);
    }

    public List<VirtualLiveInfoScheduleData.Setting> Create(MasterVirtualLive master)
    {
        // Generated implementations: 1, 24 bytes total.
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B106;
        // cmp w9, #2
        if (ArmCondition.LO) goto B129;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B101;

    B129:
        if (x23 == 0) goto B106;
        // cmp w8, #1
        if (ArmCondition.LT) goto B101;

    B131:
        if (x21 == 0) goto B106;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TimeUtility.TimestampToDateString(/* … */);
        UnresolvedCall();
        // cmp w9, #4
        if (ArmCondition.NE) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        VirtualLiveUtility.GetStreamingLiveScheduleStatus(/* … */);
        goto B133;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);

    B133:
        UnresolvedCall();
        if (x0 == 0) goto B106;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B131;
        goto B101;

    B22:
        if (w8 == 0) goto B25;
        if (x21 != 0) goto B29;
        goto B26;

    B25:
        UnresolvedCall();
        if (x21 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B106;
        if (x9 == 0) goto B136;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B138;
        if (ArmCondition.NE) goto B32;

    B136:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B37;
        goto B107;

    B138:
        CallIndirect(x9);
        if (x0 == 0) goto B107;

    B37:
        goto B39;

    B139:
        if (x20 == 0) goto B107;

    B39:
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
        if ((w0 & (1UL << 0)) == 0) goto B90;
        if (x20 == 0) goto B109;
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        VirtualLiveUtility.GetBeginnerLiveSchedules(/* … */);
        if (x0 == 0) goto B108;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        if ((w9 & (1UL << 0)) != 0) goto B142;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B143;

    B142:
        if ((w9 & (1UL << 0)) != 0) goto B143;

    B62:
        UnresolvedCall();

    B143:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        TimeUtility.TimestampToDateString(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B76;
        UnresolvedCall();
        goto B57;

    B70:

    B146:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B110;
        // cmp w21, #0xa
        if (ArmCondition.EQ) goto B139;
        if (w21 == 0) goto B139;
        goto B91;

    B75:
        UnresolvedCall();
        goto B111;

    B76:
        UnresolvedCall();
        goto B111;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;
        goto B149;

    B149:
        // cmp w1, #1
        if (ArmCondition.NE) goto B152;
        UnresolvedCall();
        UnresolvedCall();
        goto B146;

    B90:

    B91:
        if (x20 == 0) goto B99;

    B92:
        if (x9 == 0) goto B96;

    B94:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B97;
        if (ArmCondition.NE) goto B94;

    B96:
        UnresolvedCall();
        goto B98;

    B97:

    B98:
        CallIndirect(x8);

    B99:
        if (x0 != 0) goto B151;
        // cmp w8, #8
        if (ArmCondition.NE) goto B103;

    B101:

    B102:
        return Result();

    B103:
        goto B102;

    B106:
        UnresolvedCall();

    B107:
        UnresolvedCall();
        goto B111;

    B108:
        UnresolvedCall();
        goto B111;

    B109:
        UnresolvedCall();
        goto B111;

    B110:
        UnresolvedCall();

    B111:

    B151:
        UnresolvedCall();

    B152:
        UnresolvedCall();
        goto B123;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;

    B122:

    B123:
        // cmp w20, #1
        if (ArmCondition.NE) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B92;
        goto B99;

    B127:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
