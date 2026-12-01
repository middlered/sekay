// Sekai.StampSelectCard
namespace Sekai;

class StampSelectCard
{
    public StampSelectCard()
    {
        TailCall(Sekai.UI.PageChangerCell..ctor);
    }

    public void Setup(StampCardData data, AssetBundleLoader assetBundleLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        TailCall(Sekai.StampSelectCardContent.Setup);

    B13:
        UnresolvedCall();
    }

}
