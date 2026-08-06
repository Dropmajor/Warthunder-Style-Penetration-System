# Warthunder-Style-Penetration-System
A recreation of warthunders armour penetration system in godot
## How It Works
This system can be broken down into two key parts:
-The penetration system
-The replay system
## Issues
At the moment this code suffers from performance issues when too much shrapnel is created. This is noticeable when using APHE with a high explosive filler, wherein the project will freeze. To resolve this I have three fixes that I am not going to work on right as I am working on networking this project and prefer to optimise this later when I have a full overview of how this system scales and operates with other systems. </br>Regarding optimisations these would be:
<ol>
  <li>Multithreading: This would be more effective once in an actual game rather in this little project, but penetration calculations could be better moved on to a different thread so as to not interfere with the main threads operation</li>
  <li>Buffering: Rather than performing the entire penetration the same frame it occurs, which results in a freeze. This could be buffered over a frame or three to prevent freezing. This still has the issue of hiding the performance issue rather than solving it</li>
  <li>Möller–Trumbore intersection algorithm refinements: This is where the real bottleneck lies. When shrapnel is created the intersection algorithm is run on every every object in its path. Which is expensive if 140 pieces of shrapnel are generated in total. The fix to this would be to make it so that it only is run on components it is guaranteed to reach. So for example there is no point of running the intersection algorithm on the engine of the tank if the shrapnel is stopped by the partition plate.</li>
</ol>
