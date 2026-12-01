// Sekai.Mysekai.JoinMysekaiActionExecutor
namespace Sekai.Mysekai;

class JoinMysekaiActionExecutor
{
    public JoinMysekaiActionExecutor()
    {
        TailCall(System.Object..ctor);
    }

    private static UniTask ChangeSiteCore(IJoinMysekaiActionState actionState, CancellationToken token)
    {
        // Async MoveNext: 2832 bytes, 178 blocks, 74 conditional branches.
        // Async call: Sekai.Mysekai.Site.SiteManager.ChangeSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x3
        // Generated implementations: 2, 2844 bytes total.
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

    private static IJoinMysekaiActionState GetActionState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B25;

    B23:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B24:
        goto B28;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B25:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        // cmp w8, #0

    B28:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static UniTask JoinMysekai()
    {
        // Async MoveNext: 1276 bytes, 67 blocks, 28 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionExecutor.GetActionState x1
        // Generated implementations: 2, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
