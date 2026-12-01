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
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsThumbnail.Unload);

    B5:
        UnresolvedCall();
    }

    public UniTask InitializeAsync(MasterMusic masterMusic, MasterMusicVocal masterMusicVocal)
    {
        // Async MoveNext: 1440 bytes, 78 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1476 bytes total.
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

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x20 == 0) goto B5;
        CallIndirect(x9);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Material.SetFloat);

    B5:
        UnresolvedCall();
    }

    public UniTask PlayAsync()
    {
        // Async MoveNext: 1196 bytes, 79 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 3, 1412 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        // cmp w20, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B8;
        if (w20 != 0) goto B11;
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x19 == 0) goto B12;
        goto B17;

    B8:
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x20 == 0) goto B12;
        goto B10;

    B6:
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x19 == 0) goto B12;

    B17:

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
