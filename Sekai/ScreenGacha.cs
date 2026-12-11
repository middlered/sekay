// Sekai.ScreenGacha
namespace Sekai;

class ScreenGacha
{
    public ScreenGacha()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyCharacterSelectGachaContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B34;
        MasterGachaModel.SelectedCharacter(/* … */);
        if (w0 == 0) goto B7;
        ScreenGacha.ApplyNormalGachaContent(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B34;
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        MasterGachaModel.SelectedCharacter(/* … */);
        if (x20 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        UIPartsBalloon.set_Enable(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        UIPartsBalloon.set_Enable(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    private void ApplyColorfulWishListContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenGacha.IsWishListSelected(/* … */);
        if (w0 == 0) goto B4;
        TailCall(Sekai.ScreenGacha.ApplyNormalGachaContent);

    B4:
        if (x8 == 0) goto B24;
        // cmp w8, #0
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        MasterGachaModel.SelectedCharacter(/* … */);
        if (x20 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void ApplyNormalGachaContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        MasterGachaModel.SelectedCharacter(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void ApplyRateChoiceGachaContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        // cmp w9, #3
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B8;

    B7:
        TailCall(Sekai.ScreenGacha.ApplyNormalGachaContent);

    B8:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        UIPartsBalloon.set_Enable(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        UIPartsBalloon.set_Enable(/* … */);
        ScreenGacha.ExecuteRateChoiceGachaTutorialSlideProcess(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    private void ApplyRecollectionGachaContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        MasterGachaModel.SelectedCharacter(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void ApplyWishListContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UIPartsBalloon.set_Enable(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        MasterGachaModel.SelectedCharacter(/* … */);
        if (x20 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void ChangeActiveWishListContent()
    {
        if (x8 == 0) goto B9;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B15;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w9, #1
        if (ArmCondition.NE) goto B16;
        TailCall(Sekai.ScreenGacha.ApplyColorfulWishListContent);

    B14:
        TailCall(Sekai.ScreenGacha.ApplyWishListContent);

    B15:
        TailCall(Sekai.ScreenGacha.ApplyCharacterSelectGachaContent);

    B16:
        MasterGachaModel.HasSelectedCardBonus(/* … */);
        if (w0 == 0) goto B17;
        TailCall(Sekai.ScreenGacha.ApplyRecollectionGachaContent);

    B17:
        if (x8 == 0) goto B9;
        // cmp w8, #3
        if (ArmCondition.NE) goto B20;
        TailCall(Sekai.ScreenGacha.ApplyRateChoiceGachaContent);

    B20:
        TailCall(Sekai.ScreenGacha.ApplyNormalGachaContent);

    B9:
        UnresolvedCall();
    }

    private ValueTuple<List<UnitType>, Dictionary<int, HashSet<int>>> CreateCharacterSelectGachaData()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B24;
        if (x19 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B5;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        goto B32;

    B25:
        UnresolvedCall();
        goto B32;

    B26:
        UnresolvedCall();
        goto B32;

    B27:
        UnresolvedCall();
        goto B32;

    B28:
        UnresolvedCall();
        goto B32;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B51;
        goto B51;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B50:
        goto B52;

    B51:

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ExecuteRateChoiceGachaTutorialSlideProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UserDataManager.GetUnreadRuleSlideTopics(/* … */);
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        ScreenGacha.IsUnreadRuleSlideTopic(/* … */);
        ScreenGacha.IsUnreadRuleSlideTopic(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B8;
        if (w2 != 0) goto B8;

    B7:
        return;

    B8:
        TailCall(Sekai.ScreenGacha.ShowRateChoiceGachaTutorialSlide);

    B9:
        UnresolvedCall();
    }

    public void ExecuteSpinGacha(int gachaBehaviorId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        ScreenGacha.OnClickSpinButtonCell(/* … */);
        return;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    private string GetEndAtText(MasterGacha masterGacha)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        if (x19 == 0) goto B36;
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B11;

    B5:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B6;

    B14:
        _ = MasterGacha.GetEndAt;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B21:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B24:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B27:
        // cmp w8, #2
        if (ArmCondition.LS) goto B35;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B30:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B33:
        // cmp w8, #4
        if (ArmCondition.LS) goto B35;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsCharacterSelectGacha()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #4
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsColorfulSelectGacha()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #1
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsRateChoiceGacha()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #3
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsSelectGacha()
    {
        if (x8 == 0) goto B7;
        // cmp w8, #2
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool IsUnreadRuleSlideTopic(MasterTopic[] unreadTopics, string slideType)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private bool IsWishListSelected()
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        if (x8 == 0) goto B16;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w9, w8
        if (ArmCondition.GE) goto B25;
        return Result();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w9, w8
        if (ArmCondition.GE) goto B25;
        return Result();

    B25:
        return Result();

    B16:
        UnresolvedCall();
    }

    private void OnCallBackResponcePutUserGachaAPI(APICore<UserGachaRequest, UserGachaResponse> param)
    {
        // Async MoveNext: 2288 bytes, 136 blocks, 51 conditional branches.
        // Async call: AdjustManager.TrackEvent x1
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.FirebaseAnalyticsUtility.TrackEvent x1
        // Async call: Sekai.GachaUtility.CheckReSpinGachaBehavior x1
        // Async call: Sekai.GachaUtility.TransitionSpinAnimation x1
        // Async call: Sekai.Purchase.PurchaseManager.Refund x1
        // Async call: Sekai.ScreenGacha.UpdateUserDataDisplay x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Int32.ToString x2
        // Generated implementations: 4, 2476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnCancelFavoriteCharacterSelectDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UserDataManager.GetUserGachaSelectCharacterByGachaId(/* … */);
        if (x0 == 0) goto B6;
        return;

    B6:
        TailCall(Sekai.ScreenGacha.ShowCharacterUndecidedConfirmDialog);

    B7:
        UnresolvedCall();
    }

    private void OnCharacterSelected(int characterId)
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B10;
        _ = MasterGameCharacter.FullName;
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.Dialog.FavoriteCharacterSelectGachaConfirmDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private UniTaskVoid OnCharacterSelectedConfirmed(int characterId)
    {
        // Async MoveNext: 1484 bytes, 89 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ApiData.UserGachaSelectCharacterRequest..ctor x1
        // Async call: Sekai.MasterGachaModel.SelectedCharacter x1
        // Async call: Sekai.ScreenGacha.ApplyCharacterSelectGachaContent x1
        // Async call: Sekai.ScreenGacha.UpdateUserDataDisplay x1
        // Async call: Sekai.Service.PostUserGachaCharacterService..ctor x1
        // Async call: Sekai.Service.PostUserGachaCharacterService.ExecuteAsync x1
        // Async call: Sekai.Service.PostUserGachaCharacterService.get_IsSuccess x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Debug.LogWarning x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1496 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void OnClickColorfulSelectWishList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B11;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        TailCall(Sekai.ScreenGacha.OnClickColorfulSelectWishListButton);

    B18:
        TailCall(Sekai.ScreenGacha.OnClickRateChoiceGachaWishListButton);

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B29;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B11:
        UnresolvedCall();
    }

    private void OnClickColorfulSelectWishListButton()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B11;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B11;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B11;
        ScreenLayerColorfulWishList.RegistrationOnFinishAPICallback(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickFavoriteCharacterSelectButton()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenGacha.CreateCharacterSelectGachaData(/* … */);
        if (x0 == 0) goto B8;
        // cmp w9, #3
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B8;
        TailCall(Sekai.FavoriteCharacterSelectGachaDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void OnClickMemberDetailButton()
    {
        // Async MoveNext: 940 bytes, 57 blocks, 22 conditional branches.
        // Async call: Sekai.GachaMemberDetailDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 952 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickOKBySelectedPreciousGiftDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetActiveDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x20 == 0) goto B15;
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B14:
        TailCall(Sekai.ScreenGacha.ShowGiftNotSelectConfirmDialog);

    B15:
        UnresolvedCall();
    }

    private void OnClickOKUseCurrencyDialog(bool isPaidFirstUse, MasterGachaBehavior master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (x0 == 0) goto B26;
        _ = MasterGacha.Type;
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        GachaUtility.GetBeginnerGachaEndTime(/* … */);
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B20;

    B7:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B8:
        GachaUtility.IsRequiredColorfulPassV2Gacha(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B26;
        _ = UserColorfulPassV2.HasColorfulPass;
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B12:
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.GachaUtility.ExecuteSpinAPI);

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B16:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B24;
        goto B26;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;

    B24:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B18:
        if (x0 == 0) goto B26;
        if (w8 != 0) goto B7;

    B20:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B21:
        TailCall(Sekai.ScreenGacha.ShowGachaExpiredDialog);

    B25:
        TailCall(Sekai.ScreenGacha.ShowColorfulPassGachaExpiredDialog);

    B26:
        UnresolvedCall();
    }

    private void OnClickRateChoiceGachaWishListButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerRateChoiceGachaCardSelect.BootData>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B6:
        UnresolvedCall();
    }

    public void OnClickRatioButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.GachaProvisionRateDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickShowGiftSelectButton()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGiftGachaExchange(/* … */);
        if (x0 == 0) goto B13;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B14;
        goto B24;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;

    B14:
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGiftGachaExchangesByGachaId(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x22 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        PreciousGachaGiftSelectDialog.SetUp(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void OnClickSpinButtonCell(MasterGachaBehavior master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B18;
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;
        ScreenGacha.IsWishListSelected(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B2:
        if (x0 == 0) goto B18;
        _ = MasterGacha.Type;
        // cmp w0, #3
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x0 == 0) goto B13;

    B8:
        TailCall(Sekai.ScreenGacha.ShowUseCurrencyDialog);

    B17:
        TailCall(Sekai.ScreenGacha.ShowRemindWishListDialog);

    B13:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void OnClickWishList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B11;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B11;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B11;
        ScreenLayerWishList.RegistrationOnFinishAPICallback(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Unresolved);
    }

    public void SetContentIndex(int index)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.PageCarousel.ChangeCell);

    B5:
        UnresolvedCall();
    }

    public void SetUp(MasterGachaModel model, GachaAssetMeta meta, int contentIndex)
    {
        // Async MoveNext: 1868 bytes, 145 blocks, 46 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.AssetBundleNames.GetGachaLogoName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.GachaBonusItemReceivableDoubleGauge.Setup x1
        // Async call: Sekai.MasterGachaModel.HasSelectedCardBonus x1
        // Async call: Sekai.MasterGachaModel.get_Id x1
        // Async call: Sekai.RateChoiceGachaViewData..ctor x1
        // Async call: Sekai.ScreenGacha.ChangeActiveWishListContent x1
        // Async call: Sekai.ScreenGacha.GetEndAtText x1
        // Async call: Sekai.ScreenGacha.SetupGachaCeilItem x1
        // Async call: Sekai.ScreenGacha.SetupGiftGachaContents x1
        // Async call: Sekai.ScreenGacha.UpdateUserDataDisplay x1
        // Async call: Sekai.UI.PageCarousel.Setup x1
        // Async call: Sekai.UIUtility.GetHoldedAspectScaleSize x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x4
        // Async call: UnityEngine.RectTransform.get_rect x2
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x2
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1880 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void SetupGachaCeilItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x21 == 0) goto B14;
        UI.UITextureLoader.LoadSync(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x21 == 0) goto B14;
        CallIndirect(x9);

    B12:
        if (x0 == 0) goto B14;
        // cmp x20, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    private void SetupGiftGachaContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = MasterGacha.Type;
        // cmp w0, #3
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B27;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x20 == 0) goto B27;
        // cmp x0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B22:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B27:
        UnresolvedCall();
    }

    private bool ShouldShowSpinButton()
    {
        if (x8 == 0) goto B13;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B5;
        // cmp w9, #1
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.ScreenGacha.IsWishListSelected);

    B5:
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        // cmp w9, #3
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B12;
        // cmp w8, #0
        return Result();

    B10:
        return Result();

    B11:
        TailCall(Sekai.MasterGachaModel.SelectedCharacter);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private void ShowCharacterUndecidedConfirmDialog()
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B10;
        System.String.Format(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.Common2ButtonDialog.SetMessageBodyText);

    B10:
        UnresolvedCall();
    }

    private void ShowColorfulPassGachaExpiredDialog()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 != 0) goto B12;
        goto B22;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B22;

    B12:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B14:
        if (w8 == 0) goto B20;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B16:
        if (x19 == 0) goto B22;

    B17:
        TailCall(Sekai.Common1ButtonDialog.SetWordingText);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B21:
        UnresolvedCall();
        if (x19 != 0) goto B17;

    B22:
        UnresolvedCall();
    }

    private void ShowGachaExpiredDialog()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x24 == 0) goto B9;

    B6:
        if (x20 != 0) goto B12;
        goto B19;

    B8:
        UnresolvedCall();
        if (x24 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B12:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B16:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        TailCall(Sekai.Common1ButtonDialog.SetWordingText);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowGiftNotSelectConfirmDialog()
    {
        // Generated implementations: 1, 188 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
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

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.GetActiveDialog<object>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ShowGiftSelectConfirmationDialog(Nullable<int> selectResourceBoxId)
    {
        // Generated implementations: 3, 644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.GetActiveDialog<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterGiftGachaExchangesByGachaId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B27;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B36;
        if (x1 != 0) goto B38;
        goto B18;

    B35:
        TailCall(Sekai.ScreenGacha.ShowGiftNotSelectConfirmDialog);

    B36:
        UnresolvedCall();
        if (x1 != 0) goto B38;

    B18:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.InstantiateDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B27;
        CallIndirect(x9);
        SelectedPreciousGiftDialog.Setup(/* … */);
        CallIndirect(x9);
        return;

    B27:
        UnresolvedCall();
    }

    private void ShowRateChoiceGachaTutorialSlide(bool isUnreadRateChoiceGachaSlide, bool isUnreadGachaBonusSlide)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B7;
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B12;

    B7:
        if (w20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B11:

    B12:
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x20 == 0) goto B15;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        TailJumpIndirect(x2);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void ShowRateChoiceTutorialSlide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private void ShowRemindWishListDialog()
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
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void ShowUseCurrencyDialog(MasterGachaBehavior master)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterGachaBehavior.CostResourceType;
        GachaUtility.GetHaveGachaResourceQuantity(/* … */);
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B31;
        GachaUtility.GetLowerCostThen(/* … */);
        GachaUtility.GetLowerCostThen(/* … */);
        // cmp w8, w9
        if (ArmCondition.GE) goto B31;
        if (x21 == 0) goto B16;

    B11:
        if (x0 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B39;
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B39;
        // cmp w8, w9
        if (ArmCondition.GE) goto B39;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x8 != 0) goto B11;

    B16:
        UnresolvedCall();

    B39:
        // cmp w8, w9
        if (ArmCondition.NE) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        goto B30;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:

    B31:
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #0x3e8
        if (ArmCondition.NE) goto B34;
        if (w23 != 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        GachaUtility.ShowFreeGachaConfirmDialog(/* … */);
        return;

    B34:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        GachaUtility.ShowUseCurrencyDialog(/* … */);
        return;
    }

    private void ToCrystalShop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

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

    private UniTask Unload(MasterGacha master)
    {
        // Async MoveNext: 200 bytes, 10 blocks, 5 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Unload()
    {
        // Async MoveNext: 940 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.ScreenGacha.Unload x1
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateCharacterSelectBalloon()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        MasterGachaModel.SelectedCharacter(/* … */);
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void UpdateColorfulSelectWishListBalloon()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp w9, w8
        if (x0 == 0) goto B11;

    B9:
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    private void UpdateUserDataDisplay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B37;

    B4:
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
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B6:
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B42:
        ScreenGacha.ShouldShowSpinButton(/* … */);
        if (w0 == 0) goto B34;
        // cmp x27, x8
        if (ArmCondition.HS) goto B38;
        GachaUtility.ExistSpinLimit(/* … */);
        if (w0 == 0) goto B20;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        if (w0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.GT) goto B20;
        if (x23 == 0) goto B37;
        // cmp w8, #2
        if (ArmCondition.LT) goto B20;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;

    B20:
        if (x0 == 0) goto B37;
        // cmp w21, w8
        if (ArmCondition.LT) goto B26;
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B37;
        GachaSpinButtonCell.SetUp(/* … */);

    B44:
        // cmp x27, x8
        if (ArmCondition.LT) goto B42;
        goto B34;

    B30:
        goto B34;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);

    B34:
        if (x0 == 0) goto B37;
        // cmp w21, w8
        if (ArmCondition.LT) goto B31;
        return;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    private void UpdateWishListBalloon()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp w9, w8
        if (x0 == 0) goto B11;

    B9:
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
