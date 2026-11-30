// Sekai.CheerfulCarnivalResultStartView
namespace Sekai;

class CheerfulCarnivalResultStartView
{
    public CheerfulCarnivalResultStartView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Finalize()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B2:
        UnresolvedCall();
    }

    public UniTask InitializeAsync(MasterMusic masterMusic, MasterMusicVocal masterMusicVocal)
    {
        // Async MoveNext: 1484 bytes, 81 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1520 bytes total.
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

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Material.SetFloat);

    B8:
        UnresolvedCall();
    }

    public UniTask PlayAsync()
    {
        // Async MoveNext: 1252 bytes, 82 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 3, 1468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SkipAnimationTo(CheerfulCarnivalResultStartView.AnimationType type)
    {
        if (x0 == 0) goto B12;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        if (w20 == 0) goto B6;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #2
        if (ArmCondition.NE) goto B11;
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x19 == 0) goto B12;
        goto B10;

    B6:
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x19 == 0) goto B12;
        goto B10;

    B8:
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x20 == 0) goto B12;

    B10:
        UnityEngine.Animator.Play(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public CheerfulCarnivalResultStartView.AnimationType get_CurrentAnimation()
    {
        return Result();
    }

}
