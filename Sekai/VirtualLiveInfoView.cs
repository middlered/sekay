// Sekai.VirtualLiveInfoView
namespace Sekai;

class VirtualLiveInfoView
{
    public VirtualLiveInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void EnabledPlayButton(bool enabled)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    private UniTask SetDownloadSizeText(int virtualLiveId)
    {
        // Async MoveNext: 2392 bytes, 120 blocks, 38 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.AssetBundleManager.get_TotalDownloadFileSize x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.VirtualLiveBootData..ctor x1
        // Async call: Sekai.VirtualLiveBootData.GetDownloadAssetBundleNameList x1
        // Async call: Sekai.VirtualLiveBootData.Setup x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Math.Round x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x2
        // Generated implementations: 4, 2736 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(MasterVirtualLive masterVirtualLive, bool hasPaidVirtualLive)
    {
        // Generated implementations: 4, 236 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B60;
        if (x0 == 0) goto B60;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 == 0) goto B7;
        if (x23 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x23 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x23 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        System.String.Join(/* … */);
        if (x22 == 0) goto B60;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        if (x19 == 0) goto B60;
        if (w8 == 0) goto B61;
        if (x0 == 0) goto B60;
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveEndTimeStamp;
        if (w8 == 0) goto B61;
        if (x0 == 0) goto B60;
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveStartTimeStamp;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B35;

    B29:
        if (x8 == 0) goto B60;
        if (w9 == 0) goto B61;
        if (x8 == 0) goto B60;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:

    B35:
        TimeUtility.SecToTimeString(/* … */);
        if (x22 == 0) goto B60;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B60;
        _ = TMPro.TMP_Text.rectTransform;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B60;
        _ = TMPro.TMP_Text.rectTransform;
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B60;
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B60;
        UI.UIPartsMarquee.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B60;
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B60;
        UI.UIPartsMarquee.Init(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B60;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B60;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B60;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B60;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B60;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
    }

}
