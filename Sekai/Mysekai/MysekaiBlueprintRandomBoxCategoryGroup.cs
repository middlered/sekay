// Sekai.Mysekai.MysekaiBlueprintRandomBoxCategoryGroup
namespace Sekai.Mysekai;

class MysekaiBlueprintRandomBoxCategoryGroup
{
    public MysekaiBlueprintRandomBoxCategoryGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerable<MasterMysekaiConvertItemObtainMysekaiBlueprintChoice> GetSurplusBlueprintChoices(int choiceId = 0)
    {
        // Generated implementations: 2, 68 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w19, #1
        if (ArmCondition.LT) goto B12;
        if (x0 == 0) goto B15;
        _ = MasterDataManager.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if (x20 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B12:
        if (x0 == 0) goto B15;
        _ = MasterDataManager.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices;
        if (w8 != 0) goto B7;
        goto B6;

    B15:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(int choiceId = 0)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B7:
        Mysekai.MysekaiBlueprintRandomBoxCategoryGroup.GetSurplusBlueprintChoices(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #5
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B16:
        if (x8 == 0) goto B26;
        // cmp w9, w10
        if (ArmCondition.HS) goto B27;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Instantiate<object>(/* … */);
        // cmp w24, w8
        if (ArmCondition.HS) goto B27;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.MysekaiBlueprintRandomBoxCategoryCell.Setup(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B16;

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
