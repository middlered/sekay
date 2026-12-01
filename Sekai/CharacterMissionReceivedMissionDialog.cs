// Sekai.CharacterMissionReceivedMissionDialog
namespace Sekai;

class CharacterMissionReceivedMissionDialog
{
    public CharacterMissionReceivedMissionDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(UserCharacterMissionV2Status[] reportedMissions)
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w9 == 0) goto B34;

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B32;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B37;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B30;
        if (x0 == 0) goto B30;
        MasterDataManager.GetCharacterMissionV2(/* … */);
        CharacterArchiveMissionUtility.GetNearestParameterGroupIfExMission(/* … */);
        if (x22 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        goto B21;

    B20:

    B21:
        UnresolvedCall();
        CallConstructor<CharacterMissionRewardCell.ViewData>(/* … */);
        if (x23 == 0) goto B30;
        CharacterArchiveMissionUtility.ReplaceMissionSentence(/* … */);
        if (x24 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B15;

    B25:
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B30:
        UnresolvedCall();
    }

}
