// Sekai.UIPartsDeckEventBonus
namespace Sekai;

class UIPartsDeckEventBonus
{
    static UIPartsDeckEventBonus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UIPartsDeckEventBonus()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void DisableDeckTypeSwitchButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsWorldBloomEventBonusValueGroup.DisableDeckTypeSwitchButton);

    B5:
        UnresolvedCall();
    }

    public void EnableDeckTypeSwitchButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsWorldBloomEventBonusValueGroup.EnableDeckTypeSwitchButton);

    B5:
        UnresolvedCall();
    }

    private ValueTuple<decimal, decimal> GetBonusRates(MasterEvent masterEvent, DeckView.DeckData mainDeckData, SupportDeckData supportDeckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DeckUtility.GetDeckEventBonus(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        if (x24 != 0) goto B16;

    B8:
        if (w8 == 0) goto B30;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B9:
        if (w8 == 0) goto B21;

    B26:
        System.Decimal.Truncate(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Decimal.Truncate(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        return Result();

    B15:
        if (x24 == 0) goto B8;

    B16:
        SupportDeckData.GetSupportDeckBonus(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Decimal.op_Addition(/* … */);
        System.Decimal.op_Addition(/* … */);
        if (w8 != 0) goto B25;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B21:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
    }

    private static UnitType GetLogoUnitType(MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        _ = MasterEvent.BonusUnitType;
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterEventDeckBonusList(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        _ = MasterEventDeckBonus.Unit;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public void SetActive(bool active)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetOnClickBonusInfoButton(Action onClick)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsWorldBloomEventBonusValueGroup.SetOnClickInfoButton);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickChangeDeckTypeButton(Action onClick)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsWorldBloomEventBonusValueGroup.SetOnClickChangeDeckTypeButton);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickInfoButton(Action onClick)
    {
        if (x0 == 0) goto B6;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        TailCall(Unresolved);

    B11:
        if (x8 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void Setup(UIPartsDeckEventBonus.ViewData viewData)
    {
        if (x1 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UI.UIPartsCommonEventBonusTargetGroup.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsWorldBloomTypeBonusTargetGroup.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsWorldBloomSupportBonusTargetGroup.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsWorldBloomEventBonusTargetSwitchGroup.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsCommonEventBonusValue.Hide(/* … */);
        if (x0 == 0) goto B16;
        UI.UIPartsWorldBloomEventBonusValueGroup.Hide(/* … */);
        if (x0 == 0) goto B16;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B10;
        if (w8 == 0) goto B15;

    B10:
        if (x0 == 0) goto B16;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        TailCall(Sekai.UIPartsDeckEventBonus.SetupSupportDeckInWorldBloom);

    B14:
        TailCall(Sekai.UIPartsDeckEventBonus.SetupCommonEvent);

    B15:
        TailCall(Sekai.UIPartsDeckEventBonus.SetupMainDeckInWorldBloom);

    B16:
        UnresolvedCall();
    }

    private void SetupCommonEvent(MasterEvent masterEvent, DeckView.DeckData deckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsDeckEventBonus.GetBonusRates(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x22 == 0) goto B62;
        UI.UIPartsCommonEventBonusValue.Setup(/* … */);
        if (x0 == 0) goto B62;
        UI.UIPartsCommonEventBonusValue.Show(/* … */);
        if (x8 == 0) goto B62;
        if (x21 == 0) goto B62;
        DeckView.DeckData.GetConvertedUserDeck(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DeckUtility.GetMasterCardsFromUserDeck(/* … */);
        if (x21 == 0) goto B62;
        UIPartsDeckEventBonus.UpdateBonusRateText(/* … */);
        EventUtility.GetEventBonusTargets(/* … */);
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        UIPartsDeckEventBonus.GetLogoUnitType(/* … */);
        if (x23 == 0) goto B62;
        UI.UIPartsCommonEventBonusTargetGroup.Setup(/* … */);
        if (x0 == 0) goto B62;
        UI.UIPartsCommonEventBonusTargetGroup.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (w9 == 0) goto B78;
        if (x0 != 0) goto B79;
        goto B80;

    B78:
        UnresolvedCall();
        if (x19 == 0) goto B80;

    B79:
        // cmp x8, x1
        if (ArmCondition.NE) goto B82;

    B80:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B63;
        return;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();

    B82:
        UnresolvedCall();
    }

    private void SetupMainDeckInWorldBloom(MasterEvent masterEvent, DeckView.DeckData deckData, SupportDeckData supportDeckData)
    {
        // Generated implementations: 2, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B31;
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

    B31:
        UIPartsDeckEventBonus.GetBonusRates(/* … */);
        EventUtility.GetIconSprite(/* … */);
        if (x21 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B5;

    B4:

    B5:
        EventUtility.GetIconSprite(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B27;
        UI.UIPartsWorldBloomEventBonusValueGroup.Setup(/* … */);
        if (x0 == 0) goto B27;
        UI.UIPartsWorldBloomEventBonusValueGroup.Show(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterEventDeckBonusList(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x1 != 0) goto B37;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B52;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterEventShuffleUnitBonusList(/* … */);
        if (x0 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        if (x0 == 0) goto B27;
        UI.UIPartsWorldBloomEventBonusTargetSwitchGroup.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UI.UIPartsWorldBloomEventBonusTargetSwitchGroup.Setup(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B25;
        goto B26;

    B39:
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x0 != 0) goto B23;
        goto B27;

    B42:
        if (w8 == 0) goto B45;
        if (x1 != 0) goto B47;
        goto B12;

    B45:
        UnresolvedCall();
        if (x1 != 0) goto B47;

    B12:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.GE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B28;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;

    B23:
        UI.UIPartsWorldBloomTypeBonusTargetGroup.Setup(/* … */);
        if (x0 == 0) goto B27;
        UI.UIPartsWorldBloomTypeBonusTargetGroup.SetActive(/* … */);

    B52:
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;

    B25:
        return;

    B22:
        if (x0 == 0) goto B27;
        UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup.SetActive(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B27;
        UI.UIPartsWorldBloomTypeBonusTargetSwitchGroup.Setup(/* … */);
        // cmp x9, x8
        if (ArmCondition.EQ) goto B25;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void SetupSupportDeckInWorldBloom(MasterEvent masterEvent, SupportDeckData supportDeckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsDeckEventBonus.GetBonusRates(/* … */);
        EventUtility.GetIconSprite(/* … */);
        if (x20 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B5;

    B4:

    B5:
        EventUtility.GetIconSprite(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B14;
        UI.UIPartsWorldBloomEventBonusValueGroup.Setup(/* … */);
        if (x0 == 0) goto B14;
        UI.UIPartsWorldBloomEventBonusValueGroup.Show(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        UI.UIPartsWorldBloomSupportBonusTargetGroup.Setup(/* … */);
        if (x0 == 0) goto B14;
        UI.UIPartsWorldBloomSupportBonusTargetGroup.SetActive(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void UpdateBonusRateText(MasterEvent masterEvent, List<MasterCard> masterCards, int leaderId, int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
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

    B37:
        if (x22 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        if (x24 == 0) goto B29;
        goto B40;

    B39:
        CardUtility.GetUserCard(/* … */);
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.GE) goto B42;

    B40:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 != 0) goto B39;
        UnresolvedCall();
        goto B39;

    B42:
        EventLiveResult.EventResultScoreBonusCalculator.CalcDeckBonusRatesByCardIds(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        goto B11;

    B23:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterCard(/* … */);
        if (x20 == 0) goto B28;
        EventLiveResult.EventResultScoreBonusCalculator.GetHonorBonusRate(/* … */);
        Extensions.FloatExtensions.RoundedToDecimalPlaces(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CardUtility.GetUserCard(/* … */);
        UnresolvedCall();
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B24;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void set_Visible(bool value)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

}
