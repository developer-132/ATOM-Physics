# ATOM Physics
A WinForms 2D physics simulator made in C# 5 and compiled with csc.exe (built into Windows). The source code is in mod.cs.
This is basically just a fun app to mess around with and mess with in Computer Science lessons XD.

This version i have uploaded is _v1.4_ of the Basic edition and it will have **quite a lot of bugs**... so feel free to pull and adapt it :)
I will probably upload the Professional edition when its done, as it is quite an improvement over Basic.

## How to Compile
mod.cs is the source code for ATOM Physics, and it is written in C# 5, so you can compile it with csc.exe.

Just run this command in cmd:

**C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /win32icon:logo.ico /out:atom.exe mod.cs**

...or this one if you dont have logo.ico:

**C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:atom.exe mod.cs**

> Feel free to replace mod.cs and logo.ico with the names of the file. This will also work with other apps made with C# 5.