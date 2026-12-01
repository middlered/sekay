// Sekai.GachaBonusItemReceivableGaugeItem
namespace Sekai;

class GachaBonusItemReceivableGaugeItem
{
    public GachaBonusItemReceivableGaugeItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private string GetItemBalloonSpriteName(MasterGachaBonusItemReceivableRewardGroup master, bool isSmallImage = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        _ = ApiData.MasterGachaBonusItemReceivableRewardGroup.GachaBonusRewardType;
        // cmp w0, #1
        if (ArmCondition.LE) goto B17;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w0, #4
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        goto B11;

    B17:
        if (w0 == 0) goto B5;
        // cmp w0, #1
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.GachaBonusItemReceivableGaugeItem.GetRandomCardBonusResourceName);

    B6:
        TailCall(Sekai.GachaBonusItemReceivableGaugeItem.GetSelectedCardBonusResourceName);

    B10:
        UnresolvedCall();

    B11:
        System.String.Format(/* … */);
        return Result();

    B5:
        TailCall(Sekai.GachaBonusItemReceivableGaugeItem.GetItemBonusResourceName);

    B8:
        return Result();

    B12:
        UnresolvedCall();
    }

    private string GetItemBonusResourceName(int resourceBoxId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B9;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private string GetRandomCardBonusResourceName(MasterGachaBonusItemReceivableRewardGroup master, bool isSmallImage)
    {
        // Generated implementations: 3, 160 bytes total.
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

    B2:
        // cmp w19, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterCardSupplyGroupByGroupId(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x21 == 0) goto B22;

    B19:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;

    B20:
        TailCall(System.String.Concat);

    B21:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B20;

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private string GetSelectedCardBonusResourceName(MasterGachaBonusItemReceivableRewardGroup master, bool isSmallImage)
    {
        // Generated implementations: 3, 160 bytes total.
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

    B2:
        // cmp w19, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterCardSupplyGroupByGroupId(/* … */);
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x21 == 0) goto B22;

    B19:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;

    B20:
        TailCall(System.String.Concat);

    B21:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B20;

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private void OnLoadSuccess()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterGachaBonusItemReceivableRewardGroup master, bool isSmallImage = false)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B13;
        GachaBonusItemReceivableGaugeItem.GetItemBalloonSpriteName(/* … */);
        if (w8 == 0) goto B14;

    B11:
        AssetBundleNames.GetGachaGaugeResourceName(/* … */);
        if (x0 != 0) goto B5;
        goto B8;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        GachaBonusItemReceivableGaugeItem.GetItemBalloonSpriteName(/* … */);
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        AssetBundleNames.GetGachaGaugeResourceName(/* … */);
        if (x0 == 0) goto B8;

    B5:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B8:
        UnresolvedCall();
    }

}
