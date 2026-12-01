// Sekai.GachaFixedBonusCharacterSelectMemberContent
namespace Sekai;

class GachaFixedBonusCharacterSelectMemberContent
{
    public GachaFixedBonusCharacterSelectMemberContent()
    {
        TailCall(Sekai.GachaMemberContent..ctor);
    }

    protected override UniTask CreateSelectCharacterCell(CardRarityType rarity, float rarityRate)
    {
        // Async MoveNext: 1076 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x1
        // Generated implementations: 2, 1088 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
