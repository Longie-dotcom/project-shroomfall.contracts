namespace ResponseCode
{
    public class DomainCode
    {
        private static string Code(string className, string problem) => CodeFormatter.Create("domain", className, problem);

        #region Definitions
        public static class UserCode
        {
            private static string Format(string problem) => Code("user", problem);

            public static string InvalidId = Format("invalid-id");
            public static string InvalidName = Format("invalid-name");
            public static string MissingAuth = Format("missing-auth");
            public static string PasswordNotSet = Format("password-not-set");
            public static string WrongCurrentPassword = Format("wrong-current-password");
            public static string SamePassword = Format("same-password");
            public static string RoleInvalid = Format("role-invalid");
            public static string InvalidCredentials = Format("invalid-credentials");
            public static string InvalidRefreshToken = Format("invalid-refresh-token");
            public static string ExpiredRefreshToken = Format("expired-refresh-token");
            public static string InvalidDob = Format("invalid-dob");
            public static string InvalidGender = Format("invalid-gender");
            public static string InvalidDeactivationReason = Format("invalid-deactivation-reason");
            public static string AccountDeactivated = Format("account-deactivated");
        }

        public static class PasswordCode
        {
            private static string Format(string problem) => Code("password", problem);

            public static string PasswordRequired = Format("password-required");
        }

        public static class CollisionDefinitionCode
        {
            private static string Format(string problem) => Code("collision-definition", problem);

            public static string WidthNegative = Format("width-negative");
            public static string HeightNegative = Format("height-negative");
            public static string RadiusNegative = Format("radius-negative");
            public static string BoxWidthMissing = Format("box-width-missing");
            public static string BoxHeightMissing = Format("box-height-missing");
            public static string CircleRadiusMissing = Format("circle-radius-missing");
            public static string UnsupportedShapeType = Format("unsupported-shape-type");
        }

        public static class LocaleCode
        {
            private static string Format(string problem) => Code("locale", problem);

            public static string CanNotDisableDefault = Format("can-not-disable-default");
        }

        public static class EffectDefinitionCode
        {
            private static string Format(string problem) => Code("effect-definition", problem);

            public static string DirectTargetingForbidden = Format("direct-targeting-forbidden");
            public static string DurationNegative = Format("duration-negative");
            public static string IntervalInvalid = Format("interval-invalid");
            public static string CoreDomainIntervalNotSupported = Format("core-domain-interval-not-supported");
            public static string InstantEffectIntervalNotSupported = Format("instant-effect-interval-not-supported");
        }

        public static class CurrencyBundleDefinitionCode
        {
            private static string Format(string problem) => Code("currency-bundle-definition", problem);

            public static string AmountInvalid = Format("amount-invalid");
            public static string PriceNegative = Format("price-negative");
            public static string ExpiryInvalid = Format("expiry-invalid");
        }

        public static class DailyRewardDefinitionCode
        {
            private static string Format(string problem) => Code("daily-reward-definition", problem);

            public static string DayInvalid = Format("day-invalid");
            public static string AmountInvalid = Format("amount-invalid");
            public static string RewardEmpty = Format("reward-empty");
        }

        public static class UserTransactionCode
        {
            private static string Format(string problem) => Code("user-transaction", problem);

            public static string InvalidUserId = Format("invalid-user-id");
            public static string InvalidBundleId = Format("invalid-bundle-id");
            public static string InvalidStatusTransition = Format("invalid-status-transition");
            public static string PaidAmountMismatch = Format("paid-amount-mismatch");
        }

        public static class PlayerReportCode
        {
            private static string Format(string problem) => Code("player-report", problem);

            public static string InvalidUserId = Format("invalid-user-id");
            public static string InvalidDescription = Format("invalid-description");
            public static string InvalidNote = Format("invalid-note");
            public static string AlreadyResolved = Format("already-resolved");
        }
        #endregion

        #region Runtime
        public static class CharacteristicInstanceCode
        {
            private static string Format(string problem) => Code("characteristic-instance", problem);

            public static string NotAVitalAttribute = Format("not-a-vital-attribute");
            public static string NotACoreAttribute = Format("not-a-core-attribute");
        }

        public static class OwnershipInstanceCode
        {
            private static string Format(string problem) => Code("ownership-instance", problem);

            public static string NameInvalid = Format("name-invalid");
            public static string BirthDateInvalid = Format("birth-date-invalid");
            public static string GenderInvalid = Format("gender-invalid");
        }

        public static class WorldCode
        {
            private static string Format(string problem) => Code("world", problem);

            public static string RoomSpatialNotFoundOnEntityAdded = Format("room-spatial-not-found-on-entity-added");
            public static string RoomSpatialNotFoundOnEntityMoved = Format("room-spatial-not-found-on-entity-moved");
            public static string EntityInstanceNotFoundOnMoved = Format("entity-instance-not-found-on-moved");
            public static string EntityInstanceNotFoundOnRoomChanged = Format("entity-instance-not-found-on-room-changed");
        }
        #endregion

        #region Shared
        public static class CollisionShapeMapperCode
        {
            private static string Format(string problem) => Code("collision-shape-mapper", problem);

            public static string InvalidShapeType = Format("invalid-shape-type");
        }
        #endregion
    }
}