---
title: Troubleshooting
---
# Troubleshooting

This guide covers common issues you might encounter when setting up and using AutoQuest.

## Connection Issues

### Quest Not Connecting to Robot Network

**Symptoms:**
- "No connection" error in the AutoQuest app
- The robot controller is not receiving pose data

**Solutions:**
1. **Check Wi-Fi Connection**
    - Ensure the Quest is connected to the correct Wi-Fi network.
    - Verify that the robot controller is on the same network.

2. **Verify Physical Connections**
    - Ensure the Raspberry Pi is powered on and connected to the network.

3. **Check Network Configuration**
    - Confirm the robot controller's IP address is correct in the AutoQuest app.

### Intermittent Connection Drops

**Symptoms:**
- Connection status fluctuates during operation
- Pose data freezes or jumps unexpectedly

**Solutions:**
1. **Wi-Fi Signal Strength**
    - Ensure a strong Wi-Fi signal for both the Quest and the robot controller.
    - Move the Wi-Fi router closer to the devices if possible.

2. **Power Issues**
    - Check if the Raspberry Pi is receiving consistent power.

## Tracking Problems

### Pose Drift

**Symptoms:**
- Position slowly drifts over time
- Heading becomes increasingly inaccurate

**Solutions:**
1. **Environment Factors**
    - Ensure adequate lighting in the environment.
    - Add visual features if operating in sparse environments.
    - Avoid highly reflective or uniform surfaces.

2. **Update AutoQuest**
    - Check for and install the latest app version.

### Sudden Position Jumps

**Symptoms:**
- Position changes abruptly during operation

**Solutions:**
1. **Motion Constraints**
    - Implement filtering in the robot code to smooth out the pose data.

2. **Mechanical Issues**
    - Check if the headset is securely mounted to the robot.
    - Look for vibration that might affect tracking.

3. **Camera Obstructions**
    - Ensure the Quest cameras are clean and unobstructed.

## Performance Issues

### High Latency

**Symptoms:**
- Noticeable delay in pose updates

**Solutions:**
1. **Network Optimization**
    - Reduce other network traffic on the Wi-Fi network.

2. **App Settings**
    - Close any background apps on the Quest.
    - Restart the Quest headset.

### Battery Drain

**Symptoms:**
- Quest battery depletes rapidly

**Solutions:**
1. **Power Management**
    - Lower the screen brightness on the Quest.

2. **Heat Issues**
    - Ensure adequate ventilation around the Quest.

## Software Issues

### App Crashes

**Symptoms:**
- The AutoQuest application closes unexpectedly

**Solutions:**
1. **App Maintenance**
    - Reinstall the latest version of the app.
    - Reboot the Quest headset.

2. **System Updates**
    - Check for Quest system updates.
