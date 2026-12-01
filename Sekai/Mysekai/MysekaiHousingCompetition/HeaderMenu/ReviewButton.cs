// Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton
namespace Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu;

class ReviewButton
{
    static ReviewButton()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);
    }

    public ReviewButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.ResetRankRestrictionUI);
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
        if (x8 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x8 == 0) goto B17;
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B34;

    B29:
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        goto B34;

    B33:

    B34:
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp w8, #3
        Mysekai.MysekaiHousingCompetition.ReviewIconView.Setup(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        // cmp w8, #3
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B17;
        // cmp w10, #3
        if (ArmCondition.HS) goto B43;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        goto B46;

    B43:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:

    B46:
        Extensions.AnimatorExtensions.PlaySkip(/* … */);
        if (w9 == 0) goto B49;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B50;

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B2;

    B50:
        return;

    B17:
        UnresolvedCall();
    }

    private void ResetRankRestrictionUI()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B3:
        if (w8 == 0) goto B14;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B5:
        if (w8 == 0) goto B17;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B7:
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B12:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B15:
        if (x0 == 0) goto B19;
        UI.UIPartsCommonBalloon.Hide(/* … */);
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B18:
        return;

    B19:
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
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.ResetRankRestrictionUI(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        // cmp w21, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B15:
        if (x0 == 0) goto B6;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x21 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.Refresh);

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B21:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.Refresh);

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B23:
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton.Refresh);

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

    private void ShowRankRestrictionBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B5:
        if (w8 == 0) goto B23;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x8 == 0) goto B30;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        System.String.Format(/* … */);

    B19:
        if (x0 == 0) goto B30;

    B20:
        UI.UIPartsCommonBalloon.Setup(/* … */);
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B23:
        UnresolvedCall();
        goto B6;

    B24:
        UnresolvedCall();
        goto B32;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B31;
        UnresolvedCall();
        if (x0 != 0) goto B20;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

}
