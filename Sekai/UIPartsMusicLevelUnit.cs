// Sekai.UIPartsMusicLevelUnit
namespace Sekai;

class UIPartsMusicLevelUnit
{
    public UIPartsMusicLevelUnit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Setup(MusicDifficulty difficulty, int musicLevel, int cellNum, bool isPlus = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        // cmp w23, #6
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B26;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B26;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        // cmp w22, #6
        if (ArmCondition.NE) goto B10;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B10:
        if (x0 == 0) goto B26;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        // cmp w22, #6
        if (x0 == 0) goto B26;
        // cmp w22, #6
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        MusicUtility.FormatPlayLevel(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B26;
        CallIndirect(x9);
        return;

    B26:
        UnresolvedCall();
    }

}
