// Sekai.Mysekai.ActionButton.BirthdayCutSceneActionButton
namespace Sekai.Mysekai.ActionButton;

class BirthdayCutSceneActionButton
{
    public BirthdayCutSceneActionButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override bool GetButtonEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        Mysekai.MysekaiGateUtility.IsVisitingCharacterFromGate(/* … */);
        return Result();
    }

    private MasterBirthdayParty GetTargetBirthdayParty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B10;
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w8 != 0) goto B11;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsBirthDayCutSceneFixture(/* … */);
        if (w8 == 0) goto B8;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.FixtureController.FixtureId;
        if (x20 == 0) goto B15;
        MasterDataManager.GetMasterSystemFixtureByFixtureId(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterBirthdayParty(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private void OnClickButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ActionButton.BirthdayCutSceneActionButton.GetTargetBirthdayParty(/* … */);
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B16;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B17;

    B5:
        if (x8 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B8:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B10:
        if (w8 == 0) goto B21;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B5;

    B17:
        Mysekai.ActionButton.BirthdayCutSceneActionButton.SetBeforeTermBalloonText(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Show);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B23:
        UnresolvedCall();
    }

    private void SetBeforeTermBalloonText(MasterBirthdayParty masterBirthdayParty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiBirthdayPartyUtility.IsVirtualSingerAnniversary(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B6:
        UnresolvedCall();
    }

    public override void Setup(List<ValueTuple<PlayerActionButtonType, MysekaiUniqueID>> onShowButtonStack, Action onAction, CancellationToken cancellationToken)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ActionButton.MysekaiActionButtonBase.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailJumpIndirect(x3);
    }

    public override void ShowObject(bool flag)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B4:
        UnresolvedCall();
    }

}
