import time
from pyntcore import NetworkTables

# Initialize NetworkTables
NetworkTables.initialize(server='10.41.83.2')

# Get tables for robot pose and object data
robot_pose_table = NetworkTables.getTable('/AutoQuest/robotPose')
object_data_table = NetworkTables.getTable('/AutoQuest/objectData')

def main():
    """
    Main loop to read data from NetworkTables and control the robot.
    This is a simplified placeholder for a real robot control script.
    """
    print("Robot Controller started. Listening for data...")

    while True:
        try:
            # Read pose data
            x = robot_pose_table.getNumber('x', 0.0)
            y = robot_pose_table.getNumber('y', 0.0)
            theta = robot_pose_table.getNumber('theta', 0.0)

            print(f"Received Robot Pose: x={x:.2f}, y={y:.2f}, theta={theta:.2f}")

            # In a real scenario, you would use this data to drive the robot
            # using a library like WPILib or similar.

            time.sleep(1)

        except KeyboardInterrupt:
            print("\nShutting down Robot Controller.")
            break
        except Exception as e:
            print(f"An error occurred: {e}")
            time.sleep(5)

if __name__ == "__main__":
    main()
