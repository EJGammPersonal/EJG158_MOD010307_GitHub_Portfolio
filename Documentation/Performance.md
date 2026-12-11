# Performance Investigation and Optimisation

## Target
**Microgame or framework component investigated: All Microgames**  
**Target platform / emulator / device: PC & Mobile**  
**Engine profiling or measurement tool used: Unity Analysis**  

## Initial Observation
Initially the Scripts used Update over FixedUpdate, Which caused a lot of unnecessary CPU usage, as it would call the 

## Baseline Measurement:

- Analysis of RC Plane Game before and after FixedUpdate changes 

| Measure | Before |
|---|---:|
| Frame time | 8.3ms|
| CPU | 4.3ms |
| GPU | 3.6
| Memory | 5.45GB |

- Analysis of Slot Machine Game
  
| Measure | Before |
|---|---:|
| Frame time | 8.3ms|
| CPU | 3.8ms |
| GPU | 3.3ms |
| Memory | 5.41GB |

- Analysis of Claw Machine Game
  
| Measure | Before |
|---|---:|
| Frame time | 8.3ms|
| CPU | 6.21ms |
| GPU | 3.9ms |
| Memory | 5.23GB |


Supporting evidence: Evidence/Media/PerformanceScreenshots

## Analysis
Explain what the profiler or measurement suggested.
The Profiler Suggested using FixedUpdate over Update to try to minimise calling the same things repeatedly and use up power

## Change Implemented
Changed to Fixed Update




## Results
- Analysis of RC Plane Game
  
| Measure | After |
|---|---:|
| Frame time | 8.3ms|
| CPU | 2.1ms |
| GPU | 1.5
| Memory | 3.46GB |

- Analysis of Slot Machine Game
  
| Measure | After |
|---|---:|
| Frame time | 8.3ms|
| CPU | 3.0ms |
| GPU | 2.5ms |
| Memory | 3.03GB |

- Analysis of Claw Machine Game

| Measure | After |
|---|---:|
| Frame time | 8.3ms|
| CPU | 3.36ms |
| GPU | 3.06ms |
| Memory | 3.22GB |

Supporting evidence: Evidence/Media/PerformanceScreenshots
## Evaluation
Was the optimisation worthwhile?

Overall this was a pretty simple change that yielded some incredibly worthwhile results without having any real impact on the Gameplay experience, By simply reducing how often something is called each frame, it greatly improved the rate at which the Game could render.


