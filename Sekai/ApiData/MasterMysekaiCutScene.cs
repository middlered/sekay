// Sekai.ApiData.MasterMysekaiCutScene
namespace Sekai.ApiData;

class MasterMysekaiCutScene
{
    public MasterMysekaiCutScene()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Enum.Parse(/* … */);
        if (x0 == 0) goto B11;
        // cmp x8, x9
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

}
