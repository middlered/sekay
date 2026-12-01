// Sekai.ScreenLayerAreaShopBase
namespace Sekai;

class ScreenLayerAreaShopBase
{
    public ScreenLayerAreaShopBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_position);

    B5:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.transform;
        TailCall(DG.Tweening.ShortcutExtensions.DOMove);

    B3:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.HideBackground);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.ShowBackground);

    B10:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(DG.Tweening.ShortcutExtensions.DOMove);

    B7:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public virtual void Setup(int shopId, Vector3 spawnPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetShop(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Transform.set_position);

    B6:
        UnresolvedCall();
    }

}
