// Sekai.VirtualLivePlayListItem
namespace Sekai;

class VirtualLivePlayListItem
{
    public VirtualLivePlayListItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetSelectImageObjectActive(bool isActive)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterPaidVirtualLive master, bool selectedCell)
    {
        // Generated implementations: 1, 92 bytes total.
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
        if (x22 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetPaidVirtualLiveThumbnail(/* … */);
        if (x8 == 0) goto B17;
        if (x23 == 0) goto B17;
        UI.UITextureLoader.LoadAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UserDataManager.HasUserPaidVirtualLive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

}
