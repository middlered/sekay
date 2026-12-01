// Sekai.StampCard
namespace Sekai;

class StampCard
{
    public StampCard()
    {
        TailCall(Sekai.UI.PageChangerCell..ctor);
    }

    public void Setup(StampCardData data, AssetBundleLoader loader, Action onClick, Action onClickChangeCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w8, #0
        if (ArmCondition.LE) goto B14;
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B26;
        StampCardContent.Setup(/* … */);
        TailCall(Unresolved);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterPanelMission(/* … */);
        if (x0 == 0) goto B26;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x23 == 0) goto B26;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B26;
        UnresolvedCall();
        TailJumpIndirect(x2);

    B26:
        UnresolvedCall();
    }

}
