// Sekai.GachaRateChoiceFixedMemberContent
namespace Sekai;

class GachaRateChoiceFixedMemberContent
{
    public GachaRateChoiceFixedMemberContent()
    {
        TailCall(Sekai.GachaRateChoiceMemberContent..ctor);
    }

    protected override UniTask CreateNormalRarityContent(CardRarityType rarityType, List<MasterGachaDetail> gachaDetails, int weightSum)
    {
        // Async MoveNext: 1132 bytes, 61 blocks, 25 conditional branches.
        // Async call: Sekai.GachaRateChoiceFixedMemberContent.GetGachaBehaviourType x1
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x1
        // Generated implementations: 2, 1144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private List<CardRarityType> CreateRaritiesFrom(CardRarityType minRarity)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B7;

    B4:
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B8;
        goto B48;

    B6:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B4;

    B7:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B48;

    B8:
        System.Array.GetEnumerator(/* … */);
        if (x0 == 0) goto B42;
        goto B11;

    B10:
        if (x21 == 0) goto B42;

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
        if (x21 == 0) goto B44;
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
        if (x0 == 0) goto B43;
        // cmp x8, x9
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        // cmp w8, #6
        // ccmp w9, #0, #4, ls
        // ccmp w8, w20, #8, eq
        if (ArmCondition.LT) goto B10;
        if (x19 == 0) goto B46;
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
        if (x20 != 0) goto B49;
        if (x19 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Reverse(/* … */);
        return Result();

    B42:
        UnresolvedCall();
        goto B47;

    B43:
        UnresolvedCall();
        goto B47;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override List<CardRarityType> CreateTargetRarityList()
    {
        if (x8 == 0) goto B10;
        if (x10 == 0) goto B10;
        // cmp w11, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B4:

    B5:
        if (ArmCondition.EQ) goto B11;

    B6:
        if (x12 == 0) goto B12;
        // cmp w12, #1
        if (ArmCondition.EQ) goto B4;
        // cmp w12, #2
        if (ArmCondition.NE) goto B5;
        goto B5;

    B10:
        TailCall(Sekai.GachaRateChoiceFixedMemberContent.CreateRaritiesFrom);

    B11:
        // tst w9, #1
        // tst w8, #1
        TailCall(Sekai.GachaRateChoiceFixedMemberContent.CreateRaritiesFrom);

    B12:
        UnresolvedCall();
    }

    private GachaBehaviourType GetGachaBehaviourType()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    private CardRarityType GetMinRarityByBehaviours(MasterGachaBehavior[] behaviors)
    {
        if (x1 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B5;

    B3:

    B4:
        if (ArmCondition.EQ) goto B9;

    B5:
        if (x12 == 0) goto B11;
        // cmp w12, #1
        if (ArmCondition.EQ) goto B3;
        // cmp w12, #2
        if (ArmCondition.NE) goto B4;
        goto B4;

    B9:
        // tst w10, #1
        // tst w9, #1
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

}
