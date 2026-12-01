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
        if (w8 == 0) goto B13;

    B11:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if (w0 == 0) goto B19;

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

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        CallConstructor<Mysekai.JoinMysekaiTutorialActionState>(/* … */);
        return Result();

    B18:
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
