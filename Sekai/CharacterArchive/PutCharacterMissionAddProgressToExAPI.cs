// Sekai.CharacterArchive.PutCharacterMissionAddProgressToExAPI
namespace Sekai.CharacterArchive;

class PutCharacterMissionAddProgressToExAPI
{
    public PutCharacterMissionAddProgressToExAPI(int characterId, CharacterMissionAddProgressToExRequest request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x1 == 0) goto B9;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();

    B7:

    B8:
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        System.Int64.ToString(/* … */);
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<CharacterMissionAddProgressToExRequest, UserCharacterMissionV2Response> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        UserDataManager.UpdateAll(/* … */);

    B8:
        if (x8 == 0) goto B10;
        TailJumpIndirect(x3);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
