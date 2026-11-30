// Sekai.VirtualLive.Info.Cell.VirtualLiveScheduleCell
namespace Sekai.VirtualLive.Info.Cell;

class VirtualLiveScheduleCell
{
    public VirtualLiveScheduleCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(VirtualLiveInfoScheduleData.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w8, #0
        if (x0 != 0) goto B6;
        goto B30;

    B5:
        if (x0 == 0) goto B30;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B10;
        goto B12;

    B10:
        if (x8 == 0) goto B30;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B30;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B15:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        if (x21 == 0) goto B30;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TimeUtility.TimestampToDateTime(/* … */);
        goto B23;

    B21:
        if (x8 == 0) goto B30;

    B23:
        Extensions.DateTimeExtenstions.ToHourAndMinuteString(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        if (x23 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B26:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        if (x21 == 0) goto B30;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B30;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

}
