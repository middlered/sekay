// Sekai.GachaProvisionRateDialog
namespace Sekai;

class GachaProvisionRateDialog
{
    public GachaProvisionRateDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void InitContents()
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B41;
        _ = MasterGachaModel.GachaBehaviors;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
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
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B20;

    B16:
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B41;
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);

    B20:
        if (x0 == 0) goto B41;
        if (w8 == 0) goto B24;
        if (x0 == 0) goto B41;
        goto B27;

    B24:
        MasterGachaModel.HasSelectedCardBonus(/* … */);
        if (w0 == 0) goto B39;
        if (x0 == 0) goto B41;

    B27:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B41;

    B28:
        _ = MasterGachaModel.ExistPrizeRewards;
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B33;

    B31:
        if (x0 == 0) goto B41;
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);

    B33:
        if (x0 == 0) goto B41;
        MasterGachaModel.HasRandomItemBonus(/* … */);
        if (w0 == 0) goto B37;
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B37:
        if (x0 == 0) goto B41;
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);
        return;

    B39:
        if (x0 == 0) goto B41;
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);
        if (x0 != 0) goto B28;

    B41:
        UnresolvedCall();
    }

    private void OnTabSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.IntExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w20, w8
        if (ArmCondition.EQ) goto B6;
        GachaProvisionRateDialog.SelectedContents(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void Select()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    private void SelectedContents(GachaProvisionRateDialog.PageIndex page)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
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
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        // cmp w26, w19
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(MasterGachaModel model)
    {
        UnresolvedCall();
        GachaProvisionRateDialog.InitContents(/* … */);
        GachaProvisionRateDialog.SelectedContents(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

}
