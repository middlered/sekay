// Sekai.MultiLiveStamp
namespace Sekai;

class MultiLiveStamp
{
    public MultiLiveStamp()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnLoadSuccess()
    {
        TailCall(Sekai.MultiLiveStamp.PlayPopAnimation);
    }

    private void PlayPopAnimation()
    {
        // Generated implementations: 2, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B8:
        UnresolvedCall();
    }

    public void SetBalloon(string assetBundleName)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetStampBalloonBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.UI.UITextureLoader.LoadSync);

    B6:
        UnresolvedCall();
    }

    public void SetSize(MultiLiveStamp.StampSize size)
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w19, #1
        if (ArmCondition.GT) goto B23;
        if (w19 == 0) goto B11;
        // cmp w19, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B19;
        goto B17;

    B23:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w19, #3
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B19;
        goto B17;

    B11:
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B19;
        goto B17;

    B14:
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B19;

    B17:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void Setup(int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterStamp(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetStampBundleName(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        UI.UITextureLoader.LoadSync(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    public void Setup(int stampId, int index, string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        MultiLiveStamp.Setup(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x22 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B14;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B14:
        UnresolvedCall();
    }

    private void Start()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public MultiLiveStamp.StampSize get_Size()
    {
        return Result();
    }

    private void set_Size(MultiLiveStamp.StampSize value)
    {
        return;
    }

}
