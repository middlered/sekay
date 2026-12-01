// Sekai.Mysekai.MysekaiRecordRandomBoxCategoryGroup
namespace Sekai.Mysekai;

class MysekaiRecordRandomBoxCategoryGroup
{
    public MysekaiRecordRandomBoxCategoryGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerable<MasterMysekaiMusicRecordCategory> GetMysekaiMusicRecordCategories(int categoryId = 0)
    {
        // Generated implementations: 2, 60 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.MysekaiConvertUtility.GetValidMusicRecordCategories(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        TailCall(System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B13:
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

    public void Setup(int categoryId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B7:
        Mysekai.MysekaiRecordRandomBoxCategoryGroup.GetMysekaiMusicRecordCategories(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #5
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B10:
        if (x8 == 0) goto B19;
        // cmp w9, w10
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Instantiate<object>(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B19;
        Mysekai.MysekaiRecordRandomBoxCategoryCell.Setup(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B10;

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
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
