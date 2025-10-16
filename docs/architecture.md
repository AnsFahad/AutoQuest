# Architecture

This document outlines the high-level architecture of the AutoQuest system.

## System Diagram

```mermaid
graph TD
    A[Quest 3 w/ AutoQuest App] -->|Pose & Object Data| B(Raspberry Pi)
    B -->|Motor Commands| C(Robot Hardware)
```

## Components

- **Quest 3 w/ AutoQuest App**: The main application running on the Quest 3 headset. It handles:
    - V-SLAM for headset tracking
    - YOLOv10 for object detection
    - Data serialization with Protobuf
    - Data transmission with NetworkTables

- **Raspberry Pi**: The robot controller. It handles:
    - Receiving data from the Quest 3
    - Robot logic and control
    - Interfacing with motor controllers

- **Robot Hardware**: The physical robot, including motors, sensors, and other hardware.
