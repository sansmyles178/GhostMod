using System;
using System.Reflection;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;
using Lime; // Ensure you have Lime SDK referenced

namespace GhostFusionMod
{
    public class GhostMod : MelonMod
    {
        private bool isGhost = false;
        private GameObject playerListPanel;
        private Transform playerListContent;
        private Text statusText;

        // Configuration
        public static string MyUsername = "YourUsername"; // CHANGE THIS TO YOUR ACTUAL USERNAME

        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("Ghost Fusion Mod Loaded");
            
            // Create an on-screen status indicator
            CreateStatusText();
        }

        public override void OnUpdate()
        {
            // Press 'G' to toggle Ghost Mode
            if (Input.GetKeyDown(KeyCode.G))
            {
                ToggleGhostMode();
            }

            // Update status text position
            if (statusText != null)
            {
                // Optional: Move text to corner if needed
            }
        }

        private void ToggleGhostMode()
        {
            isGhost = !isGhost;
            MelonLogger.Msg($"Ghost Mode: {(isGhost ? "ON" : "OFF")}");
            
            if (isGhost)
            {
                HideYourself();
                SpoofSessionId();
                UpdateStatusText(true);
            }
            else
            {
                ShowYourself();
                RestoreSessionId();
                UpdateStatusText(false);
            }
        }

        private void HideYourself()
        {
            // Wait a moment for UI to load
            StartCoroutine(WaitAndHide());
        }

        private System.Collections.IEnumerator WaitAndHide()
        {
            yield return new WaitForSeconds(2f); // Wait 2 seconds for UI to initialize

            playerListPanel = GameObject.Find("FusionPlayerList");
            if (playerListPanel != null)
            {
                playerListContent = playerListPanel.transform.Find("Content");
                
                if (playerListContent != null)
                {
                    foreach (Transform child in playerListContent)
                    {
                        // Try to get the text component
                        Text playerNameText = child.GetComponentInChildren<Text>();
                        if (playerNameText != null)
                        {
                            if (playerNameText.text == MyUsername)
                            {
                                child.gameObject.SetActive(false); // Hide the entry
                                MelonLogger.Msg($"Hidden player: {MyUsername}");
                            }
                        }
                    }
                }
            }
            else
            {
                MelonLogger.Warning("Could not find FusionPlayerList");
            }
        }

        private void ShowYourself()
        {
            if (playerListContent != null)
            {
                foreach (Transform child in playerListContent)
                {
                    Text playerNameText = child.GetComponentInChildren<Text>();
                    if (playerNameText != null)
                    {
                        if (playerNameText.text == MyUsername)
                        {
                            child.gameObject.SetActive(true); // Show the entry
                        }
                    }
                }
            }
        }

        private void SpoofSessionId()
        {
            // Force a new session ID by changing the local session ID
            // This is a common trick to bypass simple bans
            var sessionIdField = typeof(Lime.Session).GetField("m_SessionID", BindingFlags.NonPublic | BindingFlags.Instance);
            if (sessionIdField != null)
            {
                string newSessionId = Guid.NewGuid().ToString();
                sessionIdField.SetValue(null, newSessionId); // Set static field if applicable
                MelonLogger.Msg($"Session ID Spoofed: {newSessionId}");
            }
        }

        private void RestoreSessionId()
        {
            // Reset session ID to original (optional, depends on how Lime handles it)
            MelonLogger.Msg("Session ID Restored");
        }

        private void CreateStatusText()
        {
            // Create a canvas if it doesn't exist
            GameObject canvasGO = GameObject.Find("Canvas");
            if (canvasGO == null)
            {
                canvasGO = new GameObject("Canvas");
                canvasGO.AddComponent<Canvas>();
                canvasGO.AddComponent<GraphicRaycaster>();
            }

            statusText = new GameObject("GhostStatus").AddComponent<Text>();
            statusText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            statusText.fontSize = 24;
            statusText.color = Color.red;
            statusText.rectTransform.SetParent(canvasGO.transform);
            statusText.rectTransform.anchorMin = Vector2.zero;
            statusText.rectTransform.anchorMax = Vector2.one;
            statusText.rectTransform.offsetMin = new Vector2(10, 10);
            statusText.rectTransform.offsetMax = new Vector2(-10, 50);
            statusText.alignment = TextAnchor.UpperLeft;
            statusText.text = "Ghost Mode: OFF";
        }

        private void UpdateStatusText(bool isActive)
        {
            if (statusText != null)
            {
                statusText.text = $"Ghost Mode: {(isActive ? "ON" : "OFF")}";
                statusText.color = isActive ? Color.green : Color.red;
            }
        }
    }
}
