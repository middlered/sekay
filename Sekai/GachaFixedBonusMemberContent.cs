// Sekai.GachaFixedBonusMemberContent
namespace Sekai;

class GachaFixedBonusMemberContent
{
    public GachaFixedBonusMemberContent()
    {
        TailCall(Sekai.GachaMemberContent..ctor);
    }

    protected override UniTask CaseNormalGacha()
    {
        // Async MoveNext: 1124 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.GachaMemberContent.CreateWordCell x1
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x1
        // Generated implementations: 2, 1136 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
