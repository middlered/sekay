// Sekai.UI.Dialog.MusicDetailInformationDialog
namespace Sekai.UI.Dialog;

class MusicDetailInformationDialog
{
    public MusicDetailInformationDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void AdjustFooterButtonSize(bool has3dMv)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        // cmp w19, #0
        TailCall(Sekai.DialogSetting.SetButtonSize);

    B4:
        UnresolvedCall();
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        DialogBase.Close(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PopBGM);

    B4:
        UnresolvedCall();
    }

    private void OnChangeTabPageIndex(int index)
    {
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        // Async MoveNext: 500 bytes, 24 blocks, 7 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Common2ButtonDialog.OnClickOK x1
        // Async call: Sekai.MusicDialogUtility.ReceiveMusicFromPresentBox x1
        // Async call: Sekai.MusicUtility.HasSpecifiedMusic x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 3, 600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickPlayFreeLive()
    {
        // Async MoveNext: 496 bytes, 25 blocks, 7 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicDialogUtility.ReceiveMusicFromPresentBox x1
        // Async call: Sekai.MusicUtility.HasSpecifiedMusic x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 3, 600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Setup(int eventId, int musicId)
    {
        // Generated implementations: 2, 168 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B49;
        UI.Dialog.MusicDetail.MusicInformationPage.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B49;
        UI.Dialog.MusicDetail.VocalVersionPage.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B49;
        UnresolvedCall();
        if (x23 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;
        if (x23 == 0) goto B49;

    B11:
        // cmp w8, w9
        if (ArmCondition.HS) goto B50;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        EventUtility.CheckEventRelatedMusicInformationReleased(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicUtility.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B49;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        AssetBundleNames.GetMusicShortName(/* … */);
        _ = MasterMusicVocalModel.AssetBundleName;
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x22 == 0) goto B49;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B49;
        SoundManager.LoadSoundBundleAsync(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B49;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B49;
        // tst x25, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B49;
        // tst x25, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w25 & (1UL << 0)) != 0) goto B30;
        if (x20 == 0) goto B49;
        if (x0 == 0) goto B49;
        CallIndirect(x9);
        if (x0 == 0) goto B49;
        CallIndirect(x9);

    B30:
        if (x23 == 0) goto B49;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B49;
        if (w8 == 0) goto B35;
        if (x23 != 0) goto B39;
        goto B36;

    B35:
        UnresolvedCall();
        if (x23 != 0) goto B39;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B49;
        // cmp w22, #0
        DialogSetting.SetButtonSize(/* … */);
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B49;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        _ = MasterMusicVocalModel.Id;
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public void add_PlayFreeLive(Action<int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void add_PlayMusicVideo(Action<int, int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_PlayFreeLive(Action<int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_PlayMusicVideo(Action<int, int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
