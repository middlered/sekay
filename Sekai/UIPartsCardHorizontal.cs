// Sekai.UIPartsCardHorizontal
namespace Sekai;

class UIPartsCardHorizontal
{
    public UIPartsCardHorizontal()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask CardAsyncLoad()
    {
        // Async MoveNext: 2104 bytes, 126 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetBundleNames.GetMemberSmallName x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.UIPartsCardHorizontal.Load x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask Initialize()
    {
        // Async MoveNext: 1288 bytes, 80 blocks, 32 conditional branches.
        // Async call: Sekai.UIPartsCardInfoView.Refresh x1
        // Async call: Sekai.UIPartsCardInfoView.SetActiveRarity x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask Load(CardTrainingType type, AssetLoader loader, string cardName)
    {
        // Async MoveNext: 1236 bytes, 68 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask Setup(int cardId, CardTrainingType trainingType, bool isRarity)
    {
        // Async MoveNext: 1220 bytes, 64 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(UserCard userCard)
    {
        // Async MoveNext: 1152 bytes, 66 blocks, 27 conditional branches.
        // Async call: System.String.op_Equality x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(int cardId, bool isRarity = false, CardTrainingType trainingType = (CardTrainingType)0)
    {
        // Async MoveNext: 1056 bytes, 59 blocks, 25 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberSmallName(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.AssetManager.Dispose);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateCard()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #0
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B8;
        UIPartsCardInfoView.SetActiveRarity(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w21, #0
        UIPartsCardInfoView.RefreshRarity(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
