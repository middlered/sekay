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
        // Async MoveNext: 2960 bytes, 184 blocks, 79 conditional branches.
        // Async call: Sekai.Mysekai.Site.SiteManager.ChangeSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x3
        // Generated implementations: 2, 2972 bytes total.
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

    private static IJoinMysekaiActionState GetActionState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B13;

    B11:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 == 0) goto B14;

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.JoinOtherMysekaiActionState>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B13:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 != 0) goto B12;

    B14:
        if (w8 == 0) goto B17;
        if (w8 == 0) goto B18;

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.JoinMysekaiTutorialActionState>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static UniTask JoinMysekai()
    {
        // Async MoveNext: 1320 bytes, 70 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionExecutor.GetActionState x1
        // Generated implementations: 2, 1332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
