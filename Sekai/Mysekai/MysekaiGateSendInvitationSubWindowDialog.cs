// Sekai.Mysekai.MysekaiGateSendInvitationSubWindowDialog
namespace Sekai.Mysekai;

class MysekaiGateSendInvitationSubWindowDialog
{
    public MysekaiGateSendInvitationSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private string GetPostImageName()
    {
        CharacterUtility.GetCharacterUnitType(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateUtility.GetPostImageName);
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Animator.Play);

    B4:
        UnresolvedCall();
    }

    private void OnFlick(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B6;
        _ = PointerGestureData.IsFlickTop;
        if (w0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask PlaySendAsync()
    {
        // Async MoveNext: 1884 bytes, 105 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ShowSendInvitationCompletedDialog x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Generated implementations: 2, 1896 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayWaiting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Animator.Play);

    B4:
        UnresolvedCall();
    }

    public void Setup(int gameCharacterUnitId, GameObject animationPrefab, MysekaiGateViewType viewType)
    {
        Mysekai.MysekaiGateSendInvitationSubWindowDialog.SetupAnimation(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateSendInvitationSubWindowDialog.SetupGestureListener);
    }

    private void SetupAnimation(GameObject animationPrefab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 != 0) goto B6;
        goto B18;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B18;

    B6:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B9:
        return;

    B10:
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B23:
        CharacterUtility.GetCharacterUnitType(/* … */);
        Mysekai.MysekaiGateUtility.GetPostImageName(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupGestureListener()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B9:
        UnresolvedCall();
    }

}
