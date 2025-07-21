using Mirror;

public class ModeManager : NetworkBehaviour
{
    [SyncVar] public int mode;
    public static int staticMode;
    public enum GAMEMODE
    {
        None,
        collaborationMode,
        BattleMode
    }

    private void FixedUpdate()
    {
        if (mode == 0)
            mode = staticMode;
    }
}
