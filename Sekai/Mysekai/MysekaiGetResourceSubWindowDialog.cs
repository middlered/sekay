// Sekai.Mysekai.MysekaiGetResourceSubWindowDialog
namespace Sekai.Mysekai;

class MysekaiGetResourceSubWindowDialog
{
    public MysekaiGetResourceSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B8:
        UnresolvedCall();
    }

    public override void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OpenAsync()
    {
        // Async MoveNext: 1208 bytes, 70 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.DialogBase.Open x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void OpenFromChain()
    {
        TailJumpIndirect(x2);
    }

    public UniTask Setup(UserResource resource, string messageBodyKey = "MSG_RECEIVED_REWARD")
    {
        // Async MoveNext: 1580 bytes, 97 blocks, 40 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiGetResourceSubWindowDialog.SetupMysekaiItem x1
        // Async call: Sekai.Mysekai.MysekaiGetResourceSubWindowDialog.SetupRecord x1
        // Async call: Sekai.Mysekai.MysekaiGetResourceSubWindowDialog.SetupThumbnailWithBalloon x1
        // Async call: Sekai.SubWindowDialog.SetMessageBodyText x1
        // Async call: Sekai.UserResource.get_ResourceType x1
        // Async call: Sekai.WordingManager.Get x1
        // Generated implementations: 2, 1592 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupBlueprint(UserResource resource)
    {
        // Async MoveNext: 1228 bytes, 67 blocks, 27 conditional branches.
        // Async call: Sekai.SubWindowDialog.SetMessageBodyText x1
        // Async call: Sekai.Utility.ResourceBoxUtility.GetResourceName x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1240 bytes total.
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

    private void SetupDefault(UserResource resource, string messageBodyKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiGetResourceSubWindowDialog.SetupThumbnailWithBalloon(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        TailCall(Sekai.SubWindowDialog.SetMessageBodyText);
    }

    private void SetupMysekaiItem(UserResource resource, string messageBodyKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiGetResourceSubWindowDialog.SetupThumbnailWithBalloon(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        if (x22 == 0) goto B17;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w9, #1
        if (ArmCondition.NE) goto B22;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        System.String.Format(/* … */);
        goto B16;

    B21:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B15;

    B22:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:

    B15:
        WordingManager.Get(/* … */);

    B16:
        TailCall(Sekai.SubWindowDialog.SetMessageBodyText);

    B17:
        UnresolvedCall();
    }

    private void SetupRecord(UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Mysekai.MysekaiGetResourceSubWindowDialog.SetupThumbnailWithBalloon(/* … */);
        if (x0 == 0) goto B6;
        UI.UIPartsThumbnailWithBalloon.SetSizeDelta(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        TailCall(Sekai.SubWindowDialog.SetMessageBodyText);

    B6:
        UnresolvedCall();
    }

    private void SetupThumbnailWithBalloon(UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsThumbnailWithBalloon.Setup);

    B6:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
