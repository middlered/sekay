// Sekai.Mysekai.MysekaiInfoRankPageViewDataModel
namespace Sekai.Mysekai;

class MysekaiInfoRankPageViewDataModel
{
    public MysekaiInfoRankPageViewDataModel(MysekaiRankGaugeViewDataModel rankGaugeViewDataModel, Action onSelectedPhoto)
    {
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiFixturePutLimitLevelFromMysekaiRankRelease(/* … */);
        if (x0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterMysekaiFixturePutLimitLevelFromMysekaiRankRelease(/* … */);
        if (x0 == 0) goto B12;
        goto B13;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B12:

    B13:
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    private int GetFixturePutLimitCost(MysekaiSiteCategory targetSite)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterMysekaiFixturePutLimitLevelFromMysekaiRankRelease(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public int get_MysekaiRank()
    {
        return Result();
    }

    public Action get_OnSelectedPhoto()
    {
        return Result();
    }

    public MysekaiRankGaugeViewDataModel get_RankGaugeViewDataModel()
    {
        return Result();
    }

    private void set_RankGaugeViewDataModel(MysekaiRankGaugeViewDataModel value)
    {
        TailCall(Unresolved);
    }

}
