// Sekai.ScreenLayerCharacterProfile
namespace Sekai;

class ScreenLayerCharacterProfile
{
    public ScreenLayerCharacterProfile()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;

    B11:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B7:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CharacterProfileContent.UnloadAssets);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        CharacterProfileContent.Initialize(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterCharacterProfileList(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B10;
        CharacterProfileContent.Setup(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        HeaderUtility.ShowMenuButton(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public MasterCharacterProfile get_currentProfile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

}
