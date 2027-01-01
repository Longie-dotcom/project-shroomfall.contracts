using System.Collections.Generic;

namespace Contract
{
    public static class Constraint
    {
        // Moderation rules
        public const int MAX_IMAGE_BYTES = 8 * 1024 * 1024; // under Discord's 10 MB upload limit
        public const int MAX_PENDING_REPORTS_PER_REPORTER = 3; // keeps one player from flooding the moderator channel

        // Token rules
        public const int ACCESS_TOKEN_EXPIRY_MINUTES = 300;
        public const int REFRESH_TOKEN_EXPIRY_DAYS = 7;

        // Payment rules
        public const long MAX_ORDER_CODE = 9007199254740991; // highest order code payOS accepts

        // Default versioning
        public const string GLOBAL_DEFINITION_VERSION = "global_definition";

        // Design rules
        public const string DEFAULT_ENTITY_ITEM_DEFINITION_ID = "default_item";
        public const int DEFAULT_CHARACTERISTIC_LEVEL = 1;
        public const int CHUNK_SIZE = 16;
        public const int ITEM_DEGRADED_VALUE = 1;
        public const int ITEM_DEDUCTED_VALUE = 1;
        public const float CRITICAL_DAMAGE_VALUE = 1.95f; // Add 95% current damage
        public const float LOCK_ACTION_DURATION = 0.2f;
        public const float LEAP_SPEED = 14f; // tiles per second, for melee weapons with a leap distance
        public const float PLACEMENT_GRID_SIZE = 0.5f; // placed decorations snap to this, in tiles
        public const float PREFERRED_DISTANCE_MARGIN = 0.5f; // slack around an AI's preferred distance, so it doesn't jitter
        public const int DEFAULT_ECONOMY = 0;
        public const int MAX_PLAYER_NAME_LENGTH = 20;
        public const int MAX_USER_NAME_LENGTH = 50; // account name, not the character name above; also the database column size
        public const string DEFAULT_USER_NAME_PREFIX = "Shroomie-"; // new accounts get this plus 6 random digits
        public const int MAX_APPEARANCE_LAYER_ID_LENGTH = 64; // ids come from the client catalog, so only their size is checked
        public const int MAX_ACTIVE_QUESTS = 3;
        public const string DELIVERY_ROOM_DEFINITION_ID = "grocery"; // delivery quests are handed in at the Old Man's shop
        public const int MAX_TOP_PLAYERS = 10; // most entries one leaderboard query returns

        // Home storage chest: every upgrade is paid in diamonds and adds the same number of slots
        public const int STORAGE_BASE_SLOTS = 12;
        public const int STORAGE_SLOTS_PER_LEVEL = 12;
        public static readonly int[] STORAGE_UPGRADE_DIAMOND_PRICES = { 50, 100, 200, 400 }; // price of level 1, 2, ...

        public const float DROP_ITEM_OFFSET = 1.5f; // distance from the player a dropped item lands, so it isn't re-picked instantly

        // Player death rules
        public const float PLAYER_DEATH_MONEY_LOSS_RATE = 0.4f; // player loses 40% of current money on death
        public const int PLAYER_DEATH_DROP_ITEM_COUNT = 5; // random unequipped stacks dropped on death
        public const float PLAYER_RESPAWN_HEALTH_RATE = 0.6f; // health restored to 60% of max on respawn

        // Party / team room rules
        public const int PARTY_MAX_MEMBERS = 6;
        public const int PARTY_CODE_LENGTH = 6; // digits
        public const float PARTY_PENDING_OFFLINE_TIMEOUT_SECONDS = 60f; // a pending party with every member offline is deleted
        public const float PARTY_NO_LIVE_WIPE_SECONDS = 10f; // live players all offline this long = wipe
        public const float PARTY_EXIT_COUNTDOWN_SECONDS = 3f;
        public const float PARTY_REVIVE_SECONDS = 15f; // with one reviver; divided by the reviver count
        public const float PARTY_REVIVE_RANGE = 1.2f; // reviver must stand this close to the downed player
        public const float PARTY_REVIVE_HEALTH_RATE = 0.2f; // on revive, and when carried to the next level

        // Experience rules: exp to go from level L to L+1 = BASE * L^EXPONENT
        public const float EXPERIENCE_BASE = 100f;
        public const float EXPERIENCE_EXPONENT = 1.5f;

        // Ticking constraints
        public const float RESIDENCY_TICK_PER_SECOND = 1f;
        public const float RESIDENCY_REPORT_PER_SECOND = 10f;
        public const int TICK_RATE = 60;
        public const float DELTA_TIME = 1f / TICK_RATE;

        // Reconnect constraints
        public static readonly int[] RECONNECT_RETRY_SECONDS = { 0, 2, 10, 30 }; // client automatic reconnect delays, 42 s in total
        public const int CHARACTER_UNLOAD_GRACE_SECONDS = 60; // server keeps a dropped player loaded this long; must exceed the sum of RECONNECT_RETRY_SECONDS

        // Chat constraints
        public const int CHAT_HISTORY_LIMIT = 50; // oldest message is dropped past this
        public const int CHAT_MESSAGE_MAX_LENGTH = 200;
        public const float CHAT_COOLDOWN_SECONDS = 1f; // per player, against spam

        // Notification constraints
        public const int NOTIFICATION_HISTORY_LIMIT = 20; // oldest notification is dropped past this
        public const int NOTIFICATION_MESSAGE_MAX_LENGTH = 500;
        public const int NOTIFICATION_OBJECTIVE_MAX_LENGTH = 200;

        // Admin constraints
        public const string ADMIN_REALTIME_GROUP = "Admin";

        // Supported locales
        public const string DEFAULT_LOCALE = "en-US";
        public const string VIETNAMESE_LOCALE = "vi-VN";
        public static readonly IReadOnlyCollection<(string code, string name)> SUPPORTED_LOCALES = new List<(string, string)>
        {
            (DEFAULT_LOCALE, "English (United States)"),
            (VIETNAMESE_LOCALE, "Tiếng Việt (Việt Nam)"),
        };
    }
}