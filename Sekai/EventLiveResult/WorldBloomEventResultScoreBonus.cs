// Sekai.EventLiveResult.WorldBloomEventResultScoreBonus
namespace Sekai.EventLiveResult;

class WorldBloomEventResultScoreBonus
{
    public WorldBloomEventResultScoreBonus()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ValueTuple<float, float> GetBonusRates(int gameCharacterId, int eventId, Dictionary<int, float> deckBonusRatesByCardIds, UserDeck deck)
    {
        // Generated implementations: 3, 260 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B36;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x25 != 0) goto B9;
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B49;
        if (x25 != 0) goto B55;
        goto B50;

    B49:
        UnresolvedCall();
        if (x25 != 0) goto B55;

    B50:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        WorldBloomChapterUtility.GetDifferentTypeBonusRateByTypeCount(/* … */);
        EventLiveResult.EventResultScoreBonusCalculator.CalcShuffleUnitBonusRate(/* … */);
        if (x20 == 0) goto B36;
        WorldBloomChapterUtility.CreateSupportDeckDataArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        SupportDeckData.GetSupportDeckBonus(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        if (w8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B21:
        if (w8 == 0) goto B35;

    B39:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.Decimal.Truncate(/* … */);
        System.Decimal.op_Explicit(/* … */);
        goto B29;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        System.Math.Truncate(/* … */);
        System.Math.Truncate(/* … */);

    B29:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B37;
        return Result();

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    private Dictionary<int, float> GetDeckBonusRatesByCardIds(int eventId, UserDeck deck)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B14;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CardUtility.GetUserCard(/* … */);
        UnresolvedCall();
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B24;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x19 == 0) goto B23;
        EventLiveResult.EventResultScoreBonusCalculator.CalcDeckBonusRatesByCardIds(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterCard(/* … */);
        EventLiveResult.EventResultScoreBonusCalculator.GetHonorBonusRate(/* … */);
        if (x21 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B22;

    B21:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CardUtility.GetUserCard(/* … */);
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B16;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetDeckCardMasterList(UserDeck deck)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        if (w8 == 0) goto B6;
        if (x21 == 0) goto B35;
        UnresolvedCall();

    B6:
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B35;
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B12;
        if (x21 == 0) goto B35;
        UnresolvedCall();

    B12:
        if (w8 == 0) goto B15;
        if (x21 == 0) goto B35;
        UnresolvedCall();

    B15:
        if (w8 == 0) goto B18;
        if (x21 == 0) goto B35;
        UnresolvedCall();
        goto B19;

    B18:
        if (x21 == 0) goto B35;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        goto B20;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MasterEvent masterEvent, UserDeck deck, MasterWorldBloom worldBloom)
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B65;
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

    B65:
        EventLiveResult.WorldBloomEventResultScoreBonus.SetDeckCardMasterList(/* … */);
        if (x28 == 0) goto B59;
        EventLiveResult.WorldBloomEventResultScoreBonus.GetDeckBonusRatesByCardIds(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B59;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterCard(/* … */);
        if (x22 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B59;
        goto B10;

    B9:

    B10:
        EventLiveResult.WorldBloomEventResultScoreBonus.GetBonusRates(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);

    B13:
        // fcmp s9, #0.0
        if (ArmCondition.NE) goto B17;
        // fcmp s8, #0.0
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B59;
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B59;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B21:
        if (w8 == 0) goto B77;
        UnresolvedCall();
        if (x23 == 0) goto B59;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B59;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B26:
        if (w8 == 0) goto B77;
        UnresolvedCall();
        if (x23 == 0) goto B59;
        UI.CustomTextMesh.SetWordingText(/* … */);
        EventUtility.GetIconTexture(/* … */);
        if (x23 == 0) goto B59;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTexture(/* … */);
        if (x23 == 0) goto B59;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 == 0) goto B33;
        if (x22 != 0) goto B66;
        goto B34;

    B33:
        UnresolvedCall();
        if (x22 != 0) goto B66;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B52;
        goto B67;

    B40:
        if (x8 == 0) goto B59;

    B67:
        // cmp x20, x9
        if (ArmCondition.GE) goto B53;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        // cmp x20, x22
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x20, x22
        if (ArmCondition.GE) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B59;
        UserDataManager.GetCard(/* … */);
        if (x8 == 0) goto B59;
        // cmp x20, x9
        if (ArmCondition.HS) goto B77;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x22 == 0) goto B59;
        CallIndirect(x9);
        if (x8 == 0) goto B59;
        // cmp x20, x9
        if (ArmCondition.HS) goto B77;
        if (x0 == 0) goto B59;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        goto B40;

    B52:
        // cmp w8, #0
        if (ArmCondition.GT) goto B59;

    B53:
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B56;
        if (x20 == 0) goto B59;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B58;

    B56:
        if (x20 == 0) goto B59;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B58:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B59:
        UnresolvedCall();

    B77:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

}
