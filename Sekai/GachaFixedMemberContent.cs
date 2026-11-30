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
        // Async MoveNext: 1692 bytes, 96 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.Create x3
        // Async call: Sekai.GachaMemberContent.CreateWordCell x3
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x1
        // Async call: Sekai.GachaUtility.TryGetRarityRateOf x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x5
        // Generated implementations: 2, 1704 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask CaseNormalGacha()
    {
        // Async MoveNext: 1460 bytes, 85 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.Create x2
        // Async call: Sekai.GachaMemberContent.CreateWordCell x1
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Generated implementations: 2, 1472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask CaseSelectListGacha()
    {
        // Async MoveNext: 1484 bytes, 85 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.GachaMemberContent.Create x2
        // Async call: Sekai.GachaMemberContent.CreateWordCell x2
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Generated implementations: 2, 1496 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override List<CardRarityType> CreateTargetRarityList()
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B59;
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
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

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
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
