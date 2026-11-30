// Sekai.StreamingLiveArchivePlayList
namespace Sekai;

class StreamingLiveArchivePlayList
{
    public StreamingLiveArchivePlayList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnTapVirtualLiveListItem(MasterPaidVirtualLive paidVirtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Setup(MasterPaidVirtualLive[] paidVirtualLives, Action<MasterPaidVirtualLive> onTapPaidVirtualLive)
    {
        // Generated implementations: 2, 608 bytes total.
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        FixedSizeReuseScroller.Refresh(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.FixedSizeReuseScroller.UpdateAllItem);

    B17:
        UnresolvedCall();
    }

}
