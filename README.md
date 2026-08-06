# Warthunder-Style-Penetration-System
A recreation of warthunders armour penetration system in godot<br/>
<img src="/Example_Gifs/AP_Example.gif"/><br/>
## Features
<ul>
  <li>Support for 3 types of ammunition (AP, APHE and APCR)</li>
  <li>Support for configurable shell settings</li>
  <li>Ricochets</li>
</ul>

## How It Works
This system can be broken down into two key parts:
<ul>
  <li>The penetration system: This is the part of code that is responsible for deriving the result of a penetration based off the incoming shell and the target it is striking</li>  
  <li>The replay system: This is part of the code that converts the result of the penetration in to the replay animation that is visible in the gifs.</li>
</ul>

## How to Use it
What this system need is ideally two 3D models
<ul>
  <li>A visual model: This is the visual of the representation of the tank the penetration system is being run against. It has no bearing on the penetration simulation</li>
  <li>A damage model: This is a simplified version of tank model that strips is used by the penetration system to calculate the result of the penetration.</li>
</ul>

## Issues
At the moment this code suffers from performance issues when too much shrapnel is created. This is noticeable when using APHE with a high explosive filler, wherein the project will freeze. To resolve this I have three fixes that I am not going to work on right as I am working on networking this project and prefer to optimise this later when I have a full overview of how this system scales and operates with other systems. </br>Regarding optimisations these would be:
<ol>
  <li>Multithreading: This would be more effective once in an actual game rather in this little project, but penetration calculations could be better moved on to a different thread so as to not interfere with the main threads operation</li>
  <li>Buffering: Rather than performing the entire penetration the same frame it occurs, which results in a freeze. This could be buffered over a frame or three to prevent freezing. This still has the issue of hiding the performance issue rather than solving it</li>
  <li>Möller–Trumbore intersection algorithm refinements: This is where the real bottleneck lies. When shrapnel is created the intersection algorithm is run on every every object in its path. Which is expensive if 140 pieces of shrapnel are generated in total. The fix to this would be to make it so that it only is run on components it is guaranteed to reach. So for example there is no point of running the intersection algorithm on the engine of the tank if the shrapnel is stopped by the partition plate.</li>
</ol>
Additionally, this code is missing some other useability and functionality that I later added in my networked example. (Such as turret rotation affecting the penetration)
