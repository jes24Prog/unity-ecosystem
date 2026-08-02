# Technical Design Document (TDD) Template

## 1. Technical Overview
* **Target Platforms**: [PC, Console, Mobile, WebGL]
* **Unity Version**: [e.g., Unity 2022.3 LTS or 2023.x]
* **Render Pipeline**: [URP / HDRP]

## 2. Architecture & Scene Structure
* **Global Systems**: [List of services (e.g., SaveSystem, AudioManager)]
* **Scene Hierarchy**: [Describe how scenes are structured and loaded]
* **Dependency Flow**: [How systems refer to each other (e.g., DI vs Event Bus)]

## 3. Data Systems
* **Save/Load Format**: [JSON Encrypted, Binary]
* **Configuration Data**: [ScriptableObjects, Addressables]
* **Localizations**: [Supported languages and pipeline]

## 4. Key Systems Technical Breakdown
* **Player Controller**: [Input, Physics, Animations]
* **AI & Pathfinding**: [NavMesh, Behavior Trees, GOAP]
* **Multiplayer**: [Netcode for GameObjects, Host/Client setup, prediction]

## 5. Performance Targets & Optimization
* **Frame Rate Target**: [60fps / 120fps]
* **Memory Limits**: [e.g., Max 2GB heap]
* **Draw Calls & Batches**: [Target limits]
