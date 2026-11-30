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
        // Async MoveNext: 1056 bytes, 64 blocks, 28 conditional branches.
        // Async call: Sekai.GachaMemberContent.Create x1
        // Async call: Sekai.GachaMemberContent.CreateWordCell x1
        // Async call: Sekai.GachaUtility.GetFixedRarityRate x1
        // Generated implementations: 2, 1068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
