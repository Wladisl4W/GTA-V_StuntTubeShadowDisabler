using GTA;
using System;
using System.Collections.Generic;

public class StuntTubeShadowDisabler : Script
{
    // Хеши моделей stunt труб
    private static readonly HashSet<int> StuntTubeHashes = new HashSet<int>
    {
        unchecked((int)3515328436u),  // stt_prop_stunt_tube_crn
        unchecked((int)138278167u),   // stt_prop_stunt_tube_crn2
        unchecked((int)1533556199u),  // stt_prop_stunt_tube_crn_15d
        unchecked((int)2138176025u),  // stt_prop_stunt_tube_crn_30d
        unchecked((int)1337911167u),  // stt_prop_stunt_tube_crn_5d
        unchecked((int)86064437u),    // stt_prop_stunt_tube_cross
        unchecked((int)779277682u),   // stt_prop_stunt_tube_end
        unchecked((int)3290136633u),  // stt_prop_stunt_tube_ent
        unchecked((int)2067301088u),  // stt_prop_stunt_tube_fn_01
        unchecked((int)2067301089u),  // stt_prop_stunt_tube_fn_02
        unchecked((int)2067301090u),  // stt_prop_stunt_tube_fn_03
        unchecked((int)2067301091u),  // stt_prop_stunt_tube_fn_04
        unchecked((int)2067301092u),  // stt_prop_stunt_tube_fn_05
        unchecked((int)1603346205u),  // stt_prop_stunt_tube_fork
        unchecked((int)1598548226u),  // stt_prop_stunt_tube_gap_01
        unchecked((int)1598548227u),  // stt_prop_stunt_tube_gap_02
        unchecked((int)1598548228u),  // stt_prop_stunt_tube_gap_03
        unchecked((int)894554243u),   // stt_prop_stunt_tube_hg
        unchecked((int)1025978577u),  // stt_prop_stunt_tube_jmp
        unchecked((int)1326581024u),  // stt_prop_stunt_tube_jmp2
        unchecked((int)3766263290u),  // stt_prop_stunt_tube_l
        unchecked((int)237402445u),   // stt_prop_stunt_tube_m
        unchecked((int)3059634586u),  // stt_prop_stunt_tube_qg
        unchecked((int)2081936690u),  // stt_prop_stunt_tube_s
        unchecked((int)3124504613u),  // stt_prop_stunt_tube_speed
        unchecked((int)1322181531u),  // stt_prop_stunt_tube_speeda
        unchecked((int)993442923u),   // stt_prop_stunt_tube_speedb
        unchecked((int)1124049486u),  // stt_prop_stunt_tube_xs
        unchecked((int)1125864094u),  // stt_prop_stunt_tube_xxs
        unchecked((int)2709551525u),  // stt_prop_track_tube_01
        unchecked((int)2472074582u),  // stt_prop_track_tube_02
    };

    private static readonly HashSet<int> processedEntities = new HashSet<int>();

    private const float CheckRadius = 250f;
    private const int CheckInterval = 2000;

    private int lastTick = 0;

    public StuntTubeShadowDisabler()
    {
        Tick += OnTick;
    }

    private void OnTick(object sender, EventArgs e)
    {
        int gameTime = Game.GameTime;

        if (gameTime - lastTick < CheckInterval)
            return;

        lastTick = gameTime;

        Ped player = Game.Player.Character;
        if (player == null || !player.Exists())
            return;

        Prop[] nearbyProps = World.GetNearbyProps(player.Position, CheckRadius);

        if (nearbyProps == null || nearbyProps.Length == 0)
            return;

        foreach (Prop prop in nearbyProps)
        {
            if (prop == null || !prop.Exists())
                continue;

            int modelHash = (int)prop.Model.Hash;
            if (!StuntTubeHashes.Contains(modelHash))
                continue;

            if (processedEntities.Contains(prop.Handle))
                continue;

            // Отключаем тень (непрозрачность 254/255 — визуально не отличимо)
            prop.Opacity = 254;
            processedEntities.Add(prop.Handle);
        }
    }
}
