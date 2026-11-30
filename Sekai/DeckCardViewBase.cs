// Sekai.DeckCardViewBase
namespace Sekai;

class DeckCardViewBase
{
    public DeckCardViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void OnLongPress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<ScreenLayerCardDetail.DataShip>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    public void SetActiveExpandClick(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        CardViewDataBase.ExistsCard(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w21, w0
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B13:
        if (w8 == 0) goto B22;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B15:
        if (w8 == 0) goto B26;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B17:
        if (x0 == 0) goto B28;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B20:
        if (x8 == 0) goto B28;
        if (w8 != 0) goto B14;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B23:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B16;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public virtual void Setup(CardDeckCutOutViewDataBase data, Action<CardDeckCutOutViewDataBase> onClick, Action<CardDeckCutOutViewDataBase> onLongPress)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.DeckCardViewBase.SetView);
    }

    public void UpdateLeaderDisplay(bool forceHide = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B6:
        if (x8 == 0) goto B24;
        // cmp w21, #1
        if (ArmCondition.HI) goto B17;
        if ((w20 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);

    B15:
        if (x0 == 0) goto B24;
        // cmp w21, #0
        TailCall(UnityEngine.UI.Image.set_sprite);

    B17:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B23;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public CustomButton get_Button()
    {
        return Result();
    }

    public bool get_EnableToutch()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_VisibleLock()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_VisiblePlus()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public void set_EnableToutch(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void set_VisibleLock(bool value)
    {
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B4:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void set_VisiblePlus(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
