// Sekai.Mysekai.LearnSiteEnvironmentEffectPlayer
namespace Sekai.Mysekai;

class LearnSiteEnvironmentEffectPlayer
{
    public LearnSiteEnvironmentEffectPlayer(MasterMysekaiPhenomena phenomena)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public UniTask Play()
    {
        // Async MoveNext: 2036 bytes, 119 blocks, 51 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x2
        // Async call: Sekai.Mysekai.HarvestUtility.ShowLearnPhenomenaDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 4, 2068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
