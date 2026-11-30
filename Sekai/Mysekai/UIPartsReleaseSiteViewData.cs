// Sekai.Mysekai.UIPartsReleaseSiteViewData
namespace Sekai.Mysekai;

class UIPartsReleaseSiteViewData
{
    public UIPartsReleaseSiteViewData(int siteId, Action onTransition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.GetMysekaiSiteUnlockLevel(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public string get_Description()
    {
        return Result();
    }

    public Action get_OnTransition()
    {
        return Result();
    }

}
