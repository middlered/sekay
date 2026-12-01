// Sekai.EventLiveResult.EventResultScoreBonus
namespace Sekai.EventLiveResult;

class EventResultScoreBonus
{
    public EventResultScoreBonus()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Dictionary<int, float> GetDeckBonusRates(int eventId, UserDeck deck)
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B39;
        if (w8 == 0) goto B6;
        if (x22 == 0) goto B39;
        UnresolvedCall();

    B6:
        if (w8 == 0) goto B9;
        if (x22 == 0) goto B39;
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B12;
        if (x22 == 0) goto B39;
        UnresolvedCall();

    B12:
        if (w8 == 0) goto B15;
        if (x22 == 0) goto B39;
        UnresolvedCall();

    B15:
        if (w8 == 0) goto B18;
        if (x22 == 0) goto B39;
        UnresolvedCall();
        goto B19;

    B18:
        if (x22 == 0) goto B39;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (w22 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterCard(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CardUtility.GetUserCard(/* … */);
        if (x21 == 0) goto B35;
        UnresolvedCall();
        goto B20;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        EventLiveResult.EventResultScoreBonusCalculator.CalcDeckBonusRatesByCardIds(/* … */);
        return Result();

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(int eventId, UserDeck deck)
    {
        // Generated implementations: 2, 396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B47;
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

    B47:
        EventLiveResult.EventResultScoreBonus.GetDeckBonusRates(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B54;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        if (x0 == 0) goto B54;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B49;
        if (x1 != 0) goto B51;
        goto B10;

    B49:
        UnresolvedCall();
        if (x1 != 0) goto B51;

    B10:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B54;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B16:
        if (w8 == 0) goto B42;
        UnresolvedCall();
        if (x21 == 0) goto B54;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w8 == 0) goto B21;
        if (x21 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x21 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B40;
        goto B29;

    B52:
        CallIndirect(x9);

    B28:
        if (x8 == 0) goto B54;

    B29:
        // cmp x21, x9
        if (ArmCondition.GE) goto B41;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        // cmp x21, x22
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x21, x22
        if (ArmCondition.GE) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B54;
        UserDataManager.GetCard(/* … */);
        if (x8 == 0) goto B54;
        // cmp x21, x9
        if (ArmCondition.HS) goto B42;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x23 != 0) goto B52;

    B54:
        UnresolvedCall();

    B40:
        // cmp w8, #0
        if (ArmCondition.GT) goto B54;

    B41:
        return;

    B42:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

}
