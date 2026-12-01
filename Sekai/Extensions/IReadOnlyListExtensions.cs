// Sekai.Extensions.IReadOnlyListExtensions
namespace Sekai.Extensions;

class IReadOnlyListExtensions
{
    int32_t Sekai_Extensions_IReadOnlyListExtensions__IndexOf___Il2CppFullySharedGenericType_ (System_Collections_Generic_IReadOnlyList_T__o* list, System_Func_T__bool__o* isMatch, const MethodInfo_4382B58* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.LT) goto B12;
        goto B26;

    B11:
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.GE) goto B26;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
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
        UnresolvedCall();
        if (x20 == 0) goto B29;
        if ((w8 & (1UL << 31)) != 0) goto B23;

    B23:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B26:

    B27:
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    int32_t Sekai_Extensions_IReadOnlyListExtensions__IndexOf___Il2CppFullySharedGenericType_ (System_Collections_Generic_IReadOnlyList_T__o* list, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value, const MethodInfo_43828D8* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.LT) goto B12;
        goto B26;

    B11:
        CallIndirect(x8);
        // cmp w23, w0
        if (ArmCondition.GE) goto B26;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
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
        // cmp w8, #0
        UnresolvedCall();
        if (x26 == 0) goto B29;
        if ((w10 & (1UL << 31)) != 0) goto B23;

    B23:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B26:

    B27:
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

}
