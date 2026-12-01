// Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementButtonView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class InvalidPlacementButtonView
{
    public InvalidPlacementButtonView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementButtonView.Setup);
    }

    private void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementButtonView.Dispose);
    }

    private void OnValidateView(ValidateViewEvent evt)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementButtonView.UpdateDisplay);

    B2:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.InvalidPlacementButtonView.UpdateDisplay);

    B4:
        UnresolvedCall();
    }

    private void UpdateDisplay(int invalidPlacementCount)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B13;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B3;
        if (w0 == 0) goto B3;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B13;
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();
    }

}
