# Assignment-5 File Name:(new)

This was a super simple game That I made It is called Blind men On Ice I made the movement for the chains very smooth and it would continue even after the input has stopped just with momentum. There is walls and deadly traps The walls seperate the  blind men and they can't get back together avoid doing this as it makes the game harder. The goal of this game is to get the blind men to a green win zone while avoiding all of the traps and walls along the way. Controls are just arrow keys to move up down left and right.


Light changes
I orginally had the chain of blind men fall apart and go and extremely long distance from eachother to make the game a lot harder if someone runs into a wall although I found that this was too hard for first time players and the pacing of the game became very slow so I made it so that the chain of people is much more rigid and can maybe take a small hit any major seperation.


This is a Godot Project that supports C# although there is one gdscript in there it is just for a menu before the game starts its a reused asset from a previous assignment.
I also Used Ai in this project I used Copliot for general debugging and just helping with ideas as I code and I used ChatGPT 5.0 to Organize the code and a little bit of teaching as I had a hard time setting everything up
I watched a few youtube tutorials that I followed along but generally I reasearch a lot of this through reddit.

Requirements
Part 1 - Shader & Particles (3points)
• Custom shader correctly applied - Done
• Wave distortion working - Done as a fire
• Color gradient implemented - made it look like a fire using an orange and red gradiant  
• Time-based animation -starts with beganing of game and has time based animation
Part 2 - Physics & Joints (3.5 points)
• Multiple rigid bodies created - I created 5 rigid bodies
• Joints properly configured - they care configured and set to the last inserted 
• Realistic physics behavior - added collision and damage when walking into walls or falling for traps
• Player interaction working - same as before player collision and collision for the traps that take you to the lose menu
Part 3 - Raycasting (3.5 points)
• Raycast correctly implemented - Done
• Visual laser beam - done also the laser beam changes colors when something crosses over it
• Player detection working - yes it also updates the position of the laser end depending on where the player is intercepting 
• Alarm system functional - the alarm system ends the game is the blind men are caught before reaching the green area

The shader asset is a small fire that kills the blind men this fire is visible when the game is played through

The Segments and joints connect until collision with a wall in which case they break apart increasing the difficultly as punishment for the player going to fast or running through the laser.

The RayCast is just used as traps that stop the group of blind men from going through their path as they detect the collision this is done by increasing the speed making the men faster the laser will also stop exactly where the segments intersect the laser showing where the lasers are being passed through.

The shader is very simple it is just pulling from a script in a seperate scene to find the color value and texture that it has I have also connected a shader for the gradient over time  from red to orange.
Raycast I oringally had it set up to detect if a player had crossed a certain area but after realizing in this game the only moving thing that might interact with it would be the player instead I just made it that any collision would set it off so once the RayCast2D detected a collision area it would automatically make it so that the player would be sent to the lose screen after entering the collision area.
Physics properties that I chose were meant to make it difficult to travrse the area without being split up a fast glide and slow stop sort of feeling At first I had the chain connection be super lose allowing the segments to go super far very fast I changed this because after testing I found that this made the game way to difficult and time consuming to win, so I decided that I would make the joints a lot stiffer making the game a lot easier because it required a good speed crash to spread the segments super far apart making the game harder. Now the Current set of Joints are mean to break far apart and spread across to make it much harder to travse without dying.
