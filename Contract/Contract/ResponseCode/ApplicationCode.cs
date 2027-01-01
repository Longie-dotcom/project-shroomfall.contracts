namespace ResponseCode
{
    public class ApplicationCode
    {
        private static string Code(string className, string problem) => CodeFormatter.Create("application", className, problem);

        #region Features
        public static class AdminHandlerCode
        {
            private static string Format(string problem) => Code("admin-handler", problem);

            // Push Notification Handler
            public static string PushNotificationMessageInvalid = Format("push-notification-message-invalid");
            public static string PushNotificationObjectiveInvalid = Format("push-notification-objective-invalid");
        }

        public static class ConnectionHandlerCode
        {
            private static string Format(string problem) => Code("connection-handler", problem);

            // Unload Character Handler
            public static string UnloadCharacterPlayerInstanceNotFound = Format("unload-character-player-instance-not-found");
            public static string UnloadCharacterTransformMissing = Format("unload-character-transform-missing");
            
            // Load Character Handler
            public static string LoadCharacterUnauthorizedPlayer = Format("load-character-unauthorized-player");

            // Resync Character Handler
            public static string ResyncCharacterNotLoaded = Format("resync-character-not-loaded");

            // Create Character Handler
            public static string CreateCharacterRoomInvalid = Format("create-character-room-invalid");
            public static string CreateCharacterAppearanceInvalid = Format("create-character-appearance-invalid");
        }

        public static class DesignHandlerCode
        {
            private static string Format(string problem) => Code("design-handler", problem);

            // Fetch Entity Definition Detail Handler
            public static string EntityDefinitionNotFound = Format("entity-definition-not-found");

            // Update Localization Entry Handler
            public static string LocalizationEntryNotFound = Format("localization-entry-not-found");

            // Currency Bundle Definition Handlers
            public static string CurrencyBundleDefinitionNotFound = Format("currency-bundle-definition-not-found");

            // Daily Reward Definition Handlers
            public static string DailyRewardDefinitionAlreadyExists = Format("daily-reward-definition-already-exists");
            public static string DailyRewardDefinitionNotFound = Format("daily-reward-definition-not-found");
            public static string DailyRewardItemNotFound = Format("daily-reward-item-not-found");

            // Import Effect Definitions Handler
            public static string EffectFilePayloadEmpty = Format("effect-file-payload-empty");
            public static string EffectFileInvalidJson = Format("effect-file-invalid-json");
            public static string EffectFileSchemaParseFailed = Format("effect-file-schema-parse-failed");

            // Import Entity Definitions Handler
            public static string EntityFilePayloadEmpty = Format("entity-file-payload-empty");
            public static string EntityFileInvalidJson = Format("entity-file-invalid-json");
            public static string EntityFileSchemaParseFailed = Format("entity-file-schema-parse-failed");

            // Import Item Definitions Handler
            public static string ItemFilePayloadEmpty = Format("item-file-payload-empty");
            public static string ItemFileInvalidJson = Format("item-file-invalid-json");
            public static string ItemFileSchemaParseFailed = Format("item-file-schema-parse-failed");

            // Import Room Definition Handler
            public static string RoomFilePayloadEmpty = Format("room-file-payload-empty");
            public static string RoomFileInvalidJson = Format("room-file-invalid-json");
            public static string RoomFileSchemaParseFailed = Format("room-file-schema-parse-failed");

            // Import Run Definition Handler
            public static string RunFilePayloadEmpty = Format("run-file-payload-empty");
            public static string RunFileInvalidJson = Format("run-file-invalid-json");
            public static string RunFileSchemaParseFailed = Format("run-file-schema-parse-failed");
            public static string RunLevelsInvalid = Format("run-levels-invalid");
            public static string RunRoomInvalid = Format("run-room-invalid");

            // Import Localization Entry Handler
            public static string LocalizationFilePayloadEmpty = Format("localization-file-payload-empty");
            public static string LocalizationFileInvalidJson = Format("localization-file-invalid-json");
            public static string LocalizationFileSchemaParseFailed = Format("localization-file-schema-parse-failed");
        }

        public static class ReportHandlerCode
        {
            private static string Format(string problem) => Code("report-handler", problem);

            // Create Player Report Handler
            public static string ImageMissing = Format("image-missing");
            public static string ImageTooLarge = Format("image-too-large");
            public static string ImageTypeInvalid = Format("image-type-invalid");
            public static string TargetPlayerNotFound = Format("target-player-not-found");
            public static string TargetIsReporter = Format("target-is-reporter");
            public static string ReporterNotFound = Format("reporter-not-found");
            public static string TooManyPendingReports = Format("too-many-pending-reports");

            // Resolve Player Report Handler
            public static string ReportNotFound = Format("report-not-found");
            public static string TargetUserNotFound = Format("target-user-not-found");

            // Player Owner Handler (game service)
            public static string PlayerInstanceIdMissing = Format("player-instance-id-missing");
        }

        public static class PaymentHandlerCode
        {
            private static string Format(string problem) => Code("payment-handler", problem);

            // Buy Currency Bundle Handler
            public static string CurrencyBundleNotFound = Format("currency-bundle-not-found");
            public static string CurrencyBundleExpired = Format("currency-bundle-expired");

            // Credit Currency Handler (game service)
            public static string CreditCurrencyAmountInvalid = Format("credit-currency-amount-invalid");
            public static string CreditCurrencySessionNotFound = Format("credit-currency-session-not-found");
            public static string CreditCurrencyPlayerInstanceNotFound = Format("credit-currency-player-instance-not-found");
            public static string CreditCurrencyEconomicMissing = Format("credit-currency-economic-missing");
        }

        public static class GameHandlerCode
        {
            private static string Format(string problem) => Code("game-handler", problem);

            // Back Home Handler
            public static string BackHomeSessionNotFound = Format("back-home-session-not-found");
            public static string BackHomePlayerInstanceNotFound = Format("back-home-player-instance-not-found");
            public static string BackHomeOwnershipInstanceNotFound = Format("back-home-ownership-instance-not-found");

            // Enter Hub Handler
            public static string EnterHubInvalidHubRoom = Format("enter-hub-invalid-hub-room");
            public static string EnterHubSessionNotFound = Format("enter-hub-session-not-found");
            public static string EnterHubPlayerInstanceNotFound = Format("enter-hub-player-instance-not-found");

            // Tutorial Handlers
            public static string TutorialSessionNotFound = Format("tutorial-session-not-found");
            public static string TutorialPlayerInstanceNotFound = Format("tutorial-player-instance-not-found");
            public static string TutorialOwnershipMissing = Format("tutorial-ownership-missing");
            public static string TutorialStepInvalid = Format("tutorial-step-invalid");
            public static string TutorialNotOnBoat = Format("tutorial-not-on-boat");
            public static string TutorialEnemiesRemaining = Format("tutorial-enemies-remaining");

            // Move Handler
            public static string MoveSessionNotFound = Format("move-session-not-found");
            public static string MovePlayerInstanceNotFound = Format("move-player-instance-not-found");
            public static string MoveTransformMissing = Format("move-transform-missing");

            // Update Appearance Handler
            public static string UpdateAppearanceSessionNotFound = Format("update-appearance-session-not-found");
            public static string UpdateAppearancePlayerInstanceNotFound = Format("update-appearance-player-instance-not-found");
            public static string UpdateAppearanceComponentMissing = Format("update-appearance-component-missing");
            public static string UpdateAppearanceTransformMissing = Format("update-appearance-transform-missing");
            public static string UpdateAppearanceLayerInvalid = Format("update-appearance-layer-invalid");

            // Update Ownership Handler
            public static string UpdateOwnershipSessionNotFound = Format("update-ownership-session-not-found");
            public static string UpdateOwnershipPlayerInstanceNotFound = Format("update-ownership-player-instance-not-found");
            public static string UpdateOwnershipComponentMissing = Format("update-ownership-component-missing");
            public static string UpdateOwnershipTransformMissing = Format("update-ownership-transform-missing");

            // Chat Handler
            public static string ChatSessionNotFound = Format("chat-session-not-found");
            public static string ChatPlayerInstanceNotFound = Format("chat-player-instance-not-found");
            public static string ChatOwnershipMissing = Format("chat-ownership-missing");
            public static string ChatMessageInvalid = Format("chat-message-invalid");
            public static string ChatTooFrequent = Format("chat-too-frequent");

            // Use Item Handler
            public static string UseItemSessionNotFound = Format("use-item-session-not-found");
            public static string UseItemPlayerInstanceNotFound = Format("use-item-player-instance-not-found");
            public static string UseItemActionComponentMissing = Format("use-item-action-component-missing");

            // Craft Item Handler
            public static string CraftItemSessionNotFound = Format("craft-item-session-not-found");
            public static string CraftItemPlayerInstanceNotFound = Format("craft-item-player-instance-not-found");

            // Buy Item Handler
            public static string BuyItemSessionNotFound = Format("buy-item-session-not-found");
            public static string BuyItemPlayerInstanceNotFound = Format("buy-item-player-instance-not-found");

            // Sell Item Handler
            public static string SellItemSessionNotFound = Format("sell-item-session-not-found");
            public static string SellItemPlayerInstanceNotFound = Format("sell-item-player-instance-not-found");

            // Storage Handler
            public static string UseStorageSessionNotFound = Format("use-storage-session-not-found");
            public static string UseStoragePlayerInstanceNotFound = Format("use-storage-player-instance-not-found");

            // Daily Reward Handlers
            public static string ClaimDailyRewardSessionNotFound = Format("claim-daily-reward-session-not-found");
            public static string ClaimDailyRewardPlayerInstanceNotFound = Format("claim-daily-reward-player-instance-not-found");
            public static string ClaimDailyRewardEconomicMissing = Format("claim-daily-reward-economic-missing");
            public static string ClaimDailyRewardTransformMissing = Format("claim-daily-reward-transform-missing");
            public static string ClaimDailyRewardItemNotFound = Format("claim-daily-reward-item-not-found");
            public static string ClaimDailyRewardNotConfigured = Format("claim-daily-reward-not-configured");
            public static string ClaimDailyRewardAlreadyClaimed = Format("claim-daily-reward-already-claimed");

            // Drop Item Handler
            public static string DropItemSessionNotFound = Format("drop-item-session-not-found");
            public static string DropItemPlayerInstanceNotFound = Format("drop-item-player-instance-not-found");
            public static string DropItemTransformMissing = Format("drop-item-transform-missing");

            // Destroy World Object Handler
            public static string DestroyWorldObjectSessionNotFound = Format("destroy-world-object-session-not-found");
            public static string DestroyWorldObjectPlayerInstanceNotFound = Format("destroy-world-object-player-instance-not-found");
            public static string DestroyWorldObjectTargetNotFound = Format("destroy-world-object-target-not-found");
            public static string DestroyWorldObjectNotPersonalRoom = Format("destroy-world-object-not-personal-room");
            public static string DestroyWorldObjectNotPickable = Format("destroy-world-object-not-pickable");
            public static string DestroyWorldObjectPlantNotRipe = Format("destroy-world-object-plant-not-ripe");

            // Fetch Top Players Handler
            public static string FetchTopPlayersCountInvalid = Format("fetch-top-players-count-invalid");
            public static string FetchTopPlayersClassInvalid = Format("fetch-top-players-class-invalid");
        }

        public static class QuestHandlerCode
        {
            private static string Format(string problem) => Code("quest-handler", problem);

            // Create Quest Handler
            public static string QuestConfigInvalid = Format("quest-config-invalid");

            // Deliver Quest Handler
            public static string PlayerInstanceIDNotFoundDeliver = Format("player-instance-id-not-found-deliver");
            public static string PlayerInstanceNotFoundDeliver = Format("player-instance-not-found-deliver");
            public static string CanNotDeliverQuest = Format("can-not-deliver-quest");

            // Gacha Reward Handler
            public static string PlayerInstanceIDNotFoundGacha = Format("player-instance-id-not-found-gacha");
            public static string PlayerInstanceNotFoundGacha = Format("player-instance-not-found-gacha");
            public static string CanNotReceiveReward = Format("can-not-receive-reward");

            // Accept Quest Handler
            public static string PlayerInstanceIDNotFoundAcceptQuest = Format("player-instance-id-not-found-accept-quest");
            public static string PlayerInstanceNotFoundAcceptQuest = Format("player-instance-not-found-accept-quest");
            public static string CanNotAcceptQuest = Format("can-not-accept-quest");
        }

        public static class IdentityHandlerCode
        {
            private static string Format(string problem) => Code("identity-handler", problem);

            // Login Handler
            public static string LoginEmailRequired = Format("login-email-required");
            public static string LoginPasswordRequired = Format("login-password-required");
            public static string LoginInvalidCredentials = Format("login-invalid-credentials");

            // Refresh Token Handler
            public static string RefreshTokenUserNotFound = Format("refresh-token-user-not-found");

            // Register Handler
            public static string RegisterEmailRequired = Format("register-email-required");
            public static string RegisterEmailAlreadyExists = Format("register-email-already-exists");
            public static string NameAlreadyExists = Format("name-already-exists");

            // Google Auth Handler
            public static string GoogleAuthValidationFailed = Format("gooogle-auth-validation-failed");
            public static string GoogleIdTokenMissing = Format("gooogle-id-token-missing");
            public static string GoogleAuthPayloadMissing = Format("gooogle-auth-payload-missing");

            // Update Profile Handler
            public static string UpdateProfileUserNotFound = Format("update-profile-user-not-found");

            // Change Password Handler
            public static string ChangePasswordUserNotFound = Format("change-password-user-not-found");

            // Manage User Handlers
            public static string ManageUserNotFound = Format("manage-user-not-found");
            public static string ManageUserSelfChange = Format("manage-user-self-change");
        }
        #endregion

        #region Services
        // Design Service
        public static class ComponentDiscoveryRegistryCode
        {
            private static string Format(string problem) => Code("component-discovery-registry", problem);

            public static string DTOMissingAttribute = Format("dto-missing-attribute");
        }

        public static class EntityDefinitionServiceCode
        {
            private static string Format(string problem) => Code("entity-definition-service", problem);

            public static string MandatorySchemaElementsMissing = Format("mandatory-schema-elements-missing");
        }

        public static class ItemDefinitionServiceCode
        {
            private static string Format(string problem) => Code("item-definition-service", problem);

            public static string ItemCategoryConfigMissing = Format("item-category-config-missing");
            public static string ItemCategoryConfigConflict = Format("item-category-config-conflict");
            public static string InvalidRequiredMaterialsID = Format("invalid-required-materials-id");
            public static string InvalidRequiredMaterialsQuantity = Format("invalid-required-materials-quantity");
            public static string InvalidRequiredMaterialsDuplicated = Format("invalid-required-materials-duplicated");
            public static string InvalidRequiredMaterialsSelfCrafted = Format("invalid-required-materials-self-crafted");
            public static string InvalidTradingConfig = Format("invalid-trading-config");
            public static string InvalidCooldown = Format("invalid-cooldown");
            public static string InvalidEnergyConsume = Format("invalid-energy-consume");
            public static string InvalidMeleeConfig = Format("invalid-melee-config");
            public static string InvalidRangedConfig = Format("invalid-ranged-config");
        }

        public static class DefinitionComponentFactoryCode
        {
            private static string Format(string problem) => Code("definition-component-factory", problem);

            public static string ComponentDTOMappingFailed = Format("component-dto-mapping-failed");
            public static string InvalidAI = Format("invalid-ai");
            public static string InvalidPlant = Format("invalid-plant");
            public static string InvalidProjectile = Format("invalid-projectile");
            public static string InvalidStorage = Format("invalid-storage");
        }

        // Entity Service
        public static class InventoryServiceCode
        {
            private static string Format(string problem) => Code("inventory-service", problem);

            public static string DropSourceInventoryMissing = Format("drop-source-inventory-missing");
            public static string RemoveTargetInventoryMissing = Format("remove-target-inventory-missing");
            public static string DropItemNotFound = Format("drop-item-not-found");
            public static string DropItemEquipped = Format("drop-item-equipped");
        }

        // Meta Service
        public static class ItemServiceCode
        {
            private static string Format(string problem) => Code("item-service", problem);

            public static string PlaceableMissingTransform = Format("placeable-missing-transform");
            public static string RangedMissingTransform = Format("ranged-missing-transform");
            public static string MeleeMissingTransform = Format("melee-missing-transform");
            public static string CraftItemDefinitionNotFound = Format("craft-item-definition-not-found");
            public static string CraftItemNotCraftable = Format("craft-item-not-craftable");
            public static string CraftMissingTransform = Format("craft-missing-transform");
            public static string CraftMissingInventory = Format("craft-missing-inventory");
            public static string CraftNotEnoughMaterials = Format("craft-not-enough-materials");
            public static string CraftNotAtHome = Format("craft-not-at-home");
            public static string TradeItemDefinitionNotFound = Format("trade-item-definition-not-found");
            public static string TradeItemNotTradable = Format("trade-item-not-tradable");
            public static string TradeMissingEconomic = Format("trade-missing-economic");
            public static string BuyMissingTransform = Format("buy-missing-transform");
            public static string BuyNotEnoughMoney = Format("buy-not-enough-money");
            public static string BuyNotEnoughDiamond = Format("buy-not-enough-diamond");
            public static string SellMissingInventory = Format("sell-missing-inventory");
            public static string SellItemNotFound = Format("sell-item-not-found");
            public static string SellItemEquipped = Format("sell-item-equipped");
        }

        public static class StorageServiceCode
        {
            private static string Format(string problem) => Code("storage-service", problem);

            public static string NotAtHome = Format("not-at-home");
            public static string MissingComponent = Format("missing-component");
            public static string ActionInvalid = Format("action-invalid");
            public static string ItemNotFound = Format("item-not-found");
            public static string ItemEquipped = Format("item-equipped");
            public static string StorageFull = Format("storage-full");
            public static string InventoryFull = Format("inventory-full");
            public static string MaxLevelReached = Format("max-level-reached");
            public static string NotEnoughDiamond = Format("not-enough-diamond");
        }

        // World Service
        public static class EntitySpawnServiceCode
        {
            private static string Format(string problem) => Code("entity-spawn-service", problem);

            public static string SpawnEntityCreationFailed = Format("spawn-entity-creation-failed");
            public static string ActivateTransformMissing = Format("activate-transform-missing");
            public static string TransitionTransformMissing = Format("transition-transform-missing");
            public static string NoSpawnCellFound = Format("no-spawn-cell-found");
        }

        public static class InitializationServiceCode
        {
            private static string Format(string problem) => Code("initialization-service", problem);

            public static string RoomDefinitionNotFound = Format("room-definition-not-found");
            public static string TransformComponentMissing = Format("transform-component-missing");
            public static string CollisionComponentMissing = Format("collision-component-missing");
        }

        public static class DefinitionRuntimeFactoryCode
        {
            private static string Format(string problem) => Code("definition-runtime-factory", problem);

            public static string AIDefinitionNotFound = Format("ai-definition-not-found");
            public static string AppearanceDefinitionNotFound = Format("appearance-definition-not-found");
            public static string CollisionDefinitionNotFound = Format("collision-definition-not-found");
            public static string CharacteristicDefinitionNotFound = Format("characteristic-definition-not-found");
            public static string InventoryDefinitionNotFound = Format("inventory-definition-not-found");
            public static string LifetimeDefinitionNotFound = Format("lifetime-definition-not-found");
            public static string ProjectileDefinitionNotFound = Format("projectile-definition-not-found");
            public static string TriggeredEffectDefinitionNotFound = Format("triggered-effect-definition-not-found");
        }

        public static class SnapshotRuntimeFactoryCode
        {
            private static string Format(string problem) => Code("snapshot-runtime-factory", problem);

            public static string SnapshotTypeNotSupported = Format("snapshot-type-not-supported");
            public static string AIDefinitionNotFound = Format("ai-definition-not-found");
            public static string CollisionDefinitionNotFound = Format("collision-definition-not-found");
            public static string CharacteristicDefinitionNotFound = Format("characteristic-definition-not-found");
            public static string InventoryDefinitionNotFound = Format("inventory-definition-not-found");
            public static string LifetimeDefinitionNotFound = Format("lifetime-definition-not-found");
            public static string ProjectileDefinitionNotFound = Format("projectile-definition-not-found");
            public static string TriggeredEffectDefinitionNotFound = Format("triggered-effect-definition-not-found");
            public static string ItemDefinitionNotFound = Format("item-definition-not-found");
        }

        public static class EntityInstanceFactoryCode
        {
            private static string Format(string problem) => Code("entity-instance-factory", problem);

            public static string InvalidItemContextType = Format("invalid-item-context-type");
            public static string InvalidPlayerContextType = Format("invalid-player-context-type");
            public static string InvalidProjectileContextType = Format("invalid-projectile-context-type");
            public static string EntityTypeNotSupported = Format("entity-type-not-supported");
            public static string EntityDefinitionNotFound = Format("entity-definition-not-found");
        }

        public static class RoomSpatialFactoryCode
        {
            private static string Format(string problem) => Code("room-spatial-factory", problem);

            public static string RehydrateDefinitionNotFound = Format("rehydrate-definition-not-found");
            public static string CreateDefinitionNotFound = Format("create-definition-not-found");
        }

        public static class PartyServiceCode
        {
            private static string Format(string problem) => Code("party-service", problem);

            public static string RunAlreadyRegistered = Format("run-already-registered");
            public static string PlayerAlreadyInRun = Format("player-already-in-run");
            public static string PlayerAlreadyRegistered = Format("player-already-registered");
            public static string SessionNotFound = Format("session-not-found");
            public static string PlayerAlreadyInParty = Format("player-already-in-party");
            public static string PlayerNotInParty = Format("player-not-in-party");
            public static string PartyNotFound = Format("party-not-found");
            public static string PartyNotPending = Format("party-not-pending");
            public static string PartyFull = Format("party-full");
            public static string NotPartyOwner = Format("not-party-owner");
            public static string LevelTooLow = Format("level-too-low");
            public static string RunDefinitionNotFound = Format("run-definition-not-found");
            public static string RunLevelNotFound = Format("run-level-not-found");
            public static string KickTargetInvalid = Format("kick-target-invalid");
            public static string TickFailed = Format("tick-failed");
        }

        public static class ResidencyServiceCode
        {
            private static string Format(string problem) => Code("residency-service", problem);

            public static string PlayerNotFoundInSystem = Format("player-not-found-in-system");
            public static string RoomSnapshotPersistenceFailed = Format("room-snapshot-persistence-failed");
            public static string RoomSpatialNotFoundInRuntime = Format("room-spatial-not-found-in-runtime");
            public static string RoomInstanceNotFoundInPersistence = Format("room-instance-not-found-in-persistence");
            public static string StateHeartbeatReport = Format("state-heartbeat-report");
        }

        public static class RoomMigrationServiceCode
        {
            private static string Format(string problem) => Code("room-migration-service", problem);

            public static string TransformMissing = Format("transform-missing");
            public static string RoomDefinitionNotFound = Format("room-definition-not-found");
            public static string PlayerSpawnRuleMissing = Format("player-spawn-rule-missing");
            public static string SpawnCellNotFound = Format("spawn-cell-not-found");
        }

        public static class WorldContextCode
        {
            private static string Format(string problem) => Code("world-context", problem);

            public static string RoomLoaded = Format("room-loaded");
            public static string UnloadTargetMissing = Format("unload-target-missing");
            public static string RoomUnloading = Format("room-unloading");
            public static string EntityRoomChanged = Format("entity-room-changed");
        }
        #endregion
    }
}