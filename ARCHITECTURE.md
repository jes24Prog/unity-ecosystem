# Architecture Documentation

This document explains the software architecture, design principles, and system interactions within the Unity Development Ecosystem.

## Core Architectural Style: Clean Architecture & SOLID

This framework adheres to Clean Architecture by separating the project into distinct layers of concern. The decoupling ensures that gameplay logic is separate from visual presentations, data saving mechanisms, and network libraries.

```
+-------------------------------------------------------------+
|                        Presentation                         |
|               (UI Toolkit, Canvas, Particle Effects)         |
+-------------------------------------------------------------+
                              |
                              v
+-------------------------------------------------------------+
|                          Gameplay                           |
|        (Character Movement, Combat, Dialogue, Quests)       |
+-------------------------------------------------------------+
                              |
                              v
+-------------------------------------------------------------+
|                      Core Framework                         |
|     (Service Locator, Event Bus, Save System, Object Pool)  |
+-------------------------------------------------------------+
```

### Dependency Flow
Dependencies flow inward. Higher-level modules (e.g., UI, Game Templates) depend on abstraction interfaces defined in the Core and Gameplay layers. Lower-level systems never depend on specific game templates.

---

## Key Core Design Patterns

### 1. Service Locator & Dependency Injection (DI)
Rather than using static singletons (`Instance = this`), which create tight coupling and make unit testing difficult, this ecosystem uses a lightweight `ServiceLocator` pattern.
- Services are registered dynamically during initialization.
- Components inject dependencies using field attributes (`[Inject]`) or constructor injection.

```mermaid
sequenceDiagram
    participant Main as Bootstrapper
    participant SL as ServiceLocator
    participant SV as SaveManager
    participant Player as PlayerController

    Main->>SL: Register<ISaveService>(SaveManager)
    Player->>SL: Resolve<ISaveService>()
    SL-->>Player: Return SaveManager instance
```

### 2. Decoupled Communication: The Event Bus
To avoid tight references between unrelated components (e.g., Player Health and UI Healthbar), systems publish and subscribe to strongly-typed events via the central `EventBus`.

```mermaid
sequenceDiagram
    participant Player as Health System
    participant Bus as EventBus
    participant UI as HUD Controller

    UI->>Bus: Subscribe<PlayerHealthChangedEvent>()
    Player->>Bus: Publish(new PlayerHealthChangedEvent(health))
    Bus->>UI: Trigger Event Handler
```

### 3. Hierarchical Finite State Machine (HFSM)
Used for managing complex states such as characters, game loops, or AI behaviors. Allows states to contain nested sub-states, keeping transition logic clean.

---

## Assembly Definition Structure (.asmdef)
The project is split into separate compiles via Assembly Definitions to minimize compile times and enforce architectural boundaries:

1. **`Core.asmdef`**: Contains the basic building blocks (Service Locator, Event Bus, Pooling, Saving/Loading interfaces). Has zero dependencies.
2. **`Gameplay.asmdef`**: Contains gameplay mechanics (Stats, Inventory, Quests, Combat). References `Core.asmdef`.
3. **`Editor.asmdef`**: Editor drawers and custom windows. References `Core.asmdef` and `Gameplay.asmdef`.
4. **`Tests.asmdef`**: Unit and PlayMode tests.
