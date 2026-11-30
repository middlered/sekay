// Sekai.UserProfileView
namespace Sekai;

class UserProfileView
{
    public UserProfileView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Release()
    {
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
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Setup(GetAnotherProfileResponse profileResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B46;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B46;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B13:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B19:
        // cmp w8, #2
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B22:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B25:
        // cmp w8, #4
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B28:
        // cmp w8, #5
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B31:
        // cmp w8, #6
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B34:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B37:
        // cmp w8, #8
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x22 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B40:
        // cmp w8, #9
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B46;

    B43:
        // cmp w21, w9
        if (ArmCondition.GE) goto B47;
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if (x8 != 0) goto B43;

    B46:
        UnresolvedCall();

    B47:
        TailCall(Sekai.UserProfileView.UpdatePageView);

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(GetUserProfileResponse profileResponse, UserProfileView.Page selectPage = (UserProfileView.Page)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B46;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B46;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B46;
        if (x23 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B13:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B19:
        // cmp w8, #2
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B22:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B25:
        // cmp w8, #4
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B28:
        // cmp w8, #5
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B31:
        // cmp w8, #6
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B34:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B37:
        // cmp w8, #8
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        if (x23 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B40:
        // cmp w8, #9
        if (ArmCondition.LS) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B46;

    B43:
        // cmp w22, w9
        if (ArmCondition.GE) goto B47;
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if (x8 != 0) goto B43;

    B46:
        UnresolvedCall();

    B47:
        TailCall(Sekai.UserProfileView.UpdatePageView);

    B48:
        UnresolvedCall();

    B49:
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
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.CommentContentView.get_Value);

    B2:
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
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.TwitterContentView.get_Value);

    B2:
        UnresolvedCall();
    }

    public void set_SelectPage(UserProfileView.Page value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
