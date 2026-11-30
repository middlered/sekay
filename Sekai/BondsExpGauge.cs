// Sekai.BondsExpGauge
namespace Sekai;

class BondsExpGauge
{
    public BondsExpGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int rank, int exp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LevelUtility.GetNeedsLvUpExp(/* … */);
        LevelUtility.GetNeedsLvUpExp(/* … */);
        BondsUtility.GetBondsRankMax(/* … */);
        System.Int32.ToString(/* … */);
        if (x24 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x23 == 0) goto B6;
        if (x0 == 0) goto B6;
        UIPartsGaugeExp.Setup(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

}
