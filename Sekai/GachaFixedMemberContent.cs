// Sekai.GachaFixedMemberContent
namespace Sekai;

class GachaFixedMemberContent
{
    public GachaFixedMemberContent()
    {
        TailCall(Sekai.GachaMemberContent..ctor);
    }

    protected override UniTask CaseColorfulSelectListGacha()
    {
        // Async MoveNext: 1972 bytes, 100 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x3
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x1
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x5
        // Generated implementations: 2, 1984 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask CaseNormalGacha()
    {
        // Async MoveNext: 1652 bytes, 86 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x1
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Generated implementations: 2, 1664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask CaseSelectListGacha()
    {
        // Async MoveNext: 1680 bytes, 86 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x2
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Generated implementations: 2, 1692 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override List<CardRarityType> CreateTargetRarityList()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B70;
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

    B70:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B74;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B75;

    B72:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;
        goto B59;

    B74:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B72;

    B75:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B59;

    B7:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B53;
        goto B10;

    B9:
        if (x21 == 0) goto B53;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x21 == 0) goto B56;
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
        if (x0 == 0) goto B55;
        // cmp x8, x9
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B9;
        if (x20 == 0) goto B57;
        UnresolvedCall();
        goto B9;

    B29:

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B77;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B77:
        UnresolvedCall();
        goto B78;

    B36:

    B78:
        CallIndirect(x9);

    B38:
        if (x21 != 0) goto B60;
        if (x20 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Reverse(/* … */);
        if (x8 == 0) goto B59;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B45;
        if (x22 == 0) goto B46;

    B43:
        if (x21 != 0) goto B49;
        goto B59;

    B45:
        UnresolvedCall();
        if (x22 != 0) goto B43;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B59;

    B49:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if (w0 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B59;
        UnresolvedCall();

    B52:
        return Result();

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
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
