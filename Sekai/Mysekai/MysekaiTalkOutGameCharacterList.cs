// Sekai.Mysekai.MysekaiTalkOutGameCharacterList
namespace Sekai.Mysekai;

class MysekaiTalkOutGameCharacterList
{
    public MysekaiTalkOutGameCharacterList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Dispose()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B10;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B10;
        UI.UITextureLoader.Unload(/* … */);
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B10;
        UI.UITextureLoader.Unload(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void DisposeCancelTokenSource()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.MysekaiTalkOutGameCharacterList.Dispose);
    }

    public void SetAsFirstSibling()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.SetAsFirstSibling);

    B2:
        UnresolvedCall();
    }

    public UniTask SetAsync(Character2DModel[] character2DModelList, CancellationToken token)
    {
        // Async MoveNext: 2220 bytes, 138 blocks, 58 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MysekaiTalkOutGameCharacterList.SetCharacterList x1
        // Async call: Sekai.Mysekai.MysekaiTalkOutGameCharacterList.SetupCancellationToken x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.set_localScale x2
        // Generated implementations: 2, 2232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetBackground(CancellationToken token)
    {
        // Async MoveNext: 1500 bytes, 93 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.AssetBundleNames.GetCharacterArchiveMysekaiTalkBgName x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x3
        // Generated implementations: 2, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetCharacterAsync(Character2DModel character2DModel, UITextureLoader characterImage, GameObject characterObj, CancellationToken token)
    {
        // Async MoveNext: 1652 bytes, 95 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Character2DModel.get_CharacterId x2
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacterUnit x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x2
        // Async call: UnityEngine.GameObject.SetActive x3
        // Generated implementations: 2, 1664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetCharacterList(Character2DModel[] character2DModelList, CancellationToken token)
    {
        // Async MoveNext: 1252 bytes, 90 blocks, 39 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiTalkOutGameCharacterList.SetCharacterAsync x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private CancellationToken SetupCancellationToken(CancellationToken token)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = System.Threading.CancellationToken.None;
        System.Threading.CancellationToken.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        TailCall(System.Threading.CancellationTokenSource.get_Token);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

}
