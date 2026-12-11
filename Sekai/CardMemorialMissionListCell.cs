// Sekai.CardMemorialMissionListCell
namespace Sekai;

class CardMemorialMissionListCell
{
    public CardMemorialMissionListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(CardDetailMemorialViewData.MissionInfo missionInfo, Action<CardDetailMemorialViewData.MissionInfo> onClickCell)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B55;
        if (x9 == 0) goto B55;
        if (x0 == 0) goto B55;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B55;
        UnresolvedCall();
        if (x23 == 0) goto B55;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B13:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B18:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.GetFormat(/* … */);
        if (x22 == 0) goto B55;
        CallIndirect(x9);
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        if (x0 == 0) goto B55;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B54;
        if (x8 == 0) goto B55;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x23 == 0) goto B55;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B39:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B42:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B45:
        // cmp w8, #2
        if (ArmCondition.LS) goto B56;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B48:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B56;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B51:
        // cmp w8, #4
        if (ArmCondition.LS) goto B56;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B55;
        CallIndirect(x9);

    B54:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
    }

}
