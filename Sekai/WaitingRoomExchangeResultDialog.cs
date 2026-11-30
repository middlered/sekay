// Sekai.WaitingRoomExchangeResultDialog
namespace Sekai;

class WaitingRoomExchangeResultDialog
{
    public WaitingRoomExchangeResultDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(Dictionary<int, ScreenLayerWaitingRoom.MaterialData> currentMatDataDict, Dictionary<int, ScreenLayerWaitingRoom.MaterialData> afterMatDataDict)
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

    B2:
        if (x21 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        if (w9 == 0) goto B33;
        if (x22 == 0) goto B32;
        if (x24 == 0) goto B32;
        if (x21 == 0) goto B32;
        UIPartsNumberChanger.SetUp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        if (x22 == 0) goto B32;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B32;
        UIPartsNumberChanger.set_ItemName(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B32;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        if (x26 == 0) goto B32;
        if (x23 == 0) goto B32;
        if (x21 == 0) goto B32;
        UIPartsNumberChanger.SetUp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B32;
        if (x22 == 0) goto B32;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B32;
        UIPartsNumberChanger.set_ItemName(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<ThumbnailRoot.UserResourceData>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();

    B25:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<ThumbnailRoot.UserResourceData>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        goto B29;

    B28:
        if (x20 == 0) goto B32;

    B29:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B32;
        ThumbnailRoot.SetThumbnail(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

}
