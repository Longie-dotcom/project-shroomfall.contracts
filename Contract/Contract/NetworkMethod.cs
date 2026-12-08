namespace Contract
{
    public static class NetworkMethod
    {
        #region Event
        public const string OnEntityActed = "OnEntityActed";
        public const string OnEntityVitalChanged = "OnEntityVitalChanged";
        public const string OnPlayerCharacteristicSync = "OnPlayerCharacteristicSync";
        public const string OnPlayerEffectSync = "OnPlayerEffectSync";
        public const string OnInventoryItemChanged = "OnInventoryItemChanged";
        public const string OnInventoryCleared = "OnInventoryCleared";
        public const string OnEconomicUpdated = "OnEconomicUpdated";
        public const string OnEntitySpawned = "OnEntitySpawned";
        public const string OnEntityDespawned = "OnEntityDespawned";
        public const string OnEntityAppearanceChanged = "OnEntityAppearanceChanged";
        public const string OnEntityOwnershipChanged = "OnEntityOwnershipChanged";
        public const string OnMessageChatted = "OnMessageChatted";
        public const string OnNotificationPushed = "OnNotificationPushed";
        public const string OnPlayerRespawned = "OnPlayerRespawned";
        public const string OnQuestProgressUpdated = "OnQuestProgressUpdated";
        public const string OnPlayerBanned = "OnPlayerBanned";

        public const string OnDefinitionUpdated = "OnDefinitionUpdated";

        public const string OnTelemetrySended = "OnTelemetrySended";
        public const string OnRoomStateChanged = "OnRoomStateChanged";
        public const string OnRoomSyncChanged = "OnRoomSyncChanged";
        public const string OnUserConnectionChanged = "OnUserConnectionChanged";
        public const string OnUserSessionChanged = "OnUserSessionChanged";
        #endregion

        #region Request
        public const string Move = "Move";
        public const string Chat = "Chat";
        #endregion
    }
}