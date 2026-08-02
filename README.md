# Unity Development Ecosystem (Starter Kit Framework)

Welcome to the **Unity Development Ecosystem**, a professional-grade, production-ready, and highly scalable starter kit for Unity. This repository is built on clean architecture, SOLID principles, and decoupled design patterns to support immediate commercial-level game production across 2D, 3D, Mobile, WebGL, Console, and VR/AR targets.

---

## Architecture Overview

This framework utilizes **Clean Architecture** boundaries, splitting core engine operations, gameplay systems, presentation visuals, and tooling compile steps into separate **Assembly Definitions (`.asmdef`)**:
1. **Core**: Independent utilities, DI/Service Locator, Event Bus, Save Providers, and Object Pooling. Zero dependencies on higher layers.
2. **Gameplay**: Character controllers, inventories, quests, dialogue systems, pathfinding, and AI states.
3. **Editor**: Inspector attributes, custom editor drawers, cheat consoles, and localization sheets editing windows. Target compile is constrained to Editor only.
4. **Tests**: Unity test-runner assemblies for Unit and PlayMode verification.

### System Flow Diagram

```mermaid
graph TD
    subgraph Core Layer [Core Assembly]
        SL[Service Locator / DI]
        EB[Event Bus]
        SP[Object Pool]
        SS[Save / Load System]
    end
    subgraph Gameplay Layer [Gameplay Assembly]
        Stats[Stat / Health System]
        Inv[Inventory & Equipment]
        Quest[Quest / Dialogue Engine]
        AI[BT & GOAP AI Engines]
        CC[2D/3D Controllers]
    end
    subgraph Presentation & UI
        UI[UI Toolkit / Canvas]
        Cam[Cinemachine / Cameras]
        Audio[Mixers / Sound Manager]
    end

    Inv --> SL
    Stats --> EB
    Quest --> EB
    CC --> SL
    UI --> Stats
    UI --> Inv
```

---

## 1. Getting Started & Setup

### Installing Unity Hub & Editor
1. Download and install [Unity Hub](https://unity.com/download).
2. Install the target Unity LTS version (Recommended: **Unity 2022.3 LTS**).
3. Ensure the following build modules are installed during editor setup:
   - Standalone Build Support (Windows/Mac/Linux)
   - WebGL Build Support
   - Android / iOS Build Support (if compiling for mobile)
   - Embedded JDK / Android SDK & NDK tools

### Clone & Local Git Setup
1. Clone this repository locally:
   ```bash
   git clone https://github.com/your-username/UnityEcosystem.git
   ```
2. Initialize **Git LFS** to properly track binary assets:
   ```bash
   git lfs install
   git lfs pull
   ```
3. Open Unity Hub, click **Add**, choose the folder `UnityEcosystem`, and select the Unity LTS Editor to open.

---

## 2. Config & Render Pipelines

### Package Installation
Upon opening, Unity will resolve packages defined in `Packages/manifest.json`. Ensure the following key packages are active:
- **Input System**: `com.unity.inputsystem`
- **Addressables**: `com.unity.addressables`
- **Cinemachine**: `com.unity.cinemachine`

### URP vs HDRP Setup
By default, this ecosystem supports **Universal Render Pipeline (URP)**.
- **URP Assets**: Located in `Assets/_Project/Settings/URP/`. The pipeline settings can be toggled in `Project Settings > Graphics`.
- **HDRP Configuration (Optional)**: If targeting high-end PC/Console, import the HDRP package via Package Manager. The pipeline wizard will guide you to update assets in the settings folder.

---

## 3. Core Systems API & Implementation

### 1. Service Locator (Dependency Injection)
To register a service:
```csharp
// Inside a MonoInstaller
protected override void InstallBindings()
{
    Bind<ISaveProvider>(new JsonSaveProvider(encrypt: true));
}
```
To inject dependencies:
```csharp
public class PlayerController : MonoBehaviour
{
    [Inject] private ISaveProvider _saveProvider;

    private void Start()
    {
        ServiceLocator.Global.Inject(this);
    }
}
```

### 2. Event Bus
To define and publish an event:
```csharp
public struct CoinCollectedEvent : IEvent
{
    public int Amount;
    public CoinCollectedEvent(int amount) => Amount = amount;
}

// Publish
EventBus.Publish(new CoinCollectedEvent(10));
```
To subscribe and unsubscribe:
```csharp
private void OnEnable() => EventBus.Subscribe<CoinCollectedEvent>(OnCoinsUpdated);
private void OnDisable() => EventBus.Unsubscribe<CoinCollectedEvent>(OnCoinsUpdated);

private void OnCoinsUpdated(CoinCollectedEvent e)
{
    Debug.Log($"Collected {e.Amount} coins!");
}
```

### 3. Save / Load System
The framework features AES-128 encrypted JSON storage:
```csharp
// Register instance with SaveManager
var saveManager = new SaveManager();
saveManager.RegisterSaveable(inventoryComponent);

// Save game
saveManager.SaveGame();
```

---

## 4. Gameplay Mechanics & AI

### Stat & Modifier System
Allows runtime flat, additive percent, or multiplicative percent modifications:
```csharp
// Create strength stat
Stat strength = new Stat(baseValue: 10f);

// Add +5 flat strength modifier from a ring
strength.AddModifier(new StatModifier(5f, StatModType.Flat, this));
Debug.Log(strength.Value); // Outputs 15
```

### Behavior Tree AI
Create sequencing or selecting node graphs programmatically:
```csharp
BTSequence patrolSequence = new BTSequence(new List<BTNode>
{
    new BTAction(CheckTargetVisible),
    new BTAction(MoveToTarget)
});
```

### Goal Oriented Action Planning (GOAP)
Calculates cheaper action plans based on current world state pre-conditions and desired goal effects:
```csharp
GOAPState start = new GOAPState();
start.Set("hasWeapon", false);

GOAPState goal = new GOAPState();
goal.Set("enemyKilled", true);

GOAPPlanner planner = new GOAPPlanner();
var plan = planner.Plan(gameObject, actions, start, goal);
```

---

## 5. Optimization & Performance Guide

1. **Object Pooling**: Maximize framerates by recycling prefabs via `ObjectPool<T>` to bypass `Instantiate` overhead.
2. **Addressables**: Load heavy texture/audio assets dynamically via `AddressableLoader.Instance.LoadAssetAsync<T>()` and release them as soon as scenes close to minimize memory overhead.
3. **WebGL Optimization**: Keep heap limits restricted to 256MB/512MB and compress builds via Brotli or Gzip. Ensure player settings use WebGL 2.0 template.
4. **Mobile Optimization**: Keep draw calls low via dynamic/static batching and enable GPU instancing on materials. Avoid frequent Garbage Collections by caching string allocations and using non-allocating physics APIs (e.g. `Physics.OverlapSphereNonAlloc`).

---

## 6. FAQ & Troubleshooting

### Q: Why do I get compilation errors related to Addressables?
Make sure the addressables package is installed. Alternatively, ensure the compiler flag `USE_ADDRESSABLES` is added to player build settings if you want to use native addressables. Without it, the framework automatically falls back to standard `Resources.LoadAsync` loading.

### Q: How do I run automated tests?
Open **Window > General > Test Runner** in the Unity Editor. Here you can run EditMode and PlayMode tests immediately.
