// Sekai.UserProfileView
namespace Sekai;

class UserProfileView
{
    public UserProfileView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask DisposeMoviesAsync()
    {
        // Async MoveNext: 1160 bytes, 74 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Generated implementations: 2, 1172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlayMemorialAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x20 == 0) goto B10;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private UniTask PlayMemorialAnimationInternalAsync(CancellationToken ct)
    {
        // Async MoveNext: 1152 bytes, 73 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Generated implementations: 2, 1164 bytes total.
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

    public void Release()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x8 == 0) goto B7;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        TailCall(Unresolved);

    B7:
        return;
    }

    public void SetChangedPlayerNameAction(Action<string> action)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void Setup(GetAnotherProfileResponse profileResponse, TotalPowerDataModel totalPowerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B52;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B52;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x0 == 0) goto B52;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B52;
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B19:
        if (w8 == 0) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B22:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B25:
        // cmp w8, #2
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B28:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B31:
        // cmp w8, #4
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B34:
        // cmp w8, #5
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B37:
        // cmp w8, #6
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B40:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B43:
        // cmp w8, #8
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x22 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B46:
        // cmp w8, #9
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B52;

    B49:
        // cmp w21, w9
        if (ArmCondition.GE) goto B53;
        if (x0 == 0) goto B52;
        CallIndirect(x9);
        if (x8 != 0) goto B49;

    B52:
        UnresolvedCall();

    B53:
        TailCall(Sekai.UserProfileView.UpdatePageView);

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(GetUserProfileResponse profileResponse, TotalPowerDataModel totalPowerData, UserProfileView.Page selectPage = (UserProfileView.Page)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x23 == 0) goto B52;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x23 == 0) goto B52;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x0 == 0) goto B52;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B52;
        if (x23 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B19:
        if (w8 == 0) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B22:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B25:
        // cmp w8, #2
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B28:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B31:
        // cmp w8, #4
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B34:
        // cmp w8, #5
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B37:
        // cmp w8, #6
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B40:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B43:
        // cmp w8, #8
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        if (x23 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B46:
        // cmp w8, #9
        if (ArmCondition.LS) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B52;

    B49:
        // cmp w22, w9
        if (ArmCondition.GE) goto B53;
        if (x0 == 0) goto B52;
        CallIndirect(x9);
        if (x8 != 0) goto B49;

    B52:
        UnresolvedCall();

    B53:
        TailCall(Sekai.UserProfileView.UpdatePageView);

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCarousel(UserProfileView.Page page)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B8;

    B4:
        if (x8 == 0) goto B9;
        // cmp w22, w9
        if (ArmCondition.HS) goto B10;
        if (x0 == 0) goto B9;
        // cmp w20, w22
        AtlasImage.set_SpriteName(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w22, w0
        if (ArmCondition.LT) goto B4;

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void UpdatePageView(UserProfileView.Page page)
    {
        UserProfileView.UpdateCarousel(/* … */);
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B12;
        if (x0 == 0) goto B11;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B11;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B11;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        // cmp w19, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        // cmp w19, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public string get_Comment()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.CommentContentView.get_Value);

    B5:
        UnresolvedCall();
    }

    public GameObject get_Root()
    {
        return Result();
    }

    public UserProfileView.Page get_SelectPage()
    {
        return Result();
    }

    public string get_Twitterid()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.TwitterContentView.get_Value);

    B5:
        UnresolvedCall();
    }

    public void set_SelectPage(UserProfileView.Page value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
