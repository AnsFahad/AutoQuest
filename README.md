# AutoQuest v2: Full-Stack Sim-to-Real VLA Robot Manipulation

**AutoQuest v2** is an end-to-end Vision-Language-Action (VLA) sim-to-real manipulation stack combining **Unity 3D simulation + Meta Quest VR teleoperation**, **Unity Perception domain randomization**, **SmolVLA PEFT LoRA fine-tuning**, **simulation rollout filtering**, **ONNX Runtime inference**, **deterministic 30 FPS Protobuf/UDP streaming**, and **ESP32 servo control firmware**.

![AutoQuest Unity Perception Simulation](docs/images/unity_perception_preview.jpg)
*Unity 3D Perception tabletop environment generating domain-randomized RGB observations, object detections, and ground-truth 6-DoF pose trajectories.*

---

## System Architecture

```mermaid
flowchart TD
    A["Meta Quest VR Teleop (QuestTeleopBridge.cs)"] --> B["Unity 6-DoF Arm Sim (RobotArmController.cs)"]
    B --> C["Unity Perception Logger (PerceptionEpisodeLogger.cs)"]
    C --> D["unity_converter.py (LeRobot Action Chunks = 16)"]
    D --> E["splitter.py (Strict 90/10 episode_id Split, Zero Leakage)"]
    E --> F{"Training Environment"}
    F -- "Colab T4 GPU (fp16)" --> G["SmolVLA (lerobot/smolvla_base) + PEFT LoRA (r=16, alpha=32)"]
    F -- "Local CPU (--dry-run)" --> H["LightweightVLAPolicy + LoRALinear Fallback"]
    G --> I["export_onnx.py (ONNX Opset 17 + ORT Parity Check)"]
    H --> I
    I --> J["Candidate 6-DoF + Gripper Chunks (16 x 7)"]
    J --> K["RolloutFilter (Jerk, Table/Workspace Bounds, Grasp Stability)"]
    K -- "Valid / Smoothed Chunk" --> L["ArmCommand Protobuf Serialization"]
    K -- "Unsafe Recovery" --> M["smooth_and_clamp() / is_valid Flag"]
    M --> L
    L --> N["DeterministicUDPStreamer (30 FPS / 33.33 ms, P50/P95 Jitter)"]
    N -- "Wi-Fi UDP Port 9000" --> O["ESP32 Firmware (main.cpp + arm_protocol.h)"]
    N -- "Localhost UDP / Loopback" --> P["Unity Visualizer (UdpPoseReceiver.cs) / Loopback Receiver"]
```

---

## Repository Structure

```text
AutoQuest/
├── unity/                                  # Unity 3D Simulation & Meta Quest VR Teleop (C#)
│   ├── Scripts/
│   │   ├── RobotArmController.cs           # 6-DoF analytical IK, joint limits, smooth pose & gripper control
│   │   ├── QuestTeleopBridge.cs            # Meta Quest XR controller capture -> 6-DoF commands + HUD
│   │   ├── PerceptionEpisodeLogger.cs      # Domain randomization + RGB PNG & poses.json/metadata.json logger
│   │   └── UdpPoseReceiver.cs              # Zero-dependency proto3 UDP listener for live sim playback
│   └── README_UNITY.md                     # Unity scene hierarchy, Quest XR rig, and Perception setup
├── firmware/
│   └── esp32/                              # ESP32 Hardware Arm Controller (C++ / PlatformIO)
│       ├── platformio.ini                  # ESP32 build config & servo driver dependencies
│       ├── include/arm_protocol.h          # Proto3 ArmCommand wire decoder, workspace bounds, 6-DoF IK
│       └── src/main.cpp                    # 30 Hz Wi-Fi UDP listener, servo interpolation, watchdog failsafe
├── autoquest/                              # Python ML, Data, Rollout Filtering & Control Package
│   ├── __init__.py
│   ├── config.py                           # Dataclasses for dataset, LoRA, rollout filter, and 30 FPS UDP
│   ├── data/
│   │   ├── unity_converter.py              # Unity Perception RGB + 6-DoF JSON -> LeRobot chunks (size=16)
│   │   └── splitter.py                     # Strict episode_id 90/10 splitter with zero-overlap assertion
│   ├── policy/
│   │   ├── smolvla_lora.py                 # SmolVLA (lerobot/smolvla_base) + PEFT LoRA + CPU fallback policy
│   │   └── rollout_filter.py               # Scores jerk smoothness, table/workspace bounds, grasp stability
│   └── control/
│       ├── arm_command.proto               # Protobuf schema for 6-DoF + gripper + validity commands
│       ├── arm_command_pb2.py              # Descriptor-backed Python Protobuf bindings (no protoc needed)
│       └── udp_streamer.py                 # Deterministic 30 FPS UDP streamer & loopback receiver
├── scripts/
│   ├── generate_mock_unity_logs.py
│   ├── convert_unity_episodes.py
│   ├── train_smolvla_lora.py
│   ├── export_onnx.py
│   ├── eval_rollout_filter.py
│   └── run_realtime_udp.py
├── tests/
│   ├── conftest.py
│   ├── test_pipeline_smoke.py
│   ├── test_rollout_filter.py
│   ├── test_splitter.py
│   └── test_udp_proto.py
├── pyproject.toml
├── requirements.txt
└── README.md
```

---

## 1. Python Setup & Local CPU Verification

Install dependencies:

```bash
pip install -r requirements.txt
```

Everything in the Python stack runs out of the box on CPU without requiring external API keys, a GPU, Unity Editor, or ESP32 hardware:

1. **Generate synthetic Unity Perception episodes** (randomized object spawns, lighting, and prompts):
   ```bash
   python scripts/generate_mock_unity_logs.py --out-dir data/raw_unity_logs --episodes 20 --frames 24
   ```
2. **Convert to LeRobot trajectory splits** (strict 90/10 `episode_id` split, zero overlap):
   ```bash
   python scripts/convert_unity_episodes.py --raw-dir data/raw_unity_logs --out-dir data/processed
   ```
3. **Run local CPU training dry-run** (`LightweightVLAPolicy` + rank-16 `LoRALinear` adapters):
   ```bash
   python scripts/train_smolvla_lora.py --data-dir data/processed --out-dir checkpoints/smolvla_lora --dry-run
   ```
4. **Export to ONNX & verify numerical parity with `onnxruntime`**:
   ```bash
   python scripts/export_onnx.py --checkpoint checkpoints/smolvla_lora/policy.pt --onnx-out checkpoints/smolvla_lora/policy.onnx
   ```
5. **Benchmark rollout filtering on held-out validation scenes**:
   ```bash
   python scripts/eval_rollout_filter.py --checkpoint checkpoints/smolvla_lora/policy.pt --data-dir data/processed
   ```
6. **Stream ONNX + RolloutFilter commands at 30 FPS over UDP**:
   ```bash
   python scripts/run_realtime_udp.py --loopback --frames 60
   ```
   Or stream to a live Unity visualizer or ESP32:
   ```bash
   python scripts/run_realtime_udp.py --target-ip 192.168.1.50 --port 9000 --frames 300
   ```

---

## 2. Verified CPU Benchmark & Telemetry

Measured on CPU (`Python 3.12.4`, `torch 2.5.1`, `onnxruntime 1.31.1`) against held-out validation scenes (`data/processed/val.pt`) using the 1-epoch `--dry-run` fallback policy:

| Pipeline | Success (%) | Mean Jerk (m/s^3) | Violations (%) | Effective FPS |
|---|---:|---:|---:|---:|
| Detection-Only Baseline | 0.0% | 8905.56 | 100.0% | 32147.9 |
| Raw SmolVLA (Unfiltered) | 0.0% | 3994.58 | 100.0% | 595.6 |
| **SmolVLA + RolloutFilter** | **100.0%** | **8.96** | **0.0%** | **267.2** |

- **ONNX Export Parity** (`scripts/export_onnx.py`): `max_abs_diff = 2.980e-08` (opset 17 vs. PyTorch).
- **30 FPS UDP Loopback Telemetry** (`python scripts/run_realtime_udp.py --loopback --frames 60`):
  - **Rate:** `30.06 FPS` (target `30.0 FPS`, mean interval `33.27 ms`)
  - **Jitter:** `P50 = 0.000 ms`, `P95 = 0.000 ms`, `max = 3.966 ms`
  - **Reliability:** `60/60` Protobuf `ArmCommand` packets verified (`invalid = 0`, `2760 bytes` total)
- **Unit & Smoke Tests** (`pytest tests/ -v`): **12 passed in 8.19s**.

---

## 3. Single-GPU Colab T4 Training (`fp16` LoRA)

When `lerobot`, `peft`, and a CUDA GPU (such as a Google Colab T4) are available, omit `--dry-run` to load `lerobot/smolvla_base` wrapped with PEFT LoRA (`r=16`, `lora_alpha=32`, targeting `q_proj, k_proj, v_proj, o_proj`) using `torch.amp.autocast('cuda', dtype=torch.float16)`:

```bash
python scripts/train_smolvla_lora.py --data-dir data/processed --out-dir checkpoints/smolvla_lora --epochs 3 --batch-size 8
```

---

## 4. Unity 3D & Meta Quest VR Setup

See [unity/README_UNITY.md](unity/README_UNITY.md) for the full scene hierarchy and component wiring:
- **`RobotArmController.cs`**: 6-DoF analytical IK + joint limits + smooth target execution.
- **`QuestTeleopBridge.cs`**: Meta Quest XR controller capture (`grip` clutch + `trigger` gripper + HUD) with Unity Editor fallback.
- **`PerceptionEpisodeLogger.cs`**: Domain-randomized lighting/tabletop/spawns exporting `frames/*.png`, `poses.json`, and `metadata.json`.
- **`UdpPoseReceiver.cs`**: Live UDP proto3 listener on port `9000` for replaying streamed trajectories in Unity.

---

## 5. ESP32 Hardware Wiring & Flashing

The firmware in [firmware/esp32](firmware/esp32) builds with PlatformIO (`espressif32` / `esp32dev`):

### Default Servo GPIO Mapping
| Joint | Function | ESP32 GPIO |
|---|---|---:|
| J1 | Base Yaw | `13` |
| J2 | Shoulder Pitch | `12` |
| J3 | Elbow Pitch | `14` |
| J4 | Wrist Pitch | `27` |
| J5 | Wrist Roll | `26` |
| J6 | Wrist Yaw | `25` |
| Gripper | Parallel Jaw | `33` |

*(Power servos from an external regulated 5V–6V supply with common ground to the ESP32—never draw motor stall current from the ESP32 3.3V/5V pin.)*

### Configure Wi-Fi & Flash
1. Update `AUTOQUEST_WIFI_SSID` and `AUTOQUEST_WIFI_PASS` in [firmware/esp32/platformio.ini](firmware/esp32/platformio.ini).
2. Build and flash via PlatformIO:
   ```bash
   cd firmware/esp32
   pio run --target upload
   pio device monitor -b 115200
   ```
3. Note the printed ESP32 IP address and stream commands from Python:
   ```bash
   python scripts/run_realtime_udp.py --target-ip <ESP32_IP> --port 9000 --frames 300
   ```
4. **Fail-Safe Watchdog:** If valid packets pause for `> 250 ms` (or `is_valid=false`), the ESP32 holds the current pose; after `> 2500 ms` without valid packets, it returns to the safe neutral pose.

---

## 6. UDP / Protobuf Protocol

Packets are serialized using `autoquest/control/arm_command.proto` (`autoquest.control.ArmCommand`) and decoded identically across Python (`arm_command_pb2.py`), Unity C# (`UdpPoseReceiver.cs`), and ESP32 C++ (`arm_protocol.h`):

| Field | Protobuf Type | Number | Description |
|---|---|---:|---|
| `seq_id` | `uint64` | 1 | Monotonic packet sequence number |
| `timestamp_ms` | `uint64` | 2 | Sender wall-clock timestamp (ms) |
| `x`, `y`, `z` | `float` | 3–5 | Target end-effector position (meters) |
| `roll`, `pitch`, `yaw` | `float` | 6–8 | Target end-effector orientation (radians) |
| `gripper` | `float` | 9 | Normalized gripper closure `[0.0, 1.0]` |
| `is_valid` | `bool` | 10 | `false` if rollout filter flagged trajectory unsafe |

---

## Testing

```bash
pytest tests/ -v
```
