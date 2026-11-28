using System;
using System.Reflection;
using MelonLoader;
using UnityEngine; // Removed 'using UnityEngine.UI;'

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
                SpoofSessionId();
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
                var listComponent = playerList.GetComponent<FusionPlayerList>();
                if (listComponent != null)
                {
                    foreach (var entry in listComponent.Entries)
                    {
                        entry.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void SpoofSessionId()
        {
            // Example: Change your local session ID
            var sessionId = Guid.NewGuid().ToString();
            MelonLogger.Msg($"Spoofed Session ID: {sessionId}");
        }

        private void RestoreIdentity()
        {
            MelonLogger.Msg("Restored Identity");
        }
    }
}
