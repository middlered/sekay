// Sekai.ChallengeLiveStageGauge
namespace Sekai;

class ChallengeLiveStageGauge
{
    public ChallengeLiveStageGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public IEnumerator AddCountUp(int getPoint, float duration, CancellationToken token)
    {
        // Generated implementations: 6, 612 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ChallengeLiveStageGauge.<AddCountUp>d__12>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public UniTask Countup(float duration, int characterId, int startRank, int startPoint, int getPoint, CancellationToken token)
    {
        // Async MoveNext: 1016 bytes, 51 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ChallengeLiveStageGauge.Setup x3
        // Async call: Sekai.ChallengeLiveUtility.GetChallengeLiveStageRandAndCurrentPoint x2
        // Async call: Sekai.ChallengeLiveUtility.GetChallengeLiveStageTotalPoint x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1028 bytes total.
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

    public void Setup(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UserDataManager.GetCurrentChallengeLiveSoloStages(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        TailCall(Sekai.ChallengeLiveStageGauge.Setup);

    B5:
        UnresolvedCall();
    }

    public void Setup(int characterId, int targetRank, int targetPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        UserDataManager.CheckChallengeLivExStage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w23 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterChallengeLiveStageEx(/* … */);
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B30;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B8;
        goto B30;

    B11:
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterChallengeLiveStage(/* … */);
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B30;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B15;

    B30:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B27;

    B31:
        CallIndirect(x9);
        if (x0 == 0) goto B27;

    B20:
        ChallengeLiveStageBadge.Setup(/* … */);
        if (x0 == 0) goto B27;
        UIPartsGaugeExp.Setup(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B23:
        if (x0 == 0) goto B27;
        TailCall(Sekai.UIPartsDeformationCharacterIcon.set_CharacterId);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public bool get_VisibleRestTextMesh()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsGaugeExp.get_VisibleRestTextMesh);

    B5:
        UnresolvedCall();
    }

    public void set_VisibleRestTextMesh(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsGaugeExp.set_VisibleRestTextMesh);

    B5:
        UnresolvedCall();
    }

}
