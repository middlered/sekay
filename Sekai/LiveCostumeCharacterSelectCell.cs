// Sekai.LiveCostumeCharacterSelectCell
namespace Sekai;

class LiveCostumeCharacterSelectCell
{
    static LiveCostumeCharacterSelectCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public LiveCostumeCharacterSelectCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Setup(MasterGameCharacter master, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterSelectCellBase.SetupCharacterInfo(/* … */);
        if (w8 == 0) goto B9;
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 == 0) goto B10;

    B4:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B20;

    B9:
        UnresolvedCall();
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w0 != 0) goto B4;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        UserDataManager.GetCharacterCostume3D(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x21 == 0) goto B22;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        Utility.ResourceBoxUtility.CreateCostumeThumbnail(/* … */);
        Utility.ResourceBoxUtility.CreateCostumeThumbnail(/* … */);
        Utility.ResourceBoxUtility.CreateCostumeThumbnail(/* … */);

    B20:
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        return;

    B22:
        UnresolvedCall();
    }

    public void SetupSubUnit(MasterGameCharacter master, UnitType unit, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        CharacterSelectCellBase.SetupCharacterInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        UserDataManager.GetCharacterCostume3D(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B13;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        Utility.ResourceBoxUtility.CreateCostumeThumbnail(/* … */);
        Utility.ResourceBoxUtility.CreateCostumeThumbnail(/* … */);
        Utility.ResourceBoxUtility.CreateCostumeThumbnail(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public UnitType get_SubUnit()
    {
        return Result();
    }

}
