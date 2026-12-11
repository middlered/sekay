// Sekai.CharacterArchive.CostumeColorPage
namespace Sekai.CharacterArchive;

class CostumeColorPage
{
    public CostumeColorPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B16;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B15;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B15;
        // cmp x9, #3
        if (ArmCondition.LO) goto B16;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B15;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B16;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void OnChangeToggle(int index)
    {
        return;
    }

    public void Refresh(List<CharacterArchiveCostumeColorCell.ViewData> viewData, int index, Action<int, int> pageAction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        CharacterArchive.CharacterArchivePageBase.set_Index(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterCostume3DDataModel.Name;
        if (x21 == 0) goto B23;
        CallIndirect(x9);
        if (x8 == 0) goto B23;

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B11:
        // cmp w21, w8

    B12:
        if (x8 == 0) goto B23;
        // cmp w21, w9
        if (ArmCondition.HS) goto B25;
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B17;

    B16:

    B17:
        if (x23 == 0) goto B23;
        CharacterArchive.CharacterArchiveCostumeColorCell.Setup(/* … */);
        if (x8 == 0) goto B23;
        // cmp w21, w9
        if (ArmCondition.HS) goto B25;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B8;

    B23:
        UnresolvedCall();

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public override void SetPageActions()
    {
        // Generated implementations: 2, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x22 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B7;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B18;

    B7:
        if (x21 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B7;
        goto B18;

    B15:
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B6;

    B17:
        UnresolvedCall();

    B18:
        return;
    }

    public override void SetPageInputs()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B13;
        // cmp w22, w9
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 != 0) goto B4;

    B13:
        UnresolvedCall();

    B14:
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B34;
        goto B18;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B34;

    B18:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

}
