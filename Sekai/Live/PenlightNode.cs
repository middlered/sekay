// Sekai.Live.PenlightNode
namespace Sekai.Live;

class PenlightNode
{
    public PenlightNode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(NodeBase..ctor);
    }

    public override void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B36;
        Core.StageFactory.CreatePenlight(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B35;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B7:
        if (x21 == 0) goto B36;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x22 == 0) goto B36;
        Live.PenlightParameter.Initialize(/* … */);

    B14:
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B17:
        CallIndirect(x9);
        if (x24 == 0) goto B36;
        _ = UnityEngine.Object.name;
        _ = UnityEngine.Component.gameObject;
        if (x23 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B17;

    B20:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoPenlightModel>(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B36;
        Live.Model.MusicVideoModel.RegisterCutInPenlightModel(/* … */);
        goto B35;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x0 == 0) goto B36;
        Live.Model.MusicVideoModel.RegisterMainPenlightModel(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    public override string get_NodeName()
    {
        return Result();
    }

    protected override Dictionary<string, Object> get_TimelineBindingObject()
    {
        return Result();
    }

    protected override void set_TimelineBindingObject(Dictionary<string, Object> value)
    {
        TailCall(Unresolved);
    }

}
