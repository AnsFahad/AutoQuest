---
title: About AutoQuest
---

# About AutoQuest

AutoQuest is a robotics perception system that uses the Meta Quest 3S headset to provide real-time localization and object detection capabilities to a robot.

## Key Benefits

- High-performance, on-device V-SLAM and AI inference
- Low-latency communication with a robot controller
- Cost-effective solution for advanced robotics applications

## How It Works

AutoQuest uses the Quest headset's Visual-Inertial Odometry (VIO) system to track its position in 3D space. A custom-trained YOLOv10 model runs on the headset to detect objects in the environment. The pose of the headset and the detected objects is then transmitted to a robot controller via a Wi-Fi connection.

## Software Architecture

AutoQuest implements a unidirectional communication structure from the VR headset to the robot, enabling real-time pose data streaming.
