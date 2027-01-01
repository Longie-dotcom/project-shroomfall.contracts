namespace ResponseCode
{
    public class InfrastructureCode
    {
        private static string Code(string className, string problem) => CodeFormatter.Create("infrastructure", className, problem);

        #region Configuration
        public static class PersistenceConfigurationCode
        {
            private static string Format(string problem) => Code("persistence-configuration", problem);

            public static string SqlConnectionStringMissing = Format("sql-connection-string-missing");
            public static string MongoConnectionStringMissing = Format("mongo-connection-string-missing");
            public static string MongoDatabaseNameMissing = Format("mongo-database-name-missing");
        }

        public static class UtilityConfigurationCode
        {
            private static string Format(string problem) => Code("utility-configuration", problem);

            public static string JwtKeyMissing = Format("jwt-key-missing");
            public static string JwtIssuerMissing = Format("jwt-issuer-missing");
            public static string JwtAudienceMissing = Format("jwt-audience-missing");
            public static string GoogleClientIdMissing = Format("google-client-id-missing");
            public static string PayOSClientIdMissing = Format("payos-client-id-missing");
            public static string PayOSApiKeyMissing = Format("payos-api-key-missing");
            public static string PayOSChecksumKeyMissing = Format("payos-checksum-key-missing");
            public static string PayOSReturnUrlMissing = Format("payos-return-url-missing");
            public static string PayOSCancelUrlMissing = Format("payos-cancel-url-missing");
            public static string GmailClientIdMissing = Format("gmail-client-id-missing");
            public static string GmailClientSecretMissing = Format("gmail-client-secret-missing");
            public static string GmailRefreshTokenMissing = Format("gmail-refresh-token-missing");
            public static string GmailSenderMissing = Format("gmail-sender-missing");
            public static string DiscordBotTokenMissing = Format("discord-bot-token-missing");
            public static string DiscordGuildIdMissing = Format("discord-guild-id-missing");
            public static string DiscordReportChannelIdMissing = Format("discord-report-channel-id-missing");
        }

        public static class MessagingConfigurationCode
        {
            private static string Format(string problem) => Code("messaging-configuration", problem);

            public static string RabbitMqHostMissing = Format("rabbitmq-host-missing");
            public static string RabbitMqUsernameMissing = Format("rabbitmq-username-missing");
            public static string RabbitMqPasswordMissing = Format("rabbitmq-password-missing");
        }

        public static class GrpcConfigurationCode
        {
            private static string Format(string problem) => Code("grpc-configuration", problem);

            public static string ManagementGrpcUrlMissing = Format("management-grpc-url-missing");
            public static string GameGrpcUrlMissing = Format("game-grpc-url-missing");
        }
        #endregion

        #region Background
        public static class WorldLoopServiceCode
        {
            private static string Format(string problem) => Code("world-loop-service", problem);

            public static string UnhandleException = Format("unhandle-exception");
        }
        #endregion

        #region Cache
        public static class AICacheCode
        {
            private static string Format(string problem) => Code("ai-cache", problem);

            public static string DuplicateAIComponent = Format("duplicate-ai-component");
        }

        public static class AppearanceCacheCode
        {
            private static string Format(string problem) => Code("appearance-cache", problem);

            public static string DuplicateAppearanceComponent = Format("duplicate-appearance-component");
        }

        public static class CollisionCacheCode
        {
            private static string Format(string problem) => Code("collision-cache", problem);

            public static string DuplicateCollisionComponent = Format("duplicate-collision-component");
        }

        public static class CharacteristicCacheCode
        {
            private static string Format(string problem) => Code("characteristic-cache", problem);

            public static string DuplicateCharacteristicComponent = Format("duplicate-characteristic-component");
        }

        public static class InventoryCacheCode
        {
            private static string Format(string problem) => Code("inventory-cache", problem);

            public static string DuplicateInventoryComponent = Format("duplicate-inventory-component");
        }

        public static class LifetimeCacheCode
        {
            private static string Format(string problem) => Code("lifetime-cache", problem);

            public static string DuplicateLifetimeComponent = Format("duplicate-lifetime-component");
        }

        public static class PlantCacheCode
        {
            private static string Format(string problem) => Code("plant-cache", problem);

            public static string DuplicatePlantComponent = Format("duplicate-plant-component");
        }

        public static class ProjectileCacheCode
        {
            private static string Format(string problem) => Code("projectile-cache", problem);

            public static string DuplicateProjectileComponent = Format("duplicate-projectile-component");
        }

        public static class StorageCacheCode
        {
            private static string Format(string problem) => Code("storage-cache", problem);

            public static string DuplicateStorageComponent = Format("duplicate-storage-component");
        }

        public static class TriggeredEffectCacheCode
        {
            private static string Format(string problem) => Code("triggered-effect-cache", problem);

            public static string DuplicateTriggeredEffectComponent = Format("duplicate-triggered-effect-component");
        }

        public static class LocaleCacheCode
        {
            private static string Format(string problem) => Code("locale-cache", problem);

            public static string NoDefaultLocale = Format("no-default-locale");
        }

        public static class CacheProviderCode
        {
            private static string Format(string problem) => Code("cache-provider", problem);

            public static string LoadFailed = Format("load-all-failed");
            public static string LoadSuccess = Format("load-all-success");
        }
        #endregion

        #region Persistence
        #endregion

        #region Realtime
        public static class ConnectionManagerCode
        {
            private static string Format(string problem) => Code("connection-manager", problem);

            public static string ConnectionReplaced = Format("connection-replaced");
            public static string ConnectionNotFound = Format("connection-not-found");
            public static string ConnectionMismatch = Format("connection-mismatch");
            public static string ConnectionAdded = Format("connection-added");
            public static string ConnectionRemoved = Format("connection-removed");
        }

        public static class SessionManagerCode
        {
            private static string Format(string problem) => Code("session-manager", problem);

            public static string SessionCreated = Format("session-created");
            public static string SessionOverwritten = Format("session-overwritten");
            public static string SessionRemoved = Format("session-removed");
        }

        public static class HubContextValidatorCode
        {
            private static string Format(string problem) => Code("hub-context-validator", problem);

            public static string UserIdNotFound = Format("user-id-not-found");
            public static string ConnectionIdNotFound = Format("connection-id-not-found");
        }
        #endregion

        #region Repository
        public static class RelationalUoWCode
        {
            private static string Format(string problem) => Code("relational-uow", problem);

            public static string NoTransaction = Format("no-transaction-created");
            public static string CommitFailed = Format("commit-failed");
            public static string SaveChangesFailed = Format("save-changes-failed");
        }
        #endregion

        #region Utility
        public static class PlayerGrpcClientCode
        {
            private static string Format(string problem) => Code("player-grpc-client", problem);

            public static string LookupFailed = Format("lookup-failed");
            public static string KickFailed = Format("kick-failed");
        }

        public static class DiscordReportBotCode
        {
            private static string Format(string problem) => Code("discord-report-bot", problem);

            public static string NotReady = Format("not-ready");
            public static string ChannelNotFound = Format("channel-not-found");
            public static string PostFailed = Format("post-failed");
        }

        public static class CurrencyGrpcClientCode
        {
            private static string Format(string problem) => Code("currency-grpc-client", problem);

            public static string CreditFailed = Format("credit-failed");
        }

        public static class GoogleTokenValidatorCode
        {
            private static string Format(string problem) => Code("google-token-validator", problem);

            public static string GoogleValidatationFailed = Format("google-validation-failed");
        }

        public static class EmailServiceCode
        {
            private static string Format(string problem) => Code("email-service", problem);

            public static string InvalidRecipient = Format("invalid-recipient");
            public static string SendFailed = Format("send-failed");
        }

        public static class PaymentServiceCode
        {
            private static string Format(string problem) => Code("payment-service", problem);

            public static string AmountNotWholeNumber = Format("amount-not-whole-number");
            public static string CreatePaymentLinkFailed = Format("create-payment-link-failed");
            public static string WebhookVerificationFailed = Format("webhook-verification-failed");
        }
        #endregion
    }
}