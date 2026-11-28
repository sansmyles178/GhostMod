using System;
using System.IO;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace GhostMod
{
    public class GhostMod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Ghost Mod Loaded");
            
            // 1. Read your nickname from user.dat
            string userDataPath = Path.Combine(Application.dataPath, "..", "UserData", "user.dat");
            string myNickname = "";
            
            if (File.Exists(userDataPath))
            {
                string content = File.ReadAllText(userDataPath);
                // Find the nickname in the JSON text
                int start = content.IndexOf("\"nickname\"") + 14;
                int end = content.IndexOf("\"", start);
                if (start > 13 && end > start)
                {
                    myNickname = content.Substring(start, end - start);
                }
            }

            // 2. Hide your nickname from the Fusion Player List
            HideFromPlayerList(myNickname);
            
            // 3. Bypass Ban/Kick (Spoof Session ID)
            BypassBanKick();
        }

        private void HideFromPlayerList(string nickname)
        {
            // Find the Fusion Player List UI
            var playerList = GameObject.Find("FusionPlayerList");
            if (playerList != null)
            {
                // Get the component that manages the list
                // Note: The class name might be 'FusionPlayerList' or 'PlayerListManager'
                var listComp = playerList.GetComponent<FusionPlayerList>();
                
                if (listComp != null)
                {
                    // Loop through all entries and hide yours
                    foreach (var entry in listComp.Entries)
                    {
                        if (entry.nickname == nickname)
                        {
                            entry.gameObject.SetActive(false); // Hide your UI entry
                        }
                    }
                }
            }
        }

        private void BypassBanKick()
        {
            // Find the session manager
            var sessionManager = GameObject.Find("FusionSessionManager");
            if (sessionManager != null)
            {
                var sessionComp = sessionManager.GetComponent<FusionSessionManager>();
                if (sessionComp != null)
                {
                    // Generate a new random ID to spoof your session
                    string newId = Guid.NewGuid().ToString();
                    
                    // Use reflection to set the internal session ID field
                    // This tricks the server into thinking you are a new player
                    var sessionType = sessionComp.GetType();
                    var sessionIdField = sessionType.GetField("sessionId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    
                    if (sessionIdField != null)
                    {
                        sessionIdField.SetValue(sessionComp, newId);
                        MelonLogger.Msg("Session ID Spoofed: " + newId);
                    }
                }
            }
        }
    }
}
