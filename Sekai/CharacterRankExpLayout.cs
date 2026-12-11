// Sekai.CharacterRankExpLayout
namespace Sekai;

class CharacterRankExpLayout
{
    public CharacterRankExpLayout()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask CheckAnimation()
    {
        // Async MoveNext: 1296 bytes, 82 blocks, 35 conditional branches.
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_activeSelf x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Generated implementations: 2, 1308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool IsPlay()
    {
        // cmp x8, #0
        return Result();
    }

    public void Play(int startTotalExp, int endTotalExp, Action onFinished)
    {
        CharacterRankExpLayout.Stop(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);
    }

    private IEnumerator PlayCore(int startTotalExp, int endTotalExp, Action onFinished)
    {
        // Generated implementations: 7, 1456 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator PlayExpOnce(int totalExp)
    {
        // Generated implementations: 6, 1472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Setup(int totalExp, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LevelUtility.GetLvMax(/* … */);
        LevelUtility.GetLvFromExp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterLevel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w24, w21
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterLevel(/* … */);
        if (x23 == 0) goto B14;
        if (x0 == 0) goto B14;
        CharacterRankExpLayout.UpdateExp(/* … */);
        if (x0 == 0) goto B13;

    B8:
        TailCall(Sekai.UIPartsCharacterRankBadge.Setup);

    B9:
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterLevel(/* … */);
        if (x23 == 0) goto B14;
        if (x0 == 0) goto B14;
        CharacterRankExpLayout.UpdateExp(/* … */);
        if (x0 != 0) goto B8;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B18:
        UnityEngine.GameObject.SetActive(/* … */);

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B10;

    B6:
        if (x19 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B21;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B21:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B18;

    B11:
        UnresolvedCall();

    B10:
        return;
    }

    private void UpdateExp(int currectExp, int maxExp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        // cmp w9, w20
        if (ArmCondition.GE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B7:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B23;

    B15:
        goto B17;

    B16:
        if (x8 == 0) goto B23;

    B17:
        // cmp x22, x9
        if (ArmCondition.GE) goto B22;
        if (x20 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        // cmp x22, x23
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x22, x23
        if (ArmCondition.GE) goto B16;
        if (x0 == 0) goto B23;
        // cmp x22, x21
        UnityEngine.GameObject.SetActive(/* … */);
        goto B16;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

}
