// Sekai.Mysekai.MysekaiMenuUIContent.ContentData
namespace Sekai.Mysekai;

class MysekaiMenuUIContent.ContentData
{
    public ContentData(Action onChangeSite, bool showsSiteMapButton, bool isMysekaiOwner = true, string mysekaiUserName, Action onEnableUI, Action onDisableUI)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        TailCall(Unresolved);
    }

    public ContentData(SubmitEntryData submitEntryData, Action onEnableUI, Action onDisableUI)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UserInformationModel.UserId;
        // cmp x25, x0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public bool get_IsMysekaiOwner()
    {
        return Result();
    }

    public Action get_OnChangeSite()
    {
        return Result();
    }

    public Action get_OnDisableUI()
    {
        return Result();
    }

    public Action get_OnEnableUI()
    {
        return Result();
    }

    public bool get_ShowsSiteMapButton()
    {
        return Result();
    }

}
