// Sekai.LiveMissionItemThumbnail
namespace Sekai;

class LiveMissionItemThumbnail
{
    public LiveMissionItemThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask ChangeThumbnailAnimation(MasterLiveMissionModel targetMission)
    {
        // Async MoveNext: 1996 bytes, 102 blocks, 33 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x2
        // Async call: DG.Tweening.TweenCallback..ctor x2
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x2
        // Async call: DG.Tweening.TweenSettingsExtensions.AppendCallback x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x2
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 2204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClickLockButton(MasterLiveMissionModel.LiveMissionType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w20, #1
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B10:
        UnresolvedCall();
    }

    private void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetupNextItemThumbnail(MasterResourceBox box, UIPartsItemThumbnail target)
    {
        // Generated implementations: 2, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B9;
        UIPartsItemThumbnail.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.UIPartsItemThumbnail.Setup);

    B9:
        UnresolvedCall();
    }

    public void UpdateStatus(LiveMissionItemThumbnail.LiveMissionStatus status)
    {
        if (x0 == 0) goto B3;
        // cmp w1, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        // cmp w19, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void UpdateThumbnail(MasterLiveMissionModel targetMission)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = MasterLiveMissionModel.Rewards;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        if (x21 == 0) goto B20;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        LiveMissionItemThumbnail.SetupNextItemThumbnail(/* … */);
        if (x0 == 0) goto B20;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B20;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);

    B21:
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B16:
        return;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B18:
        if (x0 == 0) goto B20;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

}
