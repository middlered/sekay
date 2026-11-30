// Sekai.Mysekai.Event.ChangeSiteEventData
namespace Sekai.Mysekai.Event;

class ChangeSiteEventData
{
    public ChangeSiteEventData(MysekaiSiteType nextType, int nextPhenomenaId, ChangeSiteEventData nextEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public ChangeSiteEventData(int nextSiteId, ChangeSiteEventData nextEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public ChangeSiteEventData(int nextSiteId, int nextPhenomenaId, ChangeSiteEventData nextEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public ChangeSiteEventData get_NextEvent()
    {
        return Result();
    }

    public int get_NextPhenomenaId()
    {
        return Result();
    }

    public int get_NextSiteId()
    {
        return Result();
    }

    public MysekaiSiteType get_NextType()
    {
        return Result();
    }

    public float get_SiteScale()
    {
        return Result();
    }

    private void set_NextEvent(ChangeSiteEventData value)
    {
        TailCall(Unresolved);
    }

    private void set_NextPhenomenaId(int value)
    {
        return;
    }

    private void set_NextSiteId(int value)
    {
        return;
    }

    private void set_NextType(MysekaiSiteType value)
    {
        return;
    }

    private void set_SiteScale(float value)
    {
        return;
    }

}
