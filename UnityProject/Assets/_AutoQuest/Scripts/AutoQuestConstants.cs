namespace AutoQuest.Core
{
    /// <summary>
    /// Contains all constants used by the AutoQuest application.
    /// </summary>
    public static class AutoQuestConstants
    {
        /// <summary>
        /// Constants related to network configuration and communication.
        /// </summary>
        public static class Network
        {
            /// <summary>
            /// Default team number when none is provided
            /// </summary>
            public const int DEFAULT_TEAM_NUMBER = 9999;
        }

        /// <summary>
        /// Constants related to NetworkTables topics and paths.
        /// </summary>
        public static class Topics
        {
            /// <summary>
            /// Base path for all AutoQuest topics
            /// </summary>
            public const string NT_BASE_PATH = "/AutoQuest";

            /// <summary>
            /// Robot pose topic
            /// </summary>
            public const string ROBOT_POSE = NT_BASE_PATH + "/robotPose";

            /// <summary>
            /// Object data topic
            /// </summary>
            public const string OBJECT_DATA = NT_BASE_PATH + "/objectData";
        }

        /// <summary>
        /// Constants related to the display and update frequency.
        /// </summary>
        public static class Display
        {
            /// <summary>
            /// Quest display frequency (in Hz)
            /// </summary>
            public const float DISPLAY_FREQUENCY = 90.0f;
        }

        /// <summary>
        /// Constants related to non-main loop timing
        /// </summary>
        public static class Timing
        {
            /// <summary>
            /// The rate to run the "SlowUpdate" loop at
            /// </summary>
            public const int SLOW_UPDATE_HZ = 2;

            /// <summary>
            /// The rate to run the "MainUpdate" loop at
            /// </summary>
            public const int MAIN_UPDATE_HZ = 90;
        }
    }
}
