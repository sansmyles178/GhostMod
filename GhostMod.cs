using System;
using MelonLoader;
using UnityEngine;

namespace GhostFusionMod
{
    public class GhostMod : MelonMod
    {
        public override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                ToggleGhostMode();
            }
        }

        private bool isGhost = false;

        public void ToggleGhostMode()
        {
            isGhost = !isGhost;
            MelonLogger.Msg($"Ghost Mode: {(isGhost ? "ON" : "OFF")}");
            
            if (isGhost)
            {
                RemoveFromPlayerList();
            }
            else
            {
                RestoreIdentity();
            }
        }

        private void RemoveFromPlayerList()
        {
            var playerList = GameObject.Find("FusionPlayerList");
            if (playerList != null)
            {
                MelonLogger.Msg("Found Player List");
            }
        }

        private void RestoreIdentity()
        {
            MelonLogger.Msg("Restoring Identity");
        }
    }
}
