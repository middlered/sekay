// Sekai.MasterGacha
namespace Sekai;

class MasterGacha
{
    public MasterGacha()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_ExistAnyGachaBonus()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        return Result();
    }

    public bool get_ExistsCharacterBonus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #0
        return Result();

    B6:
        return Result();
    }

    public bool get_ExistsGachaBonus()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_ExistsItemReceivableGachaBonus()
    {
        // cmp w8, #0
        return Result();
    }

    public MasterGachaBehavior[] get_GachaBehaviorsByGroupFilters()
    {
        // Generated implementations: 3, 84 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B112;
        if (x9 == 0) goto B13;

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
        if (x0 == 0) goto B105;
        goto B18;

    B17:
        if (x22 == 0) goto B105;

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
        if ((w0 & (1UL << 0)) == 0) goto B90;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B106;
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
        if (x22 == 0) goto B107;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B36;
        if (x23 != 0) goto B40;
        goto B37;

    B36:
        UnresolvedCall();
        if (x23 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B108;
        // cmp w8, #1
        if (ArmCondition.LE) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B138:
        if ((w9 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x23, x8
        if (ArmCondition.EQ) goto B67;
        GachaUtility.IsDailyFreeSpinGacha(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        GachaUtility.CanExecuteColorfulPassDailyFreeSpinGacha(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;

    B52:
        if (x23 == 0) goto B76;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B57:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);

    B58:
        GachaUtility.GetHaveGachaResourceQuantity(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B139;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B139:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        // cmp w24, w25
        if (ArmCondition.GE) goto B67;
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B67:
        if (x0 == 0) goto B77;
        UnresolvedCall();

    B69:

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B144;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B17;
        if (w23 == 0) goto B17;
        goto B91;

    B74:
        if (x23 == 0) goto B143;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B17;

    B76:
        UnresolvedCall();
        goto B111;

    B77:
        UnresolvedCall();
        goto B111;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;

    B141:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        goto B70;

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
        if (x0 != 0) goto B145;
        // cmp w23, #0xb
        if (ArmCondition.EQ) goto B102;
        if (w23 != 0) goto B104;

    B102:
        if (x0 == 0) goto B112;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B104:
        return Result();

    B142:

    B109:
        UnresolvedCall();
        goto B119;

    B105:
        UnresolvedCall();
        goto B111;

    B106:
        UnresolvedCall();
        goto B111;

    B107:
        UnresolvedCall();
        goto B111;

    B108:
        UnresolvedCall();
        goto B111;

    B143:
        UnresolvedCall();
        goto B111;

    B144:
        UnresolvedCall();

    B111:

    B112:
        UnresolvedCall();

    B145:
        UnresolvedCall();
        goto B109;
        goto B147;
        goto B147;
        goto B146;
        goto B147;

    B146:

    B119:
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;
        goto B147;

    B147:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B92;
        goto B99;

    B137:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public DateTime get_GetEndAt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        GachaUtility.GetBeginnerGachaEndTime(/* … */);
        if (w9 != 0) goto B14;
        goto B13;

    B12:
        if (w9 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        TimeUtility.TimestampToDateTime(/* … */);
        return Result();
    }

    public bool get_IsColorfulSelectGacha()
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        // cmp w8, #0
        if (ArmCondition.GT) goto B4;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B4:
        // cmp w8, #0
        return Result();

    B5:
        return Result();
    }

    public bool get_IsRateSelectGacha()
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        if (w8 != 0) goto B3;
        if (w8 == 0) goto B4;

    B3:
        return Result();

    B4:
        // cmp w8, #0
        return Result();
    }

    public bool get_IsSelectCharacterGacha()
    {
        return Result();
    }

    public bool get_IsSelectGacha()
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        if (w8 != 0) goto B3;
        if (w8 == 0) goto B4;

    B3:
        return Result();

    B4:
        // cmp w8, #0
        return Result();
    }

    public bool get_IsTicketOnlyGacha()
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);
    }

    public GachaTypeEnum get_Type()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
