// Sekai.VirtualLive.Info.VirtualLiveInfoLiveDetailContent
namespace Sekai.VirtualLive.Info;

class VirtualLiveInfoLiveDetailContent
{
    public VirtualLiveInfoLiveDetailContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B40;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x20 == 0) goto B37;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B38;
        // cmp w10, w9
        if (ArmCondition.LO) goto B35;
        // cmp x8, x1
        if (ArmCondition.NE) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B51:
        if (x9 == 0) goto B52;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B52:
        UnresolvedCall();
        goto B53;

    B31:

    B53:
        CallIndirect(x9);

    B33:
        if (x20 != 0) goto B41;
        return;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B51;
        goto B33;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetPerformerIonConfigurations(IUIPartsCharacterIconConfiguration[] livePerformerIconConfigurations, IUIPartsCharacterIconConfiguration[] afterEventPerformerIconConfigurations)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override UniTask Setup(MasterVirtualLive master)
    {
        // Async MoveNext: 1084 bytes, 65 blocks, 22 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.MasterVirtualLive.get_HasAfterEvent x1
        // Async call: Sekai.VirtualLive.Info.VirtualLiveDetailContentCell.Setup x3
        // Async call: Sekai.WordingManager.Get x2
        // Async call: UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild x1
        // Generated implementations: 2, 1096 bytes total.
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

}
