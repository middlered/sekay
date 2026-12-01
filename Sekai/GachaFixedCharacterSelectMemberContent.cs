// Sekai.GachaFixedCharacterSelectMemberContent
namespace Sekai;

class GachaFixedCharacterSelectMemberContent
{
    public GachaFixedCharacterSelectMemberContent()
    {
        TailCall(Sekai.GachaCharacterSelectMemberContent..ctor);
    }

    protected override UniTask CreateSelectCharacterCell(CardRarityType rarity, float rarityRate)
    {
        // Async MoveNext: 968 bytes, 58 blocks, 24 conditional branches.
        // Async call: Sekai.GachaCharacterSelectMemberContent.CreateSelectCharacterCell x1
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x1
        // Generated implementations: 2, 980 bytes total.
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
        // Generated implementations: 1, 32 bytes total.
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
        if (w8 == 0) goto B6;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B7;

    B4:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B8;
        goto B60;

    B6:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B4;

    B7:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B60;

    B8:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B54;
        goto B11;

    B10:
        if (x21 == 0) goto B54;

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x21 == 0) goto B57;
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
        if (x0 == 0) goto B56;
        // cmp x8, x9
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B10;
        if (x20 == 0) goto B58;
        UnresolvedCall();
        goto B10;

    B30:

    B31:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x9);

    B39:
        if (x21 != 0) goto B61;
        if (x20 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Reverse(/* … */);
        if (x8 == 0) goto B60;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B46;
        if (x22 == 0) goto B47;

    B44:
        if (x21 != 0) goto B50;
        goto B60;

    B46:
        UnresolvedCall();
        if (x22 != 0) goto B44;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B60;

    B50:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if (w0 == 0) goto B53;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B60;
        UnresolvedCall();

    B53:
        return Result();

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
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
