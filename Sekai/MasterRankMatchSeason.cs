// Sekai.MasterRankMatchSeason
namespace Sekai;

class MasterRankMatchSeason
{
    public MasterRankMatchSeason()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.TimestampToDateTime(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

}
