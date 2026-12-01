// Sekai.StreamingLiveChapterPlayItem
namespace Sekai;

class StreamingLiveChapterPlayItem
{
    public StreamingLiveChapterPlayItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void EnabledTap(bool enabledTap)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Setup(MasterStreamingLiveSetlist masterStreamingLiveSetlist, bool enabledTap, bool showsSelectFrameImageObj)
    {
        // Generated implementations: 2, 172 bytes total.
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
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B31;
        if (x0 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x1 != 0) goto B34;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        System.String.Join(/* … */);
        if (x22 == 0) goto B31;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B31;
        _ = TMPro.TMP_Text.rectTransform;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B31;
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B31;
        UI.UIPartsMarquee.Init(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B31;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.GameObject.SetActive);

    B31:
        UnresolvedCall();
    }

}
