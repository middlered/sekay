// Sekai.MysekaiAlertSubWindowDialog
namespace Sekai;

class MysekaiAlertSubWindowDialog
{
    public MysekaiAlertSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override UniTask HideAsync(CancellationToken ct)
    {
        // Async MoveNext: 1100 bytes, 68 blocks, 30 conditional branches.
        // Async call: Sekai.SubWindowDialog.SetDisplayed x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Open()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.PlaySEOneShot(/* … */);
        SubWindowDialog.OpenAnimation(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B4:
        UnresolvedCall();
    }

}
