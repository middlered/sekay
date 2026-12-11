// Sekai.UIPartsAdRewardListCell
namespace Sekai;

class UIPartsAdRewardListCell
{
    public UIPartsAdRewardListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DisplayAd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x22 == 0) goto B4;
        AdRewardManager.DisplayAd(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private bool IsEnableEventCheck(string rewardType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        EventUtility.GetMasterEventInSession(/* … */);
        TailCall(Sekai.EventUtility.IsPlayableEvent);

    B4:
        return Result();
    }

    protected UniTask<Sprite> LoadAsset(string assetBundleName, string fileName)
    {
        // Async MoveNext: 1232 bytes, 74 blocks, 22 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1464 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnClick()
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
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterAdReward(/* … */);
        if (x0 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B24;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (x19 != 0) goto B23;
        goto B24;

    B16:
        TailCall(Sekai.UIPartsAdRewardListCell.DisplayAd);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        TailCall(Sekai.AdRewardManager.DisplayExpired);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (x19 == 0) goto B24;

    B23:
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B24:
        UnresolvedCall();
    }

    private void OnCompleteRecoverBoost(Action onClickOK)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterAdReward(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B12;
        DialogBase.add_OnClose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void OnFinishedCompletedReward()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    public void RefleshDisplay()
    {
        // Async MoveNext: 4584 bytes, 294 blocks, 91 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Sekai.AdRewardManager.CheckDailyLimit x1
        // Async call: Sekai.AdRewardManager.GetDailyCount x1
        // Async call: Sekai.AssetManager.RegisterCacheLoadedResource x2
        // Async call: Sekai.EventUtility.GetEventIconAssetPath x2
        // Async call: Sekai.EventUtility.GetMasterEventInSession x2
        // Async call: Sekai.EventUtility.IsPlayableEvent x2
        // Async call: Sekai.MasterDataManager.GetMasterAdReward x1
        // Async call: Sekai.UI.CustomButton.HideCover x1
        // Async call: Sekai.UI.CustomButton.ShowCover x1
        // Async call: Sekai.UI.CustomTextMesh.set_FontSize x5
        // Async call: Sekai.UIPartsAdRewardListCell.LoadAsset x3
        // Async call: Sekai.WordingManager.Get x6
        // Async call: Sekai.WorldBloomChapterUtility.GetOpenMasterWorldBloom x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.String.Format x2
        // Async call: System.String.op_Equality x8
        // Async call: UnityEngine.Component.get_gameObject x8
        // Async call: UnityEngine.GameObject.SetActive x10
        // Async call: UnityEngine.Sprite.get_texture x2
        // Async call: UnityEngine.UI.Image.set_sprite x3
        // Async call: UnityEngine.UI.Selectable.set_interactable x2
        // Generated implementations: 2, 4596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SetFinishRewardCallback(Action onFinishRewardCallback)
    {
        TailCall(Unresolved);
    }

    public void Setup(string adRewardPlayTypeName)
    {
        // Async MoveNext: 340 bytes, 15 blocks, 5 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterConfigToInt x1
        // Generated implementations: 2, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ShowRewardDialog(AdRewardManager.AdRewardState state, UserResource[] userResources)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterAdReward(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w24, #4
        if (ArmCondition.EQ) goto B8;
        if (w24 != 0) goto B81;
        if (x23 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.UIPartsAdRewardListCell.OnCompleteRecoverBoost);

    B8:
        TailCall(Sekai.UIPartsAdRewardListCell.OnFinishedCompletedReward);

    B9:
        if (x21 == 0) goto B36;
        // cmp w8, #1
        if (x22 == 0) goto B39;
        if (x20 == 0) goto B46;
        if (ArmCondition.LT) goto B54;

    B14:
        if (x23 == 0) goto B36;
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B14;
        goto B52;

    B17:
        if (x21 == 0) goto B36;
        // cmp x22, #0
        // cmp x20, #0
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;
        goto B22;

    B20:
        if (x22 == 0) goto B36;

    B21:
        UnresolvedCall();
        // cmp x27, x8
        if (ArmCondition.GE) goto B37;

    B22:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B36;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B36;
        if (x25 == 0) goto B36;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        if (x24 == 0) goto B36;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B34;
        if (x25 == 0) goto B36;
        goto B34;

    B33:
        if (x24 == 0) goto B36;

    B34:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        if (x20 != 0) goto B21;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B62;
        goto B61;

    B39:
        if (x20 == 0) goto B56;
        if (ArmCondition.LT) goto B58;

    B42:
        if (x23 == 0) goto B36;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B36;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B42;
        goto B52;

    B46:
        if (ArmCondition.LT) goto B85;

    B48:
        if (x23 == 0) goto B36;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B48;

    B52:
        if (w8 != 0) goto B62;
        goto B61;

    B54:
        if (w8 != 0) goto B62;
        goto B61;

    B56:
        if (ArmCondition.GE) goto B87;
        goto B59;

    B58:

    B59:

    B60:
        if (w8 != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B36;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (w19 != 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B98;
        UnresolvedCall();

    B98:
        UIUtility.ShowRewardDialog(/* … */);
        if (w24 != 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;
        if (x21 == 0) goto B36;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B36;
        CommonRewardSubWindowDialog.Setup(/* … */);

    B71:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B36;
        ChainDialogPlayer.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterAdReward(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.NE) goto B82;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        AdRewardManager.CheckDailyLimit(/* … */);
        if (w0 == 0) goto B82;
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B81;
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.IsPlayableEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;

    B81:
        return;

    B82:
        if (x8 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B36;
        TailCall(UnityEngine.Events.UnityEvent.RemoveListener);

    B85:
        if (w8 != 0) goto B62;
        goto B61;

    B87:
        if (x8 == 0) goto B36;
        System.String.op_Equality(/* … */);
        UnresolvedCall();
    }

}
