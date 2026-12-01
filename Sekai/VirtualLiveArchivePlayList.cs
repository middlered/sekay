// Sekai.VirtualLiveArchivePlayList
namespace Sekai;

class VirtualLiveArchivePlayList
{
    public VirtualLiveArchivePlayList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void EnabledPlayButton(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void OnTapVirtualLivePlayListItem(MasterPaidVirtualLive master)
    {
        // Generated implementations: 2, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        VirtualLiveArchivePlayList.SetupBg(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UserDataManager.HasUserPaidVirtualLive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        VirtualLiveInfoView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void Setup(MasterPaidVirtualLive[] paidVirtualLives, Action<MasterVirtualLive> onPlayButton, Action<PaidVirtualLiveType> onGotoShopButton)
    {
        // Generated implementations: 4, 536 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        goto B23;

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (w9 == 0) goto B31;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UserDataManager.HasUserPaidVirtualLive(/* … */);
        if (x0 == 0) goto B30;
        VirtualLiveInfoView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);

    B23:
        VirtualLiveArchivePlayList.SetupBg(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B30;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private void SetupBg()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B26;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        AssetBundleNames.GetPaidVirtualLiveBackground(/* … */);
        if (x8 == 0) goto B26;
        if (x20 == 0) goto B26;
        UI.UITextureLoader.LoadSync(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B26;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B25;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B26;
        TailCall(UnityEngine.Transform.set_localScale);

    B22:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

}
