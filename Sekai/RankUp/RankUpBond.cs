// Sekai.RankUp.RankUpBond
namespace Sekai.RankUp;

class RankUpBond
{
    public RankUpBond()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void DestroyLive2D()
    {
        if (x0 == 0) goto B3;
        ScreenLayerLive2DCharacter.DestroyCharacter(/* … */);
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    private void DisableAllEffect()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public UniTask Play(CancellationToken token)
    {
        // Async MoveNext: 1452 bytes, 85 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.CharacterUtility.GetCharacterUnitColor x1
        // Async call: Sekai.ScreenLayerLive2DCharacter.ShowCharacter x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1464 bytes total.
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

    public UniTask Setup(int characterId1, int characterId2, int beforeRank, int afterRank, int live2DSortingOrder)
    {
        // Async MoveNext: 1192 bytes, 70 blocks, 32 conditional branches.
        // Async call: Sekai.UIPartsBondRankBadge.Setup x2
        // Generated implementations: 2, 1204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupLive2DAsync(int sortingOrder)
    {
        // Async MoveNext: 2352 bytes, 150 blocks, 55 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.BondsUtility.GenerateViewUnitType x1
        // Async call: Sekai.ScreenLayerLive2DCharacter.SetAnimationNormalizeTime x1
        // Async call: Sekai.ScreenLayerLive2DCharacter.SetCanvasSortingOrder x1
        // Async call: Sekai.ScreenLayerLive2DCharacter.SetShowWait x1
        // Async call: Sekai.ScreenLayerLive2DCharacter.SetVisibleTalkWindowAll x1
        // Async call: Sekai.ScreenLayerLive2DCharacter.SetupCharacters x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.RebuildScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 4, 2444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_CompleteAnimation()
    {
        return Result();
    }

}
