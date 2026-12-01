// Sekai.CostumeSelectMVSettings
namespace Sekai;

class CostumeSelectMVSettings
{
    public CostumeSelectMVSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Close()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_localScale(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPosX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B9:
        UnresolvedCall();
    }

    private void OnClickOpenButton()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #4
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.CostumeSelectMVSettings.Open);

    B3:
        TailCall(Sekai.CostumeSelectMVSettings.Close);

    B4:
        return;
    }

    private void OnFixMV(bool isFixed)
    {
        return;
    }

    private void Open()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_localScale(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPosX(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B6:
        UnresolvedCall();
    }

    private void SetBackgroundSize()
    {
        if (x0 == 0) goto B5;
        // cmp w8, #2
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B5:
        UnresolvedCall();
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void SetEnableSubmit(bool enable)
    {
        return;
    }

    public void Setup(MasterGameCharacter masterChara, UnitType unit, bool isMVOnlyDeckEdit, int mvOnlyDeckMemberIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UIPartsCheckBox.set_Check(/* … */);
        if (x24 == 0) goto B23;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w22 == 0) goto B12;
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        // cmp w9, w10
        if (ArmCondition.NE) goto B16;
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        goto B17;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B23;
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B23;
        UserDataManager.IsFixCostume(/* … */);
        if (x22 == 0) goto B23;
        goto B18;

    B16:

    B17:
        if (x22 == 0) goto B23;

    B18:
        UIPartsCheckBox.set_Check(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, #2
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        CostumeSelectMVSettings.SetCallback(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    public void Submit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B53:
        // cmp w8, #1
        if (ArmCondition.NE) goto B50;
        // cmp w9, w8
        if (ArmCondition.NE) goto B54;
        goto B50;

    B54:
        // cmp w9, #1
        if (ArmCondition.NE) goto B39;
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B51;
        if (x9 == 0) goto B51;
        // cmp w10, w8
        if (ArmCondition.HS) goto B52;
        if (x8 == 0) goto B51;
        goto B15;

    B11:
        // cmp x21, x8
        if (ArmCondition.HS) goto B52;

    B57:
        UnresolvedCall();

    B58:
        if (x8 == 0) goto B51;

    B15:
        // cmp x21, x10
        if (ArmCondition.GE) goto B34;
        if (w9 == 0) goto B26;
        if (x8 == 0) goto B51;
        if (x9 == 0) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        CallConstructor<MVOnlyDeckCostumeLocalData>(/* … */);
        if (x24 == 0) goto B51;
        if (x22 == 0) goto B51;
        if (x28 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        // cmp x21, x8
        if (ArmCondition.HS) goto B52;
        goto B57;

    B26:
        if (x8 == 0) goto B51;
        if (x9 == 0) goto B51;
        // cmp w10, w9
        if (ArmCondition.NE) goto B58;
        System.Enum.ToString(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<MVOnlyDeckCostumeLocalData>(/* … */);
        if (x23 == 0) goto B51;
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x0 != 0) goto B11;

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        if (w8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<UserFixCostumeRequest>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B51;
        UnresolvedCall();
        if (x8 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<PutUserFixCostumeAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B51;
        goto B63;

    B34:
        if (w9 == 0) goto B44;
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B51;
        if (x8 == 0) goto B51;
        goto B66;

    B46:
        if (x8 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<DeleteUserFixCostumeAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B51;

    B63:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B50;

    B44:
        UnresolvedCall();
        CallConstructor<MVOnlyDeckFixCostumeLocalData>(/* … */);
        UnresolvedCall();

    B66:
        MVOnlyDeckCacheData.SaveMVOnlyDeckCacheData(/* … */);

    B50:
        return;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

    public bool get_IgnoreFixCostumeUserData()
    {
        return Result();
    }

    public bool get_IsFixCostume()
    {
        return Result();
    }

    private UnitType get_UnitType()
    {
        return Result();
    }

    private void set_IgnoreFixCostumeUserData(bool value)
    {
        return;
    }

    private void set_IsFixCostume(bool value)
    {
        return;
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

}
