# CS464 – Assignment 5
## Lighting, Animation, Object Pooling and Performance Optimization

**Student Name:** Aman Fatima  
**Roll Number:** BSCS25087  
**Course:** CS464  
**Engine:** Unity 6

---

## 1. Project Overview

This project focuses on improving the visual quality, animations, and performance of a Unity game.

The implemented features include:

- Lighting setup for Main Menu and Levels 1–5.
- Door opening and closing animations.
- Door sound effects using Animation Events.
- Pickup spinning and bobbing animations.
- Object pooling for pickup objects.
- Frame performance monitoring using a Frame Stats HUD.

## 2. Lighting Setup

Lighting was configured separately for the Main Menu and Levels 1–5. Each scene uses different Sun color, intensity, ambient color, fog color, and fog density to create its own atmosphere.

### Lighting Values

| Scene | Mood | Sun Color | Intensity | Ambient Color | Fog Color | Fog Density |
|---|---|---|---:|---|---|---:|
| Main Menu | Menu | #FFFFFF | 0.64 | #4A5568 | #808080 | 0 |
| Level 1 | Morning | #FFF1D6 | 1.1 | #A6B8C8 | #DCE8EF | 0.003 |
| Level 2 | Late Afternoon | #F4A460 | 0.85 | #806B70 | #C58B75 | 0.008 |
| Level 3 | Night by Fire | #8A9BB5 | 0.45 | #303044 | #454052 | 0.015 |
| Level 4 | Ice Craven | #B8DDF5 | 0.7 | #789DB8 | #B5D8E8 | 0.02 |
| Level 5 | Storm | #C8CFDC | 0.5 | #8A96A6 | #596779 | 0.008 |

### Lighting Modes

| Scene | Light | Mode |
|---|---|---|
| Main Menu | Sun | Realtime |
| Level 1 | Point Light | Baked |
| Level 2 | Point Light | Mixed |
| Level 3 | Point Light | Realtime |
| Level 4 | Point Light | Baked |
| Level 5 | Point Light | Realtime |

The lighting system uses the `LevelLighting` script. It selects the correct lighting configuration using the active scene's build index.

Ambient lighting is configured using Flat ambient mode. Fog uses Exponential Squared mode. The Sun intensity gradually increases during the scene introduction using SmoothStep interpolation.

## 3. Door Animation

A door animation system was implemented using Unity Animator.

### Animation Settings

- Opening animation: `Door_Open`
- Closing animation: `Door_Close`
- Animation duration: 0.6 seconds
- Door swing angle: 92 degrees
- Closing delay: 1.5 seconds
- Interaction range: 3 meters
- Blend/exit time: 0.08 seconds

### Animation Curve

An easing curve with slight overshoot was used to make the door movement more natural.

- At 0.15 seconds: 68.7 degrees
- At 0.38 seconds: 96.9 degrees

### Animation Events

Animation Events trigger the door sound effects.

| Animation | Event Time | Function |
|---|---:|---|
| Door_Open | 0.02 seconds | `door-open` |
| Door_Close | 0.58 seconds | `door-shut` |

The Animator Controller handles animation states, while the script controls interaction and animation triggers.

## 4. Pickup Animation

Pickup objects use a `PickupSpin` script.

### Animation Settings

- Rotation speed: 90 degrees per second
- Bob height: 0.12 meters
- Bob speed: 1.5 bobs per second
- Different phase values are used across the pickup row.


**Project Name:** Collect, Dodge, Survive  
**Assignment:** CS464 – Assignment 04  
**Student:** Aman Fatima  
**Roll Number:** BSCS25087
=======
The phase values create variation in the bobbing movement of different pickups.

### Object Pooling

Object pooling was implemented to reduce repeated object creation and destruction.

The `PickupPool` system:

- Prewarms 12 pickup objects.
- Reuses inactive pickup objects.
- Returns collected pickups to the pool instead of destroying them.
- Instantiates additional objects only when the pool is empty.

This reduces unnecessary runtime object creation and helps control garbage collection.

## 5. Frame Performance Monitoring

A `FrameStats` HUD was implemented to monitor game performance.

The HUD displays:

- Average frame time in milliseconds.
- Worst frame time in milliseconds.
- Batches count.
- GC Allocated In Frame in bytes.

A Development Build was used for performance testing.

### Level 1 – After Optimization

| Metric | Result |
|---|---:|
| Average Frame Time | 17.89 ms |
| Worst Frame Time | 64.40 ms |
| Batches | 73 |
| GC Allocated In Frame | 144 B |

### Level 4 – After Optimization

| Metric | Result |
|---|---:|
| Average Frame Time | 22.92 ms |
| Worst Frame Time | 168.06 ms |
| Batches | 236 |
| GC Allocated In Frame | 232 B |

### Before and After Comparison

The original pre-optimization build and its performance measurements were not available for a reliable comparison. Therefore, exact baseline values have not been invented.

The values above represent the observed results from the updated Development Build.

## 6. Assignment Questions

### Q1. Which lighting modes are used for the Sun and one additional lamp, and what are their costs?

The Sun uses Realtime lighting. The additional Point Lights use different modes depending on the scene:

- Level 1: Baked
- Level 2: Mixed
- Level 3: Realtime
- Level 4: Baked
- Level 5: Realtime

Realtime lighting calculates lighting during runtime and generally has a higher runtime performance cost.

Baked lighting precomputes lighting information, reducing runtime lighting calculations, but requires storage for baked lighting data.

Mixed lighting combines baked and realtime lighting, providing a balance between the two approaches.

### Q2. What is the role of the Animator Controller parameter, and why is the door swing not implemented directly in a script?

The Animator Controller parameter controls transitions between animation states.

The door swing is handled through animation clips and the Animator Controller because this provides smoother and more controlled animation. The script handles interaction and triggers the animations.

### Q3. What was allocating memory in Update, and how was it fixed?

Repeated object creation and unnecessary runtime allocations can increase garbage collection.

Object pooling was implemented to reuse pickup objects instead of repeatedly instantiating and destroying them.

A StringBuilder was also used in the FrameStats HUD to reduce repeated string allocations while updating displayed values.

### Q4. What was the worst frame before optimization, what caused it, and what changed afterward?

The original pre-optimization measurement was not available, so an exact baseline value and cause cannot be confirmed.

The updated Development Build was tested using the FrameStats HUD.

The observed worst frame times were:

- Level 1: 64.40 ms
- Level 4: 168.06 ms

### Q5. What polish was intentionally omitted?

Additional visual effects and extra polish beyond the required assignment features were kept limited.

The focus remained on completing the required lighting, animation, object pooling, and performance-monitoring features.

## 7. Screenshots

### Level 1 Gameplay
<img width="1916" height="823" alt="image" src="https://github.com/user-attachments/assets/89b26112-72fd-4811-9352-480fc12bb000" />


### Level 4 Gameplay

<img width="1903" height="831" alt="image" src="https://github.com/user-attachments/assets/110f1327-7f07-43ea-b405-dcd16a05fef7" />


### Frame Stats HUD
<img width="1896" height="1072" alt="image" src="https://github.com/user-attachments/assets/0ce2eaf7-fd09-4286-b58a-f31bc7a7c4b0" />
<img width="1911" height="1067" alt="image" src="https://github.com/user-attachments/assets/c277abe6-f23d-4967-9248-ad6955ba81c0" />



## 8. Video Demonstration

**Video Link:** [https://drive.google.com/file/d/1RlxiipY-rsUXRXFinQtglu-kiOeDQEhp/view?usp=sharing]

The demonstration video shows the implemented lighting, door interaction, pickup animation, object pooling, and performance HUD.

## 9. Audio Credits

Sound effects and audio resources:

- Pixabay: https://pixabay.com/sound-effects/

## 10. Conclusion

The project implements lighting improvements, door animations, pickup animations, and object pooling.

A FrameStats HUD was added to monitor average frame time, worst frame time, batches, and GC allocations during gameplay.

The updated Development Build was tested in Level 1 and Level 4, and the observed performance values were recorded for the assignment.
main
