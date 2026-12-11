// Sekai.Core.Live.MultiThumbnailView
namespace Sekai.Core.Live;

class MultiThumbnailView
{
    public MultiThumbnailView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Multiplay.MultiLiveUtility.GetFeverModeParameter);
    }

    private void JumpAction(float value)
    {
        if (x20 == 0) goto B4;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_localScale);

    B4:
        UnresolvedCall();
    }

    public void PlayPraiseAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetLoops<object>);
    }

    private void ReturnFever(float value)
    {
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        goto B27;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:

    B27:
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B34;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:

    B34:
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.Transform.set_localScale);

    B20:
        UnresolvedCall();
    }

    public void SetAlphaToAllView(float alpha)
    {
        if (x8 == 0) goto B8;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B8;
        _ = UnityEngine.SpriteRenderer.color;
        if (x8 == 0) goto B8;
        // cmp w21, w9
        if (ArmCondition.HS) goto B10;
        if (x0 == 0) goto B8;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(MultiLivePartyMember member)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        ColorUtility.GetMultiLiveThumbnailPlayerColor(/* … */);
        System.String.op_Equality(/* … */);
        Core.Live.MultiThumbnailView.Setup(/* … */);
        return;
    }

    public void Setup(string targetUserId, int cardId, Color frameColor, bool isSpecialTraining, bool viewSubInfo = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        System.Int64.ToString(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        System.String.op_Equality(/* … */);
        if (x25 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        System.String.op_Inequality(/* … */);
        if (x25 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x0 == 0) goto B37;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.SpriteRenderer.size;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B29;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        AssetBundleNames.GetCardAssetBundleName(/* … */);
        if (x21 == 0) goto B37;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        CallIndirect(x9);
        UnityEngine.Sprite.Create(/* … */);
        if (x20 == 0) goto B37;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B37;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B37;

    B28:
        ComboView.Setup(/* … */);
        return;

    B29:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B31:
        if (w8 == 0) goto B40;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B33:
        UnresolvedCall();

    B49:
        if (w8 == 0) goto B51;
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B28;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B49;

    B51:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B28;
        goto B37;
    }

    public void StartMultiLiveFeverTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.LS) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.HI) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        return;
    }

    private void TurnFever(float value)
    {
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        goto B27;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:

    B27:
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B34;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:

    B34:
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.Transform.set_localScale);

    B20:
        UnresolvedCall();
    }

    private void TurnSuperFever(float value)
    {
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_localScale);

    B10:
        UnresolvedCall();
    }

    private void UpdateFeverStatus(LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B7;

    B7:
        // fcmp s1, s2
        // fcmp s1, #0.0
        // fcmp s0, s1
        if (ArmCondition.HI) goto B9;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);

    B9:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B11;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);

    B11:

    B12:
        return;
    }

    public void UpdateRankLiveScore(in RankLiveScoreInfo score)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Core.Live.MultiThumbnailView.LiveBundleBuildData;
        if (x0 == 0) goto B23;
        // cmp w22, w8
        if (ArmCondition.LE) goto B5;
        goto B6;

    B5:
        // cmp w8, #0

    B6:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        // cmp w22, #0
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w23, w0
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        // cmp w22, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B18;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);

    B18:
        // cmp w8, w1
        if (ArmCondition.EQ) goto B22;
        if (x0 == 0) goto B23;
        ComboView.Excute(/* … */);
        // cmp w8, w9
        if (ArmCondition.GE) goto B22;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions.DOShakePosition(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void UpdateScore(ref LiveScore score, MultiLiveType multiLiveType, bool useJump = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Core.Live.MultiThumbnailView.LiveBundleBuildData;
        if (x0 == 0) goto B47;
        // cmp w25, w8
        if (ArmCondition.LE) goto B6;
        if (w8 != 0) goto B7;
        goto B9;

    B6:
        // cmp w8, #0
        if (w8 == 0) goto B9;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B17;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B10:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        // cmp w25, #0
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 == 0) goto B17;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        // cmp w25, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B17:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B27;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B21:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w23, w0
        if (ArmCondition.EQ) goto B27;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);

    B27:
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B38;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B31:
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        // cmp w25, #0
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, #1
        if (ArmCondition.NE) goto B38;
        if (w8 == 0) goto B38;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);

    B38:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B41;
        if (x0 == 0) goto B47;
        ComboView.Excute(/* … */);

    B41:
        Core.Live.MultiThumbnailView.UpdateFeverStatus(/* … */);
        if (w21 == 0) goto B44;
        // cmp w10, #0xf
        // cmp w11, w10
        if (ArmCondition.GE) goto B44;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);

    B44:
        // cmp w8, w9
        if (ArmCondition.GE) goto B49;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions.DOShakePosition(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B49:
        return;

    B47:
        UnresolvedCall();
    }

    public void UpdateScore(ref LiveScore score, bool useJump = true)
    {
        TailCall(Sekai.Core.Live.MultiThumbnailView.UpdateScore);
    }

    public LiveBundleBuildData get_LiveBundleBuildData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public Transform get_ThumbnailRoot()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    public SpriteRenderer get_YouIconRenderer()
    {
        return Result();
    }

    private void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
