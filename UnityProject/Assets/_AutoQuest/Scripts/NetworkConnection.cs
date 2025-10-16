using AutoQuest.Protos.Generated;
using UnityEngine;

namespace AutoQuest.Network
{
    /// <summary>
    /// Manages NetworkTables connections for communication with the robot controller.
    /// This class is a simplified and adapted version of the original QuestNav networking layer.
    /// </summary>
    public class NetworkConnection
    {
        private readonly NtCore.NtInstance ntInstance;
        private readonly NtCore.ProtobufPublisher<ProtobufQuestNavFrameData> frameDataPublisher;
        private readonly NtCore.ProtobufPublisher<ProtobufOracleObjectData> objectDataPublisher;

        public NetworkConnection()
        {
            ntInstance = new NtCore.NtInstance("/AutoQuest");

            var pubSettings = new NtCore.PubSubOptions
            {
                sendAll = true,
                keepDuplicates = true
            };

            frameDataPublisher = ntInstance.GetProtobufPublisher<ProtobufQuestNavFrameData>(
                "/AutoQuest/robotPose",
                ProtobufQuestNavFrameData.Parser.Descriptor.FullName,
                pubSettings
            );

            objectDataPublisher = ntInstance.GetProtobufPublisher<ProtobufOracleObjectData>(
                "/AutoQuest/objectData",
                ProtobufOracleObjectData.Parser.Descriptor.FullName,
                pubSettings
            );
        }

        public bool IsConnected => ntInstance.IsConnected();

        public void SetTeamNumber(int teamNumber)
        {
            ntInstance.SetServerTeam(teamNumber, 0);
            ntInstance.StartClient();
        }

        public void PublishFrameData(int frameCount, double timeStamp, Vector3 position, Quaternion rotation)
        {
            var frameData = new ProtobufQuestNavFrameData
            {
                FrameCount = frameCount,
                Timestamp = timeStamp,
                // Pose conversion logic would be needed here
                // For simplicity, we are not including the FRC coordinate conversion
            };
            frameDataPublisher.Set(frameData);
        }

        public void PublishObjectData(ProtobufOracleObjectData data)
        {
            objectDataPublisher.Set(data);
        }
    }
}
