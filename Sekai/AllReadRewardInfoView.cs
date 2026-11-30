// Sekai.AllReadRewardInfoView
namespace Sekai;

class AllReadRewardInfoView
{
    public AllReadRewardInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(bool showsAllReadRewardInfoView, Action onInfoButton)
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B13;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B9:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x22 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

}
