// Sekai.MusicShopVocalFilterContent
namespace Sekai;

class MusicShopVocalFilterContent
{
    public MusicShopVocalFilterContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnSelectedVirtualSingerAll(bool isOn)
    {
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x8 == 0) goto B8;
        MusicShopVocalFilterContent.OnSelectedVirtualSingerGameCharacter(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        MusicShopVocalFilterContent.OnSelectedVirtualSingerOutSide(/* … */);
        if (x0 == 0) goto B8;
        _ = MusicShop.VocalTypeFilteredData.IsAllVirtualSingerCharacter;
        if (x19 == 0) goto B8;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B8:
        UnresolvedCall();
    }

    private void OnSelectedVirtualSingerGameCharacter(bool isOn, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B6;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B9;

    B6:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B9:
        MusicShopVocalFilterContent.SetCheckCharacterCheckBoxes(/* … */);
        if (x0 == 0) goto B12;
        _ = MusicShop.VocalTypeFilteredData.IsAllVirtualSingerCharacter;
        if (x19 == 0) goto B12;
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnSelectedVirtualSingerOutSide(bool isOn)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UIPartsCheckBox.set_Check(/* … */);
        if (x0 == 0) goto B5;
        _ = MusicShop.VocalTypeFilteredData.IsAllVirtualSingerCharacter;
        if (x19 == 0) goto B5;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B5:
        UnresolvedCall();
    }

    private void SetCheckAllCheckBox()
    {
        if (x0 == 0) goto B3;
        _ = MusicShop.VocalTypeFilteredData.IsAllVirtualSingerCharacter;
        if (x19 == 0) goto B3;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B3:
        UnresolvedCall();
    }

    private void SetCheckCharacterCheckBoxes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetCheckOutSideCheckBox()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B3:
        UnresolvedCall();
    }

    public void Setup(VocalTypeFilteredData filteredData)
    {
        // Generated implementations: 3, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicShop.VocalTypeFilteredData>(/* … */);
        UnresolvedCall();
        MusicShopVocalFilterContent.SetCheckCharacterCheckBoxes(/* … */);
        if (x25 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.HS) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B17;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        if (x0 == 0) goto B17;
        UIPartsCharacterIconAndCheckBox.ApplySerializeFieldSetting(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B5;

    B10:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x0 == 0) goto B17;
        _ = MusicShop.VocalTypeFilteredData.IsAllVirtualSingerCharacter;
        if (x20 == 0) goto B17;
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Sekai.UIPartsCheckBox.set_OnPointerClickAction);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public VocalTypeFilteredData get_FilteredData()
    {
        return Result();
    }

    private void set_FilteredData(VocalTypeFilteredData value)
    {
        TailCall(Unresolved);
    }

}
