// Sekai.Core.Streaming.StreamingLiveMessageBalloon
namespace Sekai.Core.Streaming;

class StreamingLiveMessageBalloon
{
    public StreamingLiveMessageBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float CalcEasingScale(float dist)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s1, #0.0
        return Result();
    }

    private float CalcMessageHeight(float dist)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s1, #0.0
        return Result();
    }

    private float GetMessageSizeScale(VirtualLiveMessageSize messageSize)
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;

    B2:
        return Result();
    }

    public void Initialize(bool isAutoDestroy = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void OnClick()
    {
        // Generated implementations: 1, 732 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        CP.TextUtility.StringToLong(/* … */);
        if (w9 == 0) goto B21;
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CommunityReportUtility.ShowCommunityReportDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Unresolved);

    B9:
        TailCall(Sekai.Core.Streaming.StreamingLiveMessageBalloon.PauseTween);

    B21:
        UnresolvedCall();
        CommunityReportUtility.CanReportUserId(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B15;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B15:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void OnOtherPlayerMessageUpdate(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        goto B27;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w8 == 0) goto B20;

    B17:
        if (x8 != 0) goto B21;
        goto B28;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        if (x8 == 0) goto B28;

    B21:
        CallIndirect(x9);
        if (x8 == 0) goto B28;
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x0 == 0) goto B28;
        // fcmp s2, s3
        // fcmp s2, #0.0
        // fcmp s3, #0.0
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_forward(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    private void OnPlayerMessageUpdate(Vector3 stageCenterPosition, Vector3 displayPositionOffset, bool addTargetHeight, bool placeAtTarget)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B53;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B6:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B33;
        goto B16;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        if (x8 == 0) goto B30;
        CallIndirect(x9);
        if ((w20 & (1UL << 0)) != 0) goto B46;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s1, #0.0
        // cmp w21, #0

    B46:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_position(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B20:
        if (x8 != 0) goto B36;
        goto B30;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B36:
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x0 == 0) goto B30;
        // fcmp s2, s3
        // fcmp s2, #0.0
        // fcmp s3, #0.0
        UnityEngine.Transform.set_localScale(/* … */);
        if (w20 == 0) goto B51;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.position;

    B51:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B53;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_forward(/* … */);

    B53:
        return;

    B30:
        UnresolvedCall();
    }

    public void PauseTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Pause<object>(/* … */);

    B4:
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.TextUtility.StringToLong(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        CommunityReportUtility.CanReportUserId(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private void PlayTween(Vector3 stageCenterPosition, Vector3 displayPosition, float displaySec, Action onFinished, bool addTargetHeight = false, bool placeAtTarget = false)
    {
        // Generated implementations: 2, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B14;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x22 == 0) goto B14;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    private void PlayTweenOtherPlayer(Vector3 displayPosition, float displaySec, CancellationToken ct)
    {
        // Generated implementations: 2, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.set_position(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B15;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 == 0) goto B15;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void ResumeTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void SetCurrencyImage(VirtualLiveCurrencyType currencyType, bool isEmpty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0
        // cmp w19, #1
        if (ArmCondition.EQ) goto B6;
        if (w19 != 0) goto B8;
        if (x0 == 0) goto B9;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B6:
        if (x0 == 0) goto B9;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetupAsOtherPlayerMessage(MasterVirtualLiveCheerMessage master, string userName, string userId, VirtualLiveCurrencyType currencyType, int quantity, string message, StreamingLiveBalloonGrid balloonGrid, Transform playerTransform, float worldPositionScale, Vector3 stageCenterPosition, Vector3 displayPositionOffset, float displayDelayTime, Func<float> balloonZoomScaleFunc, Func<float> playerDistanceFunc, Nullable<Vector3> overridePosition)
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.Token;
        Core.Streaming.StreamingLiveMessageBalloon.SetupAsOtherPlayerMessageAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    private UniTask SetupAsOtherPlayerMessageAsync(MasterVirtualLiveCheerMessage master, string userName, string userId, VirtualLiveCurrencyType currencyType, int quantity, string message, StreamingLiveBalloonGrid balloonGrid, Transform playerTransform, float worldPositionScale, Vector3 stagePositionOffset, Vector3 displayPositionOffset, float displayDelayTime, Func<float> balloonZoomScaleFunc, Func<float> playerDistanceFunc, Nullable<Vector3> overridePosition, CancellationToken ct)
    {
        // Async MoveNext: 2860 bytes, 205 blocks, 72 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLiveCheerMessageBalloonBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.AtlasImage.set_SpriteName x1
        // Async call: Sekai.Core.Streaming.StreamingLiveMessageBalloon.PlayTweenOtherPlayer x1
        // Async call: System.Int32.ToString x2
        // Async call: System.String.Concat x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.RectTransform.set_sizeDelta x1
        // Async call: UnityEngine.Sprite.get_rect x2
        // Async call: UnityEngine.Transform.SetAsLastSibling x1
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x1
        // Async call: UnityEngine.UI.Image.set_sprite x1
        // Generated implementations: 2, 2872 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetupAsPlayerMessage(MasterVirtualLiveCheerMessage master, string userName, VirtualLiveCurrencyType currencyType, int quantity, string message, Transform playerTransform, Vector3 stageCenterPosition, Vector3 displayPositionOffset, Func<float> balloonZoomScaleFunc, Func<float> playerDistanceFunc, Action onFinished, bool addTargetHeight = false, bool placeAtTarget = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x20 == 0) goto B42;
        System.String.Concat(/* … */);
        goto B7;

    B5:
        if (x20 == 0) goto B42;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetVirtualLiveCheerMessageBalloonBundleName(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x27 == 0) goto B42;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Sprite.rect;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Sprite.rect;
        if (x27 == 0) goto B42;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w24 & (1UL << 0)) == 0) goto B44;
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x25 == 0) goto B42;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        // cmp w24, #0
        // cmp w8, #1
        if (ArmCondition.EQ) goto B36;
        if (w8 != 0) goto B47;
        if (x0 == 0) goto B42;
        goto B38;

    B44:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x26 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B36:
        if (x0 == 0) goto B42;

    B38:
        AtlasImage.set_SpriteName(/* … */);

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.HI) goto B48;

    B48:
        Core.Streaming.StreamingLiveMessageBalloon.PlayTween(/* … */);
        return;

    B42:
        UnresolvedCall();
    }

    public StreamingLiveBalloonGrid get_BalloonGrid()
    {
        return Result();
    }

    public int get_QuantityForCompare()
    {
        return Result();
    }

    private void set_BalloonGrid(StreamingLiveBalloonGrid value)
    {
        TailCall(Unresolved);
    }

    private void set_QuantityForCompare(int value)
    {
        return;
    }

}
