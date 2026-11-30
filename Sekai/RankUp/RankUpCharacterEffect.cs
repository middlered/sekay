// Sekai.RankUp.RankUpCharacterEffect
namespace Sekai.RankUp;

class RankUpCharacterEffect
{
    public RankUpCharacterEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(int before, int after, double totalPowerBonus, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UIPartsCharacterRankBadge.Setup(/* … */);
        if (x0 == 0) goto B6;
        UIPartsCharacterRankBadge.Setup(/* … */);
        System.Double.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

}
