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
        // Generated implementations: 1, 28 bytes total.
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
        if (ArmCondition.LO) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B101;

    B6:
        if (x24 == 0) goto B106;
        // cmp w8, #1
        if (ArmCondition.LT) goto B101;

    B9:
        if (x22 == 0) goto B106;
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
        goto B19;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B106;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B9;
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
        if (x0 == 0) goto B107;
        goto B39;

    B38:
        if (x21 == 0) goto B107;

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
        if (x21 == 0) goto B109;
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
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        TimeUtility.TimestampToDateString(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B76;
        UnresolvedCall();
        goto B57;

    B70:

    B71:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B110;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B38;
        if (w22 == 0) goto B38;
        goto B91;

    B75:
        UnresolvedCall();
        goto B111;

    B76:
        UnresolvedCall();
        goto B111;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        goto B71;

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
        if (x0 != 0) goto B112;
        // cmp w8, #8
        if (ArmCondition.NE) goto B103;

    B101:

    B102:
        return Result();

    B103:
        goto B102;

    B104:

    B105:
        UnresolvedCall();
        goto B123;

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

    B112:
        UnresolvedCall();
        goto B105;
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
