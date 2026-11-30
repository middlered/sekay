// Sekai.GachaHairDetailDialog
namespace Sekai;

class GachaHairDetailDialog
{
    public GachaHairDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(int cardId, MasterCostume3D hairCostume3D)
    {
        // Async MoveNext: 2932 bytes, 187 blocks, 57 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CardUtility.GetUnitTypeOf x1
        // Async call: Sekai.CharacterUtility.IsMiku x2
        // Async call: Sekai.CostumeUtility.GetEnableCostume3DList x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Async call: Sekai.MasterDataManager.GetMasterCardCostume3DList x1
        // Async call: Sekai.MasterDataManager.GetMasterCostume3dModelNotAvailablePatterns x1
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacter x1
        // Async call: Sekai.MasterGameCharacter.get_FullName x3
        // Async call: Sekai.UnitUtility.GetName x1
        // Async call: Sekai.WordingManager.Get x6
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Async call: System.String.Format x5
        // Async call: System.String.Join x1
        // Async call: System.String.Replace x1
        // Async call: System.String.op_Equality x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x4
        // Async call: UnityEngine.GameObject.get_gameObject x2
        // Generated implementations: 3, 3052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
