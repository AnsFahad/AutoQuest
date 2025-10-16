using AutoQuest.Core;
using AutoQuest.Network;
using UnityEngine;

namespace AutoQuest.Core
{
    /// <summary>
    /// Main controller class for the AutoQuest system.
    /// Manages streaming of headset motion data and AI-detected object data 
    /// to a robot controller via NetworkTables.
    /// </summary>
    public class AutoQuestManager : MonoBehaviour
    {
        [Header("Core Components")]
        [SerializeField] private OVRCameraRig cameraRig;
        [SerializeField] private Transform resetTransform;

        [Header("AI Components")]
        [SerializeField] private YoloProcessor yoloProcessor;
        [SerializeField] private PoseCalculator poseCalculator;

        private NetworkConnection networkConnection;
        private int frameCount;
        private double timeStamp;

        private void Awake()
        {
            networkConnection = new NetworkConnection();
            // In a real scenario, you would handle team number/IP configuration here
            networkConnection.SetTeamNumber(4153); // Example team number

            // Set a high update frequency for the main loop
            InvokeRepeating(nameof(MainUpdate), 0, 1f / 45f); // Target 45 FPS
        }

        /// <summary>
        /// Main update loop running at high frequency for real-time data streaming.
        /// </summary>
        private void MainUpdate()
        {
            // 1. Get the headset's current pose from the V-SLAM system
            timeStamp = Time.time;
            frameCount = Time.frameCount;
            Vector3 robotPosition = cameraRig.centerEyeAnchor.position;
            Quaternion robotRotation = cameraRig.centerEyeAnchor.rotation;

            // 2. Publish the robot's pose
            networkConnection.PublishFrameData(frameCount, timeStamp, robotPosition, robotRotation);

            // 3. Run AI Inference to get 2D detections
            // (Assuming InferenceManager triggers this elsewhere)
            var detections = yoloProcessor.Detections;

            // 4. Calculate 3D poses and prepare object data message
            var objectData = new Protos.Generated.ProtobufOracleObjectData();
            objectData.Timestamp = timeStamp;

            foreach (var detection in detections)
            {
                // Filter for valid objects based on your logic
                if (IsCharacterValid(detection.ClassId))
                {
                    // Calculate the 3D pose for the valid object
                    if (poseCalculator.TryCalculatePose(detection, out var objectPose))
                    {
                        // Add to the protobuf message
                        objectData.Objects.Add(new Protos.Generated.OracleObject
                        {
                            ClassId = detection.ClassId,
                            Pose = poseCalculator.ConvertToProtoPose(objectPose)
                        });
                    }
                }
            }

            // 5. Publish the detected object data if any objects were found
            if (objectData.Objects.Count > 0)
            {
                networkConnection.PublishObjectData(objectData);
            }
        }

        private bool IsCharacterValid(int classId)
        {
            // Example logic: class IDs 0-14 are valid
            return classId >= 0 && classId < 15;
        }
    }
}
