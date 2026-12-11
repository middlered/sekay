// Sekai.CustomProfileMemberFilterDialog
namespace Sekai;

class CustomProfileMemberFilterDialog
{
    public CustomProfileMemberFilterDialog()
    {
        TailCall(Sekai.CharacterFilterDialog..ctor);
    }

    public CardList.FilterIllustVariant[] GetFilterIllustVariants()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) != 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public CardRarityFilterType[] GetFilterRarityTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) != 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public void SetActiveIllustVariantFilter(bool active)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActiveRarityFilter(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetFilterIllustVariants(CardList.FilterIllustVariant[] variants)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CardMemorialUtility.IsPublishedMemorializationFeature(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardList.NormalizeFilterIllustVariants(/* … */);
        if (x8 == 0) goto B10;

    B7:
        // cmp w22, w9
        if (ArmCondition.GE) goto B11;
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B10;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        return;
    }

    public void SetFilterRarityTypes(CardRarityFilterType[] rarity)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;

    B6:
        // cmp w9, w10
        if (ArmCondition.GE) goto B11;
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B10;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetMemorializationPublishBaseTime(long baseTime)
    {
        return;
    }

}
