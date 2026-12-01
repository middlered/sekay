// Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton
namespace Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu;

class ReviewButton
{
    static ReviewButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public ReviewButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();

    B5:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.MysekaiHousingCompetition.ReviewIconView.Dispose(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B7:
        UnresolvedCall();
    }

    private void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private UniTask PlayActivatingAsync()
    {
        // Async MoveNext: 1956 bytes, 109 blocks, 46 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.Extensions.TransformExtensions.DestroyAllChildren x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Generated implementations: 2, 1968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayAsync(string stateName)
    {
        // Async MoveNext: 1092 bytes, 72 blocks, 28 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.UI.Selectable.set_interactable x2
        // Generated implementations: 2, 1104 bytes total.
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

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp w8, #2
        Mysekai.MysekaiHousingCompetition.ReviewIconView.Setup(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp w8, #2
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B17;
        // cmp w10, #2
        if (ArmCondition.NE) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(Sekai.Extensions.AnimatorExtensions.PlaySkip);

    B22:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.Extensions.AnimatorExtensions.PlaySkip);

    B17:
        UnresolvedCall();
    }

    public void ReviewStatusChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.Refresh(/* … */);
        if (x8 == 0) goto B26;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();
    }

    public void Setup(ReviewButtonData data, Action onChangeReviewStatus)
    {
        UnresolvedCall();
        if (x8 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        // cmp w21, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.Refresh);

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B6:
        UnresolvedCall();
    }

    private void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
