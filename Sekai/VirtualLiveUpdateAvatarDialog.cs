// Sekai.VirtualLiveUpdateAvatarDialog
namespace Sekai;

class VirtualLiveUpdateAvatarDialog
{
    public VirtualLiveUpdateAvatarDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private UniTask ExecuteAvatarUpdateAPI()
    {
        // Async MoveNext: 3644 bytes, 234 blocks, 85 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: Sekai.APIExecutor.get_Instance x2
        // Async call: Sekai.Common2ButtonDialog.OnClickOK x1
        // Async call: Sekai.MasterDataManager.GetMasterResourceBox x1
        // Async call: Sekai.PatchUserPenlight..ctor x1
        // Async call: Sekai.PutUserAvatarAPI..ctor x1
        // Async call: Sekai.UserAvatarRequest..ctor x1
        // Async call: Sekai.UserPenlightRequest..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x4
        // Async call: System.Object..ctor x2
        // Async call: System.String.op_Equality x5
        // Generated implementations: 6, 3696 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Initialize(string titleKey, string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, Action onClickOK, Action onClickCancel, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(Sekai.Common2ButtonDialog.Initialize);
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void Setup(int resourceBoxId)
    {
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
