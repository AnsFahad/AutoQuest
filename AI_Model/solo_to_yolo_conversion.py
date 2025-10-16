from pysolotools.converters.solo2yolo import SOLO2YOLOConverter
from pysolotools.consumers import Solo

# This is an example script for converting a SOLO dataset to YOLO format.
# A SOLO dataset is a synthetic dataset generated with Unity Perception.

# Path to the SOLO dataset
solo_dataset_path = "/path/to/your/solo/dataset/"

# Path to the output directory for the YOLO dataset
yolo_dataset_path = "/path/to/your/yolo/dataset/"

# Initialize the SOLO object
solo = Solo(solo_dataset_path)

# Initialize the converter
converter = SOLO2YOLOConverter(solo)

# Convert the dataset
converter.convert(yolo_dataset_path)

print(f"Successfully converted SOLO dataset at {solo_dataset_path} to YOLO format at {yolo_dataset_path}")
