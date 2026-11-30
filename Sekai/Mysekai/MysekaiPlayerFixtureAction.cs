// Sekai.Mysekai.MysekaiPlayerFixtureAction
namespace Sekai.Mysekai;

class MysekaiPlayerFixtureAction
{
    public static void OnClickGimmickAction(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x19 == 0) goto B11;
        Mysekai.FixtureController.IsPlayOneShotGimmick(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        Mysekai.FixtureController.SwitchGimmickFixtureState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
        _ = Mysekai.FixtureController.ViewObject;
        if (x21 == 0) goto B11;
        Mysekai.PlayerStateActionData.SetLookAtTarget(/* … */);
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeState);

    B11:
        UnresolvedCall();
    }

    public static void OnClickTimelineFixtureAction(MysekaiUniqueID uniqueID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.PlayerAvatarPresenter.OnClickFixtureTimelineButtonAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B5:
        UnresolvedCall();
    }

}
